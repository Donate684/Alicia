use std::{ffi::c_void, mem::transmute, sync::OnceLock};

use ilhook::x64::Registers;
use serde_json::{json, Value};
use windows::{core::s, Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress}};

use crate::{il2cpp::{self, Il2CppString, MethodInfo}, interceptor::Interceptor};

const JSON_OFFSET: usize = 0x30;
type WriteReference = unsafe extern "C" fn(*mut c_void, *mut *mut c_void, *mut c_void);
static WRITE_REFERENCE: OnceLock<WriteReference> = OnceLock::new();

pub(super) unsafe fn install(interceptor: &mut Interceptor) -> Option<()> {
    let domain = il2cpp::domain_get().as_ref()?;
    let image = domain.assembly_open("Gameplay.Beyond.dll").as_ref()?.get_image().as_ref()?;
    let config = image.class_from_name("Beyond.Gameplay.Core", "InteractiveConfig").as_ref()?;
    let method = config.get_method("InitRuntimeEventActionMap", 0).as_ref()?;
    let field = config.get_field("eventActionMapJson").as_ref()?;
    let mut implementation = 0;
    if method.address == 0 || il2cpp::method_get_param_count(method) != 0
        || il2cpp::method_get_flags(method, &mut implementation) & 0x10 != 0
        || il2cpp::type_name_string(il2cpp::method_get_return_type(method)) != "System.Void"
        || field.get_offset() != JSON_OFFSET
        || il2cpp::type_name_string(il2cpp::field_get_type(field)) != "System.String"
    {
        return None;
    }
    let module = GetModuleHandleA(s!("GameAssembly.dll")).ok()?;
    let barrier = GetProcAddress(module, s!("il2cpp_gc_wbarrier_set_field"))?;
    WRITE_REFERENCE.set(transmute::<_, WriteReference>(barrier)).ok()?;
    interceptor.replace(method.address, init_graph).ok()?;
    Some(())
}

unsafe extern "win64" fn init_graph(regs: *mut Registers, original: usize, _: usize) -> usize {
    let config = (*regs).rcx as *mut u8;
    if let Some(write) = WRITE_REFERENCE.get().filter(|_| !config.is_null()) {
        let slot = config.add(JSON_OFFSET).cast::<*mut Il2CppString>();
        if let Some(source) = slot.read().as_ref().filter(|s| (256..=65_536).contains(&s.length)) {
            if let Some(graph) = sync_animation(&source.to_string()) {
                let edited = il2cpp::string_from_str(&graph);
                if !edited.is_null() {
                    write(config.cast(), slot.cast(), edited.cast());
                    println!("[ElectricDoor] Added is_opened animation listener.");
                }
            }
        }
    }
    let native: unsafe extern "win64" fn(*mut u8, *const MethodInfo) = transmute(original);
    native(config, (*regs).rdx as *const MethodInfo);
    0
}

fn sync_animation(source: &str) -> Option<String> {
    if !source.contains("EntityEvent.OnElectricSignal") || !source.contains("self_bb.is_opened") {
        return None;
    }
    let mut graph: Value = serde_json::from_str(source).ok()?;
    let data = graph.get_mut("dataMap")?.as_object_mut()?;
    let headers = data.get("headerList")?.as_array()?;
    if headers.iter().any(|node| node["_propertyPath"]["constValue"]["key0"] == "is_opened") {
        return None;
    }
    let actions = data.get("actionList")?.as_array()?;
    let start = headers.iter().find(|node| node["$type"] == "Beyond.Gameplay.Actions.EntityEvent.OnEntityStart, Gameplay.Beyond")?;
    let branch = actions.iter().find(|node| node["_ID"] == start["_nextID"] &&
        node["$type"] == "Beyond.Gameplay.Actions.IfElseAction, Gameplay.Beyond" &&
        node["_condition"]["path"] == "self_bb.is_opened")?;
    let animator = |branch_id: &Value, open: bool| actions.iter().find(|node|
        node["_ID"] == *branch_id &&
        node["$type"] == "Beyond.Gameplay.Actions.SetAnimatorBool, Gameplay.Beyond" &&
        node["_key"]["constValue"] == "is_opened" && node["_entity"]["path"] == "self" &&
        node["_value"]["constValue"] == open);
    let mut action = animator(&branch["_onTrueID"], true)?.clone();
    animator(&branch["_onFalseID"], false)?;
    let next_id = data.values().filter_map(Value::as_array).flatten()
        .filter_map(|node| node["_ID"].as_i64()).max()?.checked_add(1)?;
    let animator_id = next_id.checked_add(1)?;

    action["_ID"] = json!(animator_id);
    action["_nextID"] = json!(-1);
    action["_value"] = json!({"paramSource":3,"constValue":false,"path":"self_bb.is_opened"});
    data.get_mut("actionList")?.as_array_mut()?.push(action);
    data.get_mut("headerList")?.as_array_mut()?.push(json!({
        "$type":"Beyond.Gameplay.Actions.EntityEvent.OnPropertyChanged, Gameplay.Beyond",
        "_ID":next_id,"_nextID":animator_id,
        "_propertyPath":{"paramSource":0,"constValue":{"lengthMinusOne":0,"key0":"is_opened","key1":"","key2":"","key3":""}},
        "_value":{"paramTarget":0,"path":format!("${next_id}@_value")},
        "_oldValue":{"paramTarget":0,"path":format!("${next_id}@_oldValue")}
    }));
    serde_json::to_string(&graph).ok()
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn adds_animation_update_without_replacing_the_original_electric_signal() {
        let source = json!({"dataMap":{
            "headerList":[
                {"$type":"Beyond.Gameplay.Actions.EntityEvent.OnEntityStart, Gameplay.Beyond","_ID":0,"_nextID":1},
                {"$type":"Beyond.Gameplay.Actions.EntityEvent.OnElectricSignal, Gameplay.Beyond","_ID":6,"_nextID":8}
            ],
            "actionList":[
                {"$type":"Beyond.Gameplay.Actions.IfElseAction, Gameplay.Beyond","_ID":1,
                    "_condition":{"path":"self_bb.is_opened"},"_onTrueID":2,"_onFalseID":4},
                {"$type":"Beyond.Gameplay.Actions.SetAnimatorBool, Gameplay.Beyond","_ID":2,
                    "_entity":{"path":"self"},"_key":{"constValue":"is_opened"},"_value":{"constValue":true},"_nextID":3},
                {"$type":"Beyond.Gameplay.Actions.SetAnimatorBool, Gameplay.Beyond","_ID":4,
                    "_entity":{"path":"self"},"_key":{"constValue":"is_opened"},"_value":{"constValue":false},"_nextID":5}
            ],
            "getterList":[{"$type":"Beyond.Gameplay.Actions.IntCompare, Gameplay.Beyond","_ID":14}]
        }});
        let edited = sync_animation(&source.to_string()).unwrap();
        let actual: Value = serde_json::from_str(&edited).unwrap();
        assert_eq!(actual["dataMap"]["headerList"][1], source["dataMap"]["headerList"][1]);
        let listener = &actual["dataMap"]["headerList"][2];
        assert_eq!(listener["_ID"], 15);
        assert_eq!(listener["_propertyPath"]["constValue"]["key0"], "is_opened");
        assert_eq!(listener["_nextID"], actual["dataMap"]["actionList"][3]["_ID"]);
        assert_eq!(actual["dataMap"]["actionList"][3]["_value"]["path"], "self_bb.is_opened");
        assert!(sync_animation(&edited).is_none());
        assert!(sync_animation(&source.to_string().replace("OnElectricSignal", "OnUIInteract")).is_none());
    }
}
