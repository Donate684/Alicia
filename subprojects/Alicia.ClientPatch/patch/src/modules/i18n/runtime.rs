use super::helpers::{find_class, find_method_exact};
use super::{translation_store, HgContext, I18n};
use crate::il2cpp::{self, Il2CppDomain, Il2CppString, MethodInfo};
use ilhook::x64::Registers;
use std::collections::HashSet;
use std::sync::atomic::{AtomicUsize, Ordering};

static ID_GETTER: AtomicUsize = AtomicUsize::new(0);
static ID_METHOD: AtomicUsize = AtomicUsize::new(0);

pub(super) unsafe fn initialize(domain: *mut Il2CppDomain, context: &mut HgContext<I18n>) {
    translation_store::start();
    let mut hooked = HashSet::new();
    let mut key_hook = false;
    let mut getter_hook = false;
    unsafe {
        #[cfg(feature = "diagnostics")]
        write_method_diagnostics(domain);
        let utils = find_class(domain, "Common.Beyond.dll", "Beyond.I18n", "I18nUtils");
        let method = find_method_exact(utils, "GetText", &["Beyond.Cfg.I18nText"]);
        if compatible(method, true) && hooked.insert((*method).address) {
            match context.interceptor.replace((*method).address, get_localized_text) {
                Ok(()) => { key_hook = true; println!("[I18n] Key translation hook installed"); }
                Err(error) => println!("[I18n] Key hook failed: {error}"),
            }
        }
        let text = find_class(domain, "Common.Beyond.dll", "Beyond.Cfg", "I18nText");
        let id = find_method_exact(text, "get_id", &[]);
        if compatible(id, false) {
            ID_METHOD.store(id as usize, Ordering::Release);
            ID_GETTER.store((*id).address, Ordering::Release);
        }
        let method = find_method_exact(text, "get_text", &[]);
        if compatible(method, false) && hooked.insert((*method).address) {
            match context.interceptor.replace((*method).address, get_table_text) {
                Ok(()) => { getter_hook = true; println!("[I18n] Table text translation hook installed"); }
                Err(error) => println!("[I18n] Table text hook failed: {error}"),
            }
        }
        let s2_map = find_class_any_assembly(domain, "Beyond.SparkBuffer.Runtime.Wrapper", "S2StringMap");
        if s2_map.is_null() {
            println!("[I18n] S2StringMap class not found");
        } else {
            let try_get = {
                let exact = find_method_exact(s2_map, "TryGetValue", &["System.String", "System.String&"]);
                if !exact.is_null() { exact } else { (*s2_map).get_method("TryGetValue", 2) as *const MethodInfo }
            };
            if !try_get.is_null()
                && (*try_get).address != 0
                && il2cpp::type_name_string(il2cpp::method_get_param(try_get, 0)) == "System.String"
                && il2cpp::type_name_string(il2cpp::method_get_param(try_get, 1)) == "System.String&"
                && hooked.insert((*try_get).address)
            {
                match context.interceptor.replace((*try_get).address, try_get_s2_string_map_value) {
                    Ok(()) => println!("[I18n] S2StringMap::TryGetValue hook installed @ {:#x}", (*try_get).address),
                    Err(error) => println!("[I18n] S2StringMap::TryGetValue hook failed: {error}"),
                }
            } else {
                println!("[I18n] S2StringMap::TryGetValue not hooked (ptr={try_get:?})");
            }
            let get_item = {
                let exact = find_method_exact(s2_map, "get_Item", &["System.String"]);
                if !exact.is_null() { exact } else { (*s2_map).get_method("get_Item", 1) as *const MethodInfo }
            };
            if compatible(get_item, false)
                && il2cpp::method_get_param_count(get_item) == 1
                && il2cpp::type_name_string(il2cpp::method_get_param(get_item, 0)) == "System.String"
                && hooked.insert((*get_item).address)
            {
                match context.interceptor.replace((*get_item).address, get_s2_string_map_item) {
                    Ok(()) => println!("[I18n] S2StringMap::get_Item hook installed @ {:#x}", (*get_item).address),
                    Err(error) => println!("[I18n] S2StringMap::get_Item hook failed: {error}"),
                }
            }
        }
    }
    translation_store::set_hook_status(key_hook, getter_hook);
    println!("[I18n] Runtime ready: key={key_hook}, getter={getter_hook}; exact UI text fallback enabled");
}

#[cfg(feature = "diagnostics")]
unsafe fn write_method_diagnostics(domain: *mut Il2CppDomain) {
    use std::ffi::{c_void, CStr};
    let mut report = String::new();
    unsafe {
        for (namespace, name) in [("Beyond.I18n", "I18nUtils"), ("Beyond.Cfg", "I18nText"), ("Beyond.Cfg", "I18nTextTable")] {
            let class = find_class(domain, "Common.Beyond.dll", namespace, name);
            report.push_str(&format!("{namespace}.{name}: {class:?}\n"));
            if class.is_null() { continue; }
            let mut iter: *mut c_void = std::ptr::null_mut();
            loop {
                let method = il2cpp::class_get_methods(class, &mut iter);
                if method.is_null() { break; }
                let name = CStr::from_ptr(il2cpp::method_get_name(method)).to_string_lossy();
                let args = (0..il2cpp::method_get_param_count(method)).map(|index| il2cpp::type_name_string(il2cpp::method_get_param(method, index))).collect::<Vec<_>>();
                let mut implementation = 0;
                let flags = il2cpp::method_get_flags(method, &mut implementation);
                report.push_str(&format!("{name}({}) -> {} flags={flags:x} @ {:x}\n", args.join(", "), il2cpp::type_name_string(il2cpp::method_get_return_type(method)), (*method).address));
            }
        }
        let s2_map = find_class_any_assembly(domain, "Beyond.SparkBuffer.Runtime.Wrapper", "S2StringMap");
        report.push_str(&format!("Beyond.SparkBuffer.Runtime.Wrapper.S2StringMap: {s2_map:?}\n"));
        if !s2_map.is_null() {
            let mut iter: *mut c_void = std::ptr::null_mut();
            loop {
                let method = il2cpp::class_get_methods(s2_map, &mut iter);
                if method.is_null() { break; }
                let name = CStr::from_ptr(il2cpp::method_get_name(method)).to_string_lossy();
                let args = (0..il2cpp::method_get_param_count(method)).map(|index| il2cpp::type_name_string(il2cpp::method_get_param(method, index))).collect::<Vec<_>>();
                let mut implementation = 0;
                let flags = il2cpp::method_get_flags(method, &mut implementation);
                report.push_str(&format!("S2StringMap.{name}({}) -> {} flags={flags:x} @ {:x}\n", args.join(", "), il2cpp::type_name_string(il2cpp::method_get_return_type(method)), (*method).address));
            }
            let try_get = (*s2_map).get_method("TryGetValue", 2);
            report.push_str(&format!("S2StringMap.get_method(TryGetValue, 2): {try_get:?} @ {:#x}\n", if try_get.is_null() { 0 } else { (*try_get).address }));
            if !try_get.is_null() {
                let args = (0..il2cpp::method_get_param_count(try_get)).map(|index| il2cpp::type_name_string(il2cpp::method_get_param(try_get, index))).collect::<Vec<_>>();
                report.push_str(&format!("  sig: ({}) -> {}\n", args.join(", "), il2cpp::type_name_string(il2cpp::method_get_return_type(try_get))));
            }
        }
    }
    let _ = std::fs::write(translation_store::client_directory().join("alicia_i18n_methods.log"), report);
}

unsafe fn compatible(method: *const MethodInfo, is_static: bool) -> bool {
    unsafe {
        if method.is_null() || (*method).address == 0 { return false; }
        let mut implementation_flags = 0;
        let flags = il2cpp::method_get_flags(method, &mut implementation_flags);
        ((flags & 0x10) != 0) == is_static &&
            il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == "System.String"
    }
}

unsafe fn managed_translation(value: *mut Il2CppString, by_id: bool) -> Option<usize> {
    unsafe {
        if value.is_null() || (*value).length > 65536 { return None; }
        let source = (*value).to_string();
        let translated = if by_id { translation_store::translate_id(&source) } else { translation_store::translate_text(&source) }?;
        let result = il2cpp::string_from_str(&translated);
        if result.is_null() { None } else { Some(result as usize) }
    }
}

unsafe extern "win64" fn get_localized_text(registers: *mut Registers, original: usize, _: usize) -> usize {
    unsafe {
        // TAlpha takes an I18nText wrapper, not a managed string. Preserve its ABI
        // and translate the returned text; its instance getter handles exact ID lookup.
        let original: unsafe extern "win64" fn(u64, u64) -> usize = std::mem::transmute(original);
        let result = original((*registers).rcx, (*registers).rdx);
        managed_translation(result as *mut Il2CppString, false).unwrap_or(result)
    }
}
unsafe extern "win64" fn get_table_text(registers: *mut Registers, original: usize, _: usize) -> usize {
    unsafe {
        // Instance getter: preserve this and MethodInfo, translate before callers format parameters.
        let id_getter = ID_GETTER.load(Ordering::Acquire);
        if id_getter != 0 && (*registers).rcx != 0 {
            let getter: unsafe extern "win64" fn(u64, usize) -> *mut Il2CppString = std::mem::transmute(id_getter);
            let id = getter((*registers).rcx, ID_METHOD.load(Ordering::Acquire));
            if let Some(result) = managed_translation(id, true) { return result; }
        }
        let original: unsafe extern "win64" fn(u64, u64) -> usize = std::mem::transmute(original);
        let result = original((*registers).rcx, (*registers).rdx);
        managed_translation(result as *mut Il2CppString, false).unwrap_or(result)
    }
}

unsafe fn find_class_any_assembly(
    domain: *mut Il2CppDomain,
    ns: &str,
    cls_name: &str,
) -> *mut crate::il2cpp::Il2CppClass {
    unsafe {
        let mut size: usize = 0;
        let assemblies = il2cpp::domain_get_assemblies(domain, &mut size);
        if assemblies.is_null() || size == 0 {
            return std::ptr::null_mut();
        }
        for i in 0..size {
            let asm = *assemblies.add(i);
            if asm.is_null() { continue; }
            let img = (*asm).get_image();
            if img.is_null() { continue; }
            let cls = (*img).class_from_name(ns, cls_name);
            if !cls.is_null() {
                return cls;
            }
        }
        std::ptr::null_mut()
    }
}

unsafe extern "win64" fn try_get_s2_string_map_value(
    registers: *mut Registers,
    original: usize,
    _: usize,
) -> usize {
    unsafe {
        let key_ptr = (*registers).rdx as *mut Il2CppString;
        let out_ptr = (*registers).r8 as *mut *mut Il2CppString;
        let orig: unsafe extern "win64" fn(u64, u64, u64, u64) -> usize = std::mem::transmute(original);
        let ret = orig((*registers).rcx, (*registers).rdx, (*registers).r8, (*registers).r9);
        if (ret & 0xff) != 0 && !out_ptr.is_null() {
            if let Some(new_str) = managed_translation(key_ptr, true) {
                *out_ptr = new_str as *mut Il2CppString;
            }
        }
        ret
    }
}

unsafe extern "win64" fn get_s2_string_map_item(
    registers: *mut Registers,
    original: usize,
    _: usize,
) -> usize {
    unsafe {
        let key_ptr = (*registers).rdx as *mut Il2CppString;
        let orig: unsafe extern "win64" fn(u64, u64, u64) -> usize = std::mem::transmute(original);
        let result = orig((*registers).rcx, (*registers).rdx, (*registers).r8);
        if result != 0 {
            if let Some(new_str) = managed_translation(key_ptr, true) {
                return new_str;
            }
        }
        result
    }
}
