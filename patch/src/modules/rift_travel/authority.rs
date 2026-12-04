use std::{
    collections::HashSet,
    ffi::c_void,
    mem::transmute,
    ptr,
    slice,
    str,
    sync::{LazyLock, OnceLock, RwLock},
};

use ilhook::x64::Registers;
use windows::{
    core::s,
    Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress},
};

use crate::{
    il2cpp::{self, Il2CppClass, Il2CppString},
    interceptor::Interceptor,
};

static OPEN: LazyLock<RwLock<HashSet<String>>> = LazyLock::new(|| RwLock::new(HashSet::new()));
static LAYOUT: OnceLock<Layout> = OnceLock::new();
static LUA: OnceLock<LuaApi> = OnceLock::new();

struct Layout {
    full_marks: usize,
    changed_marks: usize,
    deleted_marks: usize,
    id: usize,
    info: usize,
    state: usize,
    lua_env: usize,
    raw_lua: usize,
}

pub(super) unsafe fn offset(class: *mut Il2CppClass, field: &str, ty: &str) -> Option<usize> {
    let field = class.as_ref()?.get_field(field);
    if field.is_null() || il2cpp::type_name_string(il2cpp::field_get_type(field)) != ty {
        return None;
    }
    let offset = (*field).get_offset();
    (offset >= 0x10).then_some(offset)
}

pub unsafe fn install(interceptor: &mut Interceptor, manager: *mut Il2CppClass) -> Option<()> {
    let domain = il2cpp::domain_get().as_ref()?;
    let image = |assembly| domain.assembly_open(assembly).as_ref()?.get_image().as_ref();
    let proto = image("Beyond.Network.Proto.dll")?;
    let gameplay = image("Gameplay.Beyond.dll")?;
    let assembly = image("Assembly-CSharp.dll")?;
    let lua_env = assembly.class_from_name("XLua", "LuaEnv");
    let mark = proto.class_from_name("Proto", "SCENE_MAP_MARK");
    let full = proto.class_from_name("Proto", "SC_SCENE_MAP_MARK_SYNC");
    let delta = proto.class_from_name("Proto", "SC_SCENE_MAP_MARK_MODIFY");
    let map = gameplay.class_from_name("Beyond.Gameplay", "MapManager").as_ref()?;
    let sync = map.get_method("Handle_SyncAllMark", 1).as_ref()?;
    let modify = map.get_method("Handle_ModifyMark", 1).as_ref()?;
    if sync.address == 0 || modify.address == 0 ||
        il2cpp::type_name_string(il2cpp::method_get_param(sync, 0)) != "Proto.SC_SCENE_MAP_MARK_SYNC" ||
        il2cpp::type_name_string(il2cpp::method_get_param(modify, 0)) != "Proto.SC_SCENE_MAP_MARK_MODIFY"
    {
        return None;
    }
    let layout = Layout {
        full_marks: offset(full, "sceneMapMarkList_", "Google.Protobuf.Collections.RepeatedField<Proto.SCENE_MAP_MARK>")?,
        changed_marks: offset(delta, "changedList_", "Google.Protobuf.Collections.RepeatedField<Proto.SCENE_MAP_MARK>")?,
        deleted_marks: offset(delta, "deletedInstIdList_", "Google.Protobuf.Collections.RepeatedField<System.String>")?,
        id: offset(mark, "markInstId_", "System.String")?,
        info: offset(mark, "markInfoId_", "System.String")?,
        state: offset(mark, "markState_", "System.Int32")?,
        lua_env: offset(manager, "<luaEnv>k__BackingField", "XLua.LuaEnv")?,
        raw_lua: offset(lua_env, "rawL", "System.IntPtr")?,
    };
    LAYOUT.set(layout).ok()?;
    interceptor.attach(sync.address, sync_marks).ok()?;
    interceptor.attach(modify.address, modify_marks).ok()?;
    Some(())
}

unsafe fn field<T: Copy>(object: *mut c_void, offset: usize) -> T {
    object.cast::<u8>().add(offset).cast::<T>().read()
}

unsafe fn read_string(value: *mut Il2CppString) -> Option<String> {
    let value = value.as_ref()?;
    (value.length <= 128).then(|| value.to_string())
}

unsafe fn for_each(list: *mut c_void, mut visit: impl FnMut(*mut c_void)) {
    if list.is_null() { return; }
    let Some(class) = il2cpp::object_get_class(list).as_ref() else { return; };
    let count = class.get_method("get_Count", 0);
    let get_item = class.get_method("get_Item", 1);
    if count.is_null() || get_item.is_null() { return; }
    let mut exception = ptr::null_mut();
    let boxed = il2cpp::runtime_invoke(count, list, ptr::null_mut(), &mut exception);
    if boxed.is_null() || !exception.is_null() { return; }
    let count = *il2cpp::object_unbox(boxed).cast::<i32>();
    if !(0..=2048).contains(&count) { return; }
    for mut i in 0..count {
        let mut args = [ptr::from_mut(&mut i).cast()];
        let item = il2cpp::runtime_invoke(get_item, list, args.as_mut_ptr(), &mut exception);
        if !exception.is_null() { return; }
        if !item.is_null() { visit(item); }
    }
}

unsafe fn apply_marks(open: &mut HashSet<String>, list: *mut c_void, layout: &Layout) {
    for_each(list, |mark| {
        if read_string(field(mark, layout.info)).as_deref() != Some("mark_dg_pazzle") { return; }
        let Some(id) = read_string(field(mark, layout.id)) else { return; };
        if field::<i32>(mark, layout.state) == 2 {
            open.insert(id);
        } else {
            open.remove(&id);
        }
    });
}

unsafe extern "win64" fn sync_marks(regs: *mut Registers, _: usize) {
    let Some(layout) = LAYOUT.get() else { return; };
    let packet = (*regs).rdx as *mut c_void;
    if !packet.is_null() {
        let mut open = HashSet::new();
        apply_marks(&mut open, field(packet, layout.full_marks), layout);
        if let Ok(mut current) = OPEN.write() { *current = open; }
    }
}

unsafe extern "win64" fn modify_marks(regs: *mut Registers, _: usize) {
    let Some(layout) = LAYOUT.get() else { return; };
    let packet = (*regs).rdx as *mut c_void;
    if packet.is_null() { return; }
    if let Ok(mut open) = OPEN.write() {
        for_each(field(packet, layout.deleted_marks), |id| {
            if let Some(id) = read_string(id.cast()) { open.remove(&id); }
        });
        apply_marks(&mut open, field(packet, layout.changed_marks), layout);
    }
}

type LuaState = *mut c_void;
struct LuaApi {
    push_callback: unsafe extern "win64" fn(LuaState, unsafe extern "win64" fn(LuaState) -> i32, i32),
    set_global: unsafe extern "win64" fn(LuaState, *const u8),
    to_string: unsafe extern "win64" fn(LuaState, i32, *mut usize) -> *const u8,
    push_bool: unsafe extern "win64" fn(LuaState, i32),
}

pub unsafe fn expose_to_map(manager: *mut c_void) -> Option<()> {
    let layout = LAYOUT.get()?;
    if manager.is_null() { return None; }
    let env: *mut c_void = field(manager, layout.lua_env);
    if env.is_null() { return None; }
    let lua: LuaState = field(env, layout.raw_lua);
    if lua.is_null() { return None; }
    if LUA.get().is_none() {
        let module = GetModuleHandleA(s!("xlua.dll")).ok()?;
        let api = LuaApi {
            push_callback: transmute(GetProcAddress(module, s!("lua_pushcclosure"))?),
            set_global: transmute(GetProcAddress(module, s!("lua_setglobal"))?),
            to_string: transmute(GetProcAddress(module, s!("lua_tolstring"))?),
            push_bool: transmute(GetProcAddress(module, s!("lua_pushboolean"))?),
        };
        let _ = LUA.set(api);
    }
    let api = LUA.get()?;
    (api.push_callback)(lua, can_teleport, 0);
    (api.set_global)(lua, s!("AliciaRiftTravelCanTeleport").as_ptr());
    Some(())
}

unsafe extern "win64" fn can_teleport(lua: LuaState) -> i32 {
    let Some(api) = LUA.get() else { return 0; };
    let mut len = 0;
    let value = (api.to_string)(lua, 1, &mut len);
    let allowed = if !value.is_null() && len <= 128 {
        str::from_utf8(slice::from_raw_parts(value, len)).ok().is_some_and(|id| {
            OPEN.read().is_ok_and(|open| open.contains(id))
        })
    } else { false };
    (api.push_bool)(lua, i32::from(allowed));
    1
}
