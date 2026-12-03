use std::{ffi::c_void, sync::atomic::{AtomicUsize, Ordering}};

use anyhow::Result;
use ilhook::x64::Registers;

use crate::il2cpp::{self, Il2CppString, MethodInfo};
use super::{HgContext, HgModule};

pub struct QuestTracking;

const TRADER: &str = "mission_sid_e1m4";
const RADIO: &str = "mission_sid_e1m4#q0";
const BATTLE: &str = "mission_sid_e1m4#q0_0";
const ARRIVAL: &str = "mission_sid_e1m4#q0_1";
const WAREHOUSE: &str = "mission_sid_e1m9";
const WAREHOUSE_AUXILIARY: [&str; 3] = [
    "mission_sid_e1m9_q#00.1",
    "mission_sid_e1m9_q#02.1",
    "mission_sid_e1m9_q#03.2",
];
const WAREHOUSE_OBJECTIVES: [&str; 6] = [
    "mission_sid_e1m9_q#03",
    "mission_sid_e1m9_q#04",
    "mission_sid_e1m9_q#05",
    "mission_sid_e1m9_q#05.5",
    "mission_sid_e1m9_q#06",
    "mission_sid_e1m9_q#07",
];
const PROCESSING: i32 = 2;
static STATE_GETTER: AtomicUsize = AtomicUsize::new(0);

fn display_quest(mission: &str, selected: &str, mut state: impl FnMut(&str) -> i32) -> Option<&'static str> {
    let candidates: &[&str] = match mission {
        TRADER if selected == RADIO => &[BATTLE, ARRIVAL],
        WAREHOUSE if WAREHOUSE_AUXILIARY.contains(&selected) => &WAREHOUSE_OBJECTIVES,
        _ => return None,
    };
    candidates.iter().copied().find(|quest| state(quest) == PROCESSING)
}

unsafe fn valid_method(method: *const MethodInfo, return_type: &str) -> bool {
    if method.is_null() || (*method).address == 0 || il2cpp::method_get_param_count(method) != 1 {
        return false;
    }
    let mut implementation = 0;
    il2cpp::method_get_flags(method, &mut implementation) & 0x10 == 0 &&
        il2cpp::type_name_string(il2cpp::method_get_param(method, 0)) == "System.String" &&
        il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == return_type
}

impl HgModule for HgContext<QuestTracking> {
    unsafe fn init(&mut self) -> Result<()> {
        let domain = il2cpp::domain_get();
        if domain.is_null() { return Ok(()); }
        let assembly = (*domain).assembly_open("Gameplay.Beyond.dll");
        if assembly.is_null() { return Ok(()); }
        let image = (*assembly).get_image();
        if image.is_null() { return Ok(()); }
        let class = (*image).class_from_name("Beyond.Gameplay", "MissionSystem");
        if class.is_null() { return Ok(()); }
        let selector = (*class).get_method("GetProcessingQuestId", 1);
        let state = (*class).get_method("GetQuestState", 1);
        if !valid_method(selector, "System.String") ||
            !valid_method(state, "Beyond.Gameplay.MissionSystem.QuestState") {
            println!("[QuestTracking] Unsupported mission selector ABI.");
            return Ok(());
        }
        STATE_GETTER.store(state as usize, Ordering::Release);
        if let Err(error) = self.interceptor.replace((*selector).address, on_processing_quest) {
            println!("[QuestTracking] Mission selector unavailable: {error}");
        } else {
            println!("[QuestTracking] Trader and warehouse objective selection enabled.");
        }
        Ok(())
    }
}

unsafe extern "win64" fn on_processing_quest(regs: *mut Registers, original: usize, _: usize) -> usize {
    type Select = unsafe extern "win64" fn(*mut c_void, *mut Il2CppString, *const MethodInfo) -> *mut Il2CppString;
    type State = unsafe extern "win64" fn(*mut c_void, *mut Il2CppString, *const MethodInfo) -> i32;
    let select: Select = std::mem::transmute(original);
    let this = (*regs).rcx as *mut c_void;
    let mission = (*regs).rdx as *mut Il2CppString;
    let selected = select(this, mission, (*regs).r8 as *const MethodInfo);
    if mission.is_null() || selected.is_null() ||
        ![TRADER.len(), WAREHOUSE.len()].contains(&((*mission).length as usize)) {
        return selected as usize;
    }
    let state = STATE_GETTER.load(Ordering::Acquire) as *const MethodInfo;
    if state.is_null() { return selected as usize; }
    let get_state: State = std::mem::transmute((*state).address);
    let mut candidate = std::ptr::null_mut();
    let found = display_quest(&(*mission).to_string(), &(*selected).to_string(), |quest| {
        candidate = il2cpp::string_from_str(quest);
        if candidate.is_null() { return 0; }
        get_state(this, candidate, state)
    });
    if found.is_some() { candidate as usize } else { selected as usize }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn selects_only_the_trader_radio_stages_with_an_active_objective() {
        assert_eq!(display_quest(TRADER, RADIO, |_| PROCESSING), Some(BATTLE));
        assert_eq!(display_quest(TRADER, RADIO, |id| if id == ARRIVAL { PROCESSING } else { 3 }), Some(ARRIVAL));
        assert_eq!(display_quest(TRADER, RADIO, |_| 3), None);
        assert_eq!(display_quest(TRADER, "mission_sid_e1m4#q1", |_| PROCESSING), None);
        assert_eq!(display_quest("mission_sid_e1m9", RADIO, |_| PROCESSING), None);
    }

    #[test]
    fn warehouse_prefers_the_active_main_objective_after_the_gate() {
        for auxiliary in WAREHOUSE_AUXILIARY {
            for target in WAREHOUSE_OBJECTIVES {
                assert_eq!(display_quest(WAREHOUSE, auxiliary, |id| if id == target { PROCESSING } else { 3 }), Some(target));
            }
            assert_eq!(display_quest(WAREHOUSE, auxiliary, |_| 0), None);
        }
        assert_eq!(display_quest(WAREHOUSE, "mission_sid_e1m9_q#02", |_| PROCESSING), None);
        assert_eq!(display_quest(TRADER, WAREHOUSE_AUXILIARY[0], |_| PROCESSING), None);
    }
}
