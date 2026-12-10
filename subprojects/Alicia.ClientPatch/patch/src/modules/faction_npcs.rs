use std::{ffi::c_void, ptr, sync::OnceLock};

use anyhow::Result;
use ilhook::x64::Registers;
use serde::Deserialize;
use windows::{
    core::s,
    Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress},
};

use crate::il2cpp::{self, Il2CppClass, Il2CppImage, Il2CppString, MethodInfo};

use super::{HgContext, HgModule};

pub struct FactionNpcs;

const HUB: &str = "map01_lv001";
const PLACEMENTS: &str = include_str!(
    "../../../../../assets/config/level_data/map01_lv001_lv_data_sub_reconstructed_bloc_merchants.json"
);
const LOOKUP_RVA: usize = 0x266E2A0;
const CREATE_RVA: usize = 0x26AB620;
const NPC_CTOR_RVA: usize = 0x26A83F0;

#[derive(Deserialize)]
#[serde(rename_all = "camelCase")]
struct Placements {
    scene_id: String,
    npcs: Vec<Placement>,
}

#[derive(Deserialize)]
#[serde(rename_all = "camelCase")]
struct Placement {
    level_logic_id: u64,
    entity_type: i32,
    entity_data_id_key: String,
    default_hide: bool,
    position: Vector,
    rotation: Vector,
}

#[repr(C)]
#[derive(Clone, Copy, Deserialize)]
struct Vector {
    x: f32,
    y: f32,
    z: f32,
}

impl Placements {
    fn load() -> Option<Self> {
        let data: Self = serde_json::from_str(PLACEMENTS).ok()?;
        let mut ids = std::collections::HashSet::new();
        let mut templates = std::collections::HashSet::new();
        if data.scene_id != HUB
            || data.npcs.len() != 2
            || !data.npcs.iter().all(|npc| {
                npc.level_logic_id != 0
                    && npc.default_hide
                    && npc.entity_type == 256
                    && ids.insert(npc.level_logic_id)
                    && templates.insert(&npc.entity_data_id_key)
            })
        {
            return None;
        }
        Some(data)
    }

    fn find(&self, scene: &str, template: &str) -> Option<&Placement> {
        if scene != self.scene_id {
            return None;
        }
        self.npcs.iter().find(|npc| npc.entity_data_id_key == template)
    }
}

type WriteRef = unsafe extern "win64" fn(*mut c_void, *mut *mut c_void, *mut c_void);
type Lookup = unsafe extern "win64" fn(
    *mut c_void,
    *mut Il2CppString,
    *mut Il2CppString,
    *mut *mut c_void,
    bool,
    *const MethodInfo,
) -> bool;
type Create = unsafe extern "win64" fn(
    *mut Il2CppString,
    *mut Il2CppString,
    *mut c_void,
    *const MethodInfo,
) -> *mut c_void;
type Constructor = unsafe extern "win64" fn(*mut c_void, *const MethodInfo);

struct Native {
    data: Placements,
    npc_class: usize,
    npc_ctor: usize,
    create: usize,
    write_ref: WriteRef,
}

static NATIVE: OnceLock<Native> = OnceLock::new();

unsafe fn class(image: *const Il2CppImage, namespace: &str, name: &str) -> Option<*mut Il2CppClass> {
    let result = (*image).class_from_name(namespace, name);
    (!result.is_null()).then_some(result)
}

unsafe fn fields_match(class: *mut Il2CppClass, expected: &[(&str, usize, &str)]) -> bool {
    expected.iter().all(|&(name, offset, ty)| {
        let field = (*class).get_field(name);
        !field.is_null()
            && il2cpp::field_get_offset(field) == offset
            && il2cpp::type_name_string(il2cpp::field_get_type(field)) == ty
    })
}

unsafe fn matches(
    method: *const MethodInfo,
    address: usize,
    is_static: bool,
    returns: &str,
    args: &[&str],
) -> bool {
    if method.is_null() || (*method).address != address
        || il2cpp::method_get_param_count(method) != args.len() as u32
    {
        return false;
    }
    let mut impl_flags = 0;
    (il2cpp::method_get_flags(method, &mut impl_flags) & 0x10 != 0) == is_static
        && il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == returns
        && args.iter().enumerate().all(|(i, &ty)| {
            il2cpp::type_name_string(il2cpp::method_get_param(method, i as u32)) == ty
        })
}

unsafe fn resolve() -> Option<(Native, usize)> {
    let module = GetModuleHandleA(s!("GameAssembly.dll")).ok()?;
    let base = module.0 as usize;
    let write_ref = GetProcAddress(module, s!("il2cpp_gc_wbarrier_set_field"))?;
    let domain = il2cpp::domain_get().as_ref()?;
    let assembly = domain.assembly_open("Gameplay.Beyond.dll").as_ref()?;
    let image = assembly.get_image();
    if image.is_null() {
        return None;
    }
    let manager = class(image, "Beyond.Gameplay.Core", "EntityFullDataManager")?;
    let entity = class(image, "Beyond.Gameplay", "LevelEntityData")?;
    let npc = class(image, "Beyond.Gameplay", "LevelNpcData")?;
    let full = class(image, "Beyond.Gameplay", "NPCFullData")?;
    let lookup = (*manager).get_method("TryGetNpcFullData", 4);
    let create = (*full).get_method("Create", 3);
    let ctor = (*npc).get_method(".ctor", 0);
    if !matches(lookup, base + LOOKUP_RVA, false, "System.Boolean", &[
        "System.String", "System.String", "Beyond.Gameplay.NPCFullData&", "System.Boolean",
    ]) || !matches(create, base + CREATE_RVA, true, "Beyond.Gameplay.NPCFullData", &[
        "System.String", "System.String", "Beyond.Gameplay.LevelNpcData",
    ]) || !matches(ctor, base + NPC_CTOR_RVA, false, "System.Void", &[])
        || !fields_match(entity, &[
            ("levelLogicId", 0x10, "System.UInt64"),
            ("entityType", 0x20, "Beyond.Gameplay.Core.ObjectType"),
            ("entityDataIdKey", 0x28, "System.String"),
            ("defaultHide", 0x30, "System.Boolean"),
            ("position", 0x34, "UnityEngine.Vector3"),
            ("rotation", 0x40, "UnityEngine.Vector3"),
        ]) || !fields_match(npc, &[("npcId", 0x58, "System.String")])
        || !fields_match(full, &[("templateId", 0x20, "System.String")])
    {
        return None;
    }
    Some((Native {
        data: Placements::load()?,
        npc_class: npc as usize,
        npc_ctor: ctor as usize,
        create: create as usize,
        write_ref: std::mem::transmute(write_ref),
    }, (*lookup).address))
}

impl HgModule for HgContext<FactionNpcs> {
    unsafe fn init(&mut self) -> Result<()> {
        let Some((native, lookup)) = resolve() else {
            println!("[FactionNpcs] Unsupported NPC placement metadata.");
            return Ok(());
        };
        if NATIVE.set(native).is_ok() {
            match self.interceptor.replace(lookup, npc_lookup) {
                Ok(()) => println!("[FactionNpcs] Hub placement fallback enabled."),
                Err(error) => println!("[FactionNpcs] NPC lookup hook unavailable: {error}"),
            }
        }
        Ok(())
    }
}

unsafe fn same_string(value: *mut Il2CppString, expected: &str) -> bool {
    let Some(value) = value.as_ref() else { return false; };
    value.length as usize == expected.len() && value.to_string() == expected
}

unsafe extern "win64" fn npc_lookup(regs: *mut Registers, original: usize, _: usize) -> usize {
    let original: Lookup = std::mem::transmute(original);
    let regs = &*regs;
    let scene = regs.rdx as *mut Il2CppString;
    let template = regs.r8 as *mut Il2CppString;
    let out = regs.r9 as *mut *mut c_void;
    let log_failure = regs.get_stack(5) as u8 != 0;
    let method = regs.get_stack(6) as *const MethodInfo;
    let this = regs.rcx as *mut c_void;

    let fallback = NATIVE.get().and_then(|native| {
        if out.is_null() || !same_string(scene, HUB) {
            return None;
        }
        let template = template.as_ref()?;
        if !native.data.npcs.iter().any(|npc| npc.entity_data_id_key.len() == template.length as usize) {
            return None;
        }
        native.data.find(HUB, &template.to_string()).map(|npc| (native, npc))
    });
    let Some((native, npc)) = fallback else {
        return original(this, scene, template, out, log_failure, method) as usize;
    };
    // Author placements take precedence if a later client supplies either one.
    if original(this, scene, template, out, false, method) {
        return 1;
    }
    let level_data = il2cpp::object_new(native.npc_class as *mut Il2CppClass).cast::<u8>();
    if level_data.is_null() {
        return 0;
    }
    let ctor = native.npc_ctor as *const MethodInfo;
    let init: Constructor = std::mem::transmute((*ctor).address);
    init(level_data.cast(), ctor);
    ptr::write(level_data.add(0x10).cast(), npc.level_logic_id);
    ptr::write(level_data.add(0x20).cast(), npc.entity_type);
    ptr::write(level_data.add(0x30), u8::from(npc.default_hide));
    ptr::write(level_data.add(0x34).cast(), npc.position);
    ptr::write(level_data.add(0x40).cast(), npc.rotation);
    (native.write_ref)(level_data.cast(), level_data.add(0x28).cast(), template.cast());
    (native.write_ref)(level_data.cast(), level_data.add(0x58).cast(), template.cast());

    let create = native.create as *const MethodInfo;
    let create_full: Create = std::mem::transmute((*create).address);
    let full = create_full(template, scene, level_data.cast(), create);
    if full.is_null() || (*full.cast::<u8>().add(0x20).cast::<*const Il2CppString>()).is_null() {
        println!("[FactionNpcs] Client template unavailable: {}", npc.entity_data_id_key);
        return 0;
    }
    *out = full;
    println!("[FactionNpcs] Resolved {} ({})", npc.entity_data_id_key, npc.level_logic_id);
    1
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn placements_only_cover_the_two_hub_shop_actors() {
        let data = Placements::load().unwrap();
        let npc = data.find(HUB, "npc_0043_Male01_faction_i001").unwrap();
        assert_eq!(npc.level_logic_id, 981031);
        assert_eq!(npc.position.x, 422.733);
        assert_eq!(data.find(HUB, "npc_3002_Male01_faction_i002").unwrap().level_logic_id, 981032);
        assert!(data.find("map01_lv002", &npc.entity_data_id_key).is_none());
        assert!(data.find(HUB, "npc_5001_g01_i001").is_none());
    }
}
