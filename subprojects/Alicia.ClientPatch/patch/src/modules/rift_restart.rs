use std::{ffi::c_void, sync::Mutex, time::{Duration, Instant}};

use anyhow::Result;
use ilhook::x64::Registers;
use windows::{core::s, Win32::System::LibraryLoader::GetModuleHandleA};

use crate::il2cpp::{self, Il2CppClass, Il2CppString, MethodInfo};

use super::{HgContext, HgModule};

pub struct RiftRestart;

const ACK_RVA: usize = 0x2610000;
const NEXT_STEP_RVA: usize = 0x26861A0;
const STEP_LOADER: usize = 0x10;
const LOADER_CURRENT_LEVEL: usize = 0x18;
const LOADER_TARGET_ID: usize = 0x48;
const LOADER_STATE: usize = 0x50;
const LOADER_CURRENT_SCENE: usize = 0x58;
const LEVEL_ID: usize = 0x20;
const DUNGEON_ID: usize = 0x18;
const SAME_LEVEL: i32 = 2;
static ACKNOWLEDGED: Mutex<Option<Instant>> = Mutex::new(None);

fn restart_state(acknowledged: bool, state: i32, current: &str, target: &str, has_scene: bool) -> Option<i32> {
    (acknowledged && state == SAME_LEVEL && current == target && current.starts_with("map01_dg"))
        .then_some(i32::from(has_scene))
}

unsafe fn method_matches(method: *const MethodInfo, address: usize, returns: &str, params: &[&str]) -> bool {
    let Some(method_ref) = method.as_ref() else { return false; };
    let mut flags = 0;
    method_ref.address == address
        && il2cpp::method_get_flags(method, &mut flags) & 0x10 == 0
        && il2cpp::method_get_param_count(method) == params.len() as u32
        && il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == returns
        && params.iter().enumerate().all(|(i, &param)| {
            il2cpp::type_name_string(il2cpp::method_get_param(method, i as u32)) == param
        })
}

unsafe fn field_matches(class: *mut Il2CppClass, name: &str, offset: usize, value_type: &str) -> bool {
    let field = (*class).get_field(name);
    !field.is_null() && il2cpp::field_get_offset(field) == offset
        && il2cpp::type_name_string(il2cpp::field_get_type(field)) == value_type
}

unsafe fn resolve() -> Option<(usize, usize)> {
    let base = GetModuleHandleA(s!("GameAssembly.dll")).ok()?.0 as usize;
    let domain = il2cpp::domain_get().as_ref()?;
    let game = domain.assembly_open("Gameplay.Beyond.dll").as_ref()?.get_image().as_ref()?;
    let proto = domain.assembly_open("Beyond.Network.Proto.dll").as_ref()?.get_image().as_ref()?;
    let manager = game.class_from_name("Beyond.Gameplay.Core", "DungeonManager");
    let loader = game.class_from_name("Beyond.Gameplay.Core", "GameLevelLoader");
    let step = game.class_from_name("Beyond.Gameplay.Core", "GameLevelLoader/LevelLoadingStep");
    let before_load = game.class_from_name("Beyond.Gameplay.Core", "GameLevelLoader/BeforeLoadStep");
    let level = game.class_from_name("Beyond.Gameplay.Core", "GameLevel");
    let packet = proto.class_from_name("Proto", "SC_RESTART_DUNGEON");
    let ack = manager.as_ref()?.get_method("_Handle_RestartDungeon", 1);
    let next_step = before_load.as_ref()?.get_method("NextStep", 0);
    loader.as_ref()?;
    step.as_ref()?;
    level.as_ref()?;
    packet.as_ref()?;
    if !method_matches(ack, base + ACK_RVA, "System.Void", &["Proto.SC_RESTART_DUNGEON"])
        || !method_matches(next_step, base + NEXT_STEP_RVA, "Beyond.Gameplay.Core.GameLevelLoader.Step", &[])
        || !field_matches(step, "m_loader", STEP_LOADER, "Beyond.Gameplay.Core.GameLevelLoader")
        || !field_matches(packet, "dungeonId_", DUNGEON_ID, "System.String")
        || !field_matches(level, "<id>k__BackingField", LEVEL_ID, "System.String")
        || !field_matches(loader, "m_curLevel", LOADER_CURRENT_LEVEL, "Beyond.Gameplay.Core.GameLevel")
        || !field_matches(loader, "<levelId>k__BackingField", LOADER_TARGET_ID, "System.String")
        || !field_matches(loader, "<state>k__BackingField", LOADER_STATE, "Beyond.Gameplay.Core.GameLevelLoader.EntryState")
        || !field_matches(loader, "<curScene>k__BackingField", LOADER_CURRENT_SCENE, "Beyond.Gameplay.View.BaseGameScene")
    {
        return None;
    }
    Some(((*ack).address, (*next_step).address))
}

impl HgModule for HgContext<RiftRestart> {
    unsafe fn init(&mut self) -> Result<()> {
        let Some((ack, next_step)) = resolve() else {
            println!("[RiftRestart] Unsupported restart metadata.");
            return Ok(());
        };
        if let Err(error) = self.interceptor.attach(next_step, on_next_step)
            .and_then(|_| self.interceptor.attach(ack, on_restart_ack))
        {
            println!("[RiftRestart] Load hook unavailable: {error}");
        } else {
            println!("[RiftRestart] Same-scene reload enabled.");
        }
        Ok(())
    }
}

unsafe extern "win64" fn on_restart_ack(regs: *mut Registers, _: usize) {
    let packet = (*regs).rdx as *const u8;
    if packet.is_null() { return; }
    let id = *packet.add(DUNGEON_ID).cast::<*const Il2CppString>();
    if id.as_ref().is_some_and(|id| id.length > 0) {
        if let Ok(mut ack) = ACKNOWLEDGED.lock() {
            *ack = Some(Instant::now());
        }
    }
}

unsafe extern "win64" fn on_next_step(regs: *mut Registers, _: usize) {
    let acknowledged = ACKNOWLEDGED.lock().ok().and_then(|mut ack| ack.take())
        .is_some_and(|ack| ack.elapsed() < Duration::from_secs(15));
    let step = (*regs).rcx as *const u8;
    if !acknowledged || step.is_null() { return; }
    let loader = *step.add(STEP_LOADER).cast::<*mut u8>();
    if loader.is_null() { return; }
    let state = loader.add(LOADER_STATE).cast::<i32>();
    if *state != SAME_LEVEL { return; }
    let level = *loader.add(LOADER_CURRENT_LEVEL).cast::<*const u8>();
    if level.is_null() { return; }
    let current = *level.add(LEVEL_ID).cast::<*const Il2CppString>();
    let target = *loader.add(LOADER_TARGET_ID).cast::<*const Il2CppString>();
    let (Some(current), Some(target)) = (current.as_ref(), target.as_ref()) else { return; };
    let has_scene = !(*loader.add(LOADER_CURRENT_SCENE).cast::<*const c_void>()).is_null();
    // Execute can inline the scene check. NextStep consumes its chosen EntryState.
    let target = target.to_string();
    if let Some(next) = restart_state(acknowledged, *state, &current.to_string(), &target, has_scene) {
        *state = next;
        println!("[RiftRestart] Reloading {target}.");
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn only_acknowledged_same_rift_uses_normal_reload() {
        let rift = "map01_dg010";
        assert_eq!(restart_state(true, SAME_LEVEL, rift, rift, true), Some(1));
        assert_eq!(restart_state(true, SAME_LEVEL, rift, rift, false), Some(0));
        assert_eq!(restart_state(false, SAME_LEVEL, rift, rift, true), None);
        assert_eq!(restart_state(true, 1, rift, rift, true), None);
        assert_eq!(restart_state(true, SAME_LEVEL, rift, "map01_dg009", true), None);
        assert_eq!(restart_state(true, SAME_LEVEL, "map01_lv001", "map01_lv001", true), None);
    }
}
