use std::{
    ffi::{CStr, c_void},
    mem::transmute,
    ptr, slice, str,
    sync::{Mutex, OnceLock},
};

use ilhook::x64::Registers;
use windows::{
    core::s,
    Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress},
};

use crate::{
    il2cpp::{self, Il2CppClass, Il2CppString, MethodInfo},
    interceptor::Interceptor,
};

use super::authority::offset;

const PREFIX: &str = "alicia:quick:";
const MAX_ID_LENGTH: usize = 96;
static LAYOUT: OnceLock<Layout> = OnceLock::new();
static LUA: OnceLock<LuaApi> = OnceLock::new();
static REQUEST: Mutex<Option<(String, Option<bool>)>> = Mutex::new(None);

struct Layout {
    lua_env: usize,
    raw_lua: usize,
    id: usize,
    pass: usize,
}

pub(super) unsafe fn install(interceptor: &mut Interceptor, manager: *mut Il2CppClass) -> Option<()> {
    let domain = il2cpp::domain_get().as_ref()?;
    let image = |assembly| domain.assembly_open(assembly).as_ref()?.get_image().as_ref();
    let proto = image("Beyond.Network.Proto.dll")?;
    let response = proto.class_from_name("Proto", "SC_DUNGEON_REWARD");
    let lua_env = image("Assembly-CSharp.dll")?.class_from_name("XLua", "LuaEnv");
    let layout = Layout {
        lua_env: offset(manager, "<luaEnv>k__BackingField", "XLua.LuaEnv")?,
        raw_lua: offset(lua_env, "rawL", "System.IntPtr")?,
        id: offset(response, "dungeonId_", "System.String")?,
        pass: offset(response, "isPass_", "System.Boolean")?,
    };

    let mut address = None;
    for assembly in ["Gameplay.Beyond.dll", "Assembly-CSharp.dll"] {
        let Some(image) = image(assembly) else { continue; };
        for index in 0..il2cpp::image_get_class_count(image) {
            let class = il2cpp::image_get_class(image, index);
            if class.is_null() {
                continue;
            }
            let name = il2cpp::class_get_name(class);
            if name.is_null() || CStr::from_ptr(name).to_bytes() != b"DungeonManager" {
                continue;
            }
            let mut iter = ptr::null_mut();
            while let Some(method) = il2cpp::class_get_methods(class.cast_mut(), &mut iter).as_ref() {
                let mut flags = 0;
                if method.address != 0 && il2cpp::method_get_param_count(method) == 1 &&
                    il2cpp::method_get_flags(method, &mut flags) & 0x10 == 0 &&
                    il2cpp::type_name_string(il2cpp::method_get_param(method, 0)) == "Proto.SC_DUNGEON_REWARD" &&
                    il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == "System.Void"
                {
                    if address.is_some_and(|old| old != method.address) { return None; }
                    address = Some(method.address);
                }
            }
        }
    }
    interceptor.replace(address?, handle_response).ok()?;
    LAYOUT.set(layout).ok()
}

unsafe extern "win64" fn handle_response(regs: *mut Registers, original: usize, _: usize) -> usize {
    let regs = &*regs;
    let message = regs.rdx as *const u8;
    if let Some(layout) = LAYOUT.get() {
        if !message.is_null() {
            let id = message.add(layout.id).cast::<*const Il2CppString>().read();
            if let Some(id) = id.as_ref().filter(|id| (1..=MAX_ID_LENGTH as u32).contains(&id.length)) {
                let id = id.to_string();
                if id.starts_with(PREFIX) {
                    if let Ok(mut current) = REQUEST.lock() {
                        if let Some((_, result)) = current.as_mut().filter(|(request, _)| *request == id) {
                            *result = Some(message.add(layout.pass).read() != 0);
                        }
                    }
                    return 0;
                }
            }
        }
    }
    let native: unsafe extern "win64" fn(*mut c_void, *const u8, *const MethodInfo) = transmute(original);
    native(regs.rcx as *mut c_void, message, regs.r8 as *const MethodInfo);
    0
}

type LuaState = *mut c_void;
type LuaCallback = unsafe extern "win64" fn(LuaState) -> i32;

struct LuaApi {
    push_callback: unsafe extern "win64" fn(LuaState, LuaCallback, i32),
    set_global: unsafe extern "win64" fn(LuaState, *const u8),
    to_string: unsafe extern "win64" fn(LuaState, i32, *mut usize) -> *const u8,
    push_bool: unsafe extern "win64" fn(LuaState, i32),
}

pub(super) unsafe fn expose_to_panel(manager: *mut c_void) -> Option<()> {
    let layout = LAYOUT.get()?;
    if manager.is_null() { return None; }
    let env = manager.cast::<u8>().add(layout.lua_env).cast::<*mut u8>().read();
    if env.is_null() { return None; }
    let lua = env.add(layout.raw_lua).cast::<LuaState>().read();
    if lua.is_null() { return None; }
    if LUA.get().is_none() {
        let module = GetModuleHandleA(s!("xlua.dll")).ok()?;
        let _ = LUA.set(LuaApi {
            push_callback: transmute(GetProcAddress(module, s!("lua_pushcclosure"))?),
            set_global: transmute(GetProcAddress(module, s!("lua_setglobal"))?),
            to_string: transmute(GetProcAddress(module, s!("lua_tolstring"))?),
            push_bool: transmute(GetProcAddress(module, s!("lua_pushboolean"))?),
        });
    }
    let api = LUA.get()?;
    (api.push_callback)(lua, watch_request, 0);
    (api.set_global)(lua, s!("AliciaWatchQuickRift").as_ptr());
    (api.push_callback)(lua, take_result, 0);
    (api.set_global)(lua, s!("AliciaTakeQuickRiftResult").as_ptr());
    Some(())
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn inserts_a_separate_button_and_keeps_normal_entry() {
        let source = r#"local PANEL_ID = PanelId.DungeonDetails
DungeonDetailsCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self:_RefreshDungeonList()
    self.view.enterDungeonBtn.onClick:AddListener(function() enter(self) end)
end
DungeonDetailsCtrl._RefreshDungeonInfo = HL.Method() << function(self)
    refresh(self)
end"#;
        for source in [source.to_owned(), source.replace('\n', "\r\n")] {
            let output = add_button(&source, true).unwrap();
            assert!(output.contains("local quickRiftRussian = true"));
            assert!(output.contains("    createQuickRiftButton(self)"));
            assert!(output.contains("    refreshQuickRiftButton(self)"));
            assert!(output.contains("self.view.enterDungeonBtn.onClick:AddListener(function() enter(self) end)"));
            assert!(output.contains("CS.Proto.CS_DUNGEON_REWARD()"));
            assert!(add_button(&output, false).is_none());
        }
    }
}

unsafe fn lua_request(lua: LuaState, api: &LuaApi) -> Option<String> {
    let mut length = 0;
    let value = (api.to_string)(lua, 1, &mut length);
    if value.is_null() || length > MAX_ID_LENGTH { return None; }
    let text = str::from_utf8(slice::from_raw_parts(value, length)).ok()?;
    text.starts_with(PREFIX).then(|| text.to_owned())
}

unsafe extern "win64" fn watch_request(lua: LuaState) -> i32 {
    let Some(id) = LUA.get().and_then(|api| lua_request(lua, api)) else { return 0; };
    if let Ok(mut current) = REQUEST.lock() {
        if current.as_ref().is_none_or(|(request, _)| *request != id) {
            *current = Some((id, None));
        }
    }
    0
}

unsafe extern "win64" fn take_result(lua: LuaState) -> i32 {
    let Some(api) = LUA.get() else { return 0; };
    let Some(id) = lua_request(lua, api) else { return 0; };
    let Ok(mut current) = REQUEST.lock() else { return 0; };
    let Some((_, Some(result))) = current.as_ref().filter(|(request, _)| *request == id) else { return 0; };
    (api.push_bool)(lua, i32::from(*result));
    *current = None;
    1
}

pub(super) fn add_button(source: &str, russian: bool) -> Option<String> {
    let panel = "local PANEL_ID = PanelId.DungeonDetails";
    let create = "    self:_RefreshDungeonList()";
    let refresh = "DungeonDetailsCtrl._RefreshDungeonInfo = HL.Method() << function(self)";
    if [panel, create, refresh].iter().any(|anchor| source.matches(anchor).count() != 1) ||
        source.contains("AliciaWatchQuickRift")
    {
        return None;
    }
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let helpers = include_str!("quick_rift.lua").replace("@RUSSIAN@", if russian { "true" } else { "false" })
        .replace('\n', newline);
    Some(source.replacen(panel, &[panel, &helpers].join(newline), 1)
        .replacen(create, &["    createQuickRiftButton(self)", create].join(newline), 1)
        .replacen(refresh, &[refresh, "    refreshQuickRiftButton(self)"].join(newline), 1))
}
