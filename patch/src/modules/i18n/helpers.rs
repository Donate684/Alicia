use std::ffi::c_void;
use crate::il2cpp::{self, Il2CppClass, Il2CppDomain, MethodInfo};
use std::ffi::CStr;
pub(super) unsafe fn find_class(
    domain: *mut Il2CppDomain,
    asm_name: &str,
    ns: &str,
    cls_name: &str,
) -> *mut Il2CppClass {
    unsafe {
        let asm = (*domain).assembly_open(asm_name);
        if asm.is_null() {
            return std::ptr::null_mut();
        }
        let img = (*asm).get_image();
        if img.is_null() {
            return std::ptr::null_mut();
        }
        (*img).class_from_name(ns, cls_name)
    }
}

pub(super) unsafe fn find_method_addr(
    domain: *mut Il2CppDomain,
    asm_name: &str,
    ns: &str,
    cls_name: &str,
    method_name: &str,
    argc: i32,
) -> Option<usize> {
    unsafe {
        let cls = find_class(domain, asm_name, ns, cls_name);
        if cls.is_null() {
            return None;
        }
        let method = (*cls).get_method(method_name, argc);
        if method.is_null() || (*method).address == 0 {
            return None;
        }
        Some((*method).address)
    }
}

pub(super) unsafe fn find_method_exact(
    cls: *mut Il2CppClass,
    method_name: &str,
    expected_params: &[&str],
) -> *const MethodInfo {
    if cls.is_null() {
        return std::ptr::null();
    }
    unsafe {
        let mut iter: *mut c_void = std::ptr::null_mut();
        loop {
            let m = il2cpp::class_get_methods(cls, &mut iter);
            if m.is_null() {
                break;
            }
            let name_ptr = il2cpp::method_get_name(m);
            let name = if name_ptr.is_null() {
                ""
            } else {
                CStr::from_ptr(name_ptr).to_str().unwrap_or("")
            };
            if name != method_name {
                continue;
            }
            let argc = il2cpp::method_get_param_count(m) as usize;
            if argc != expected_params.len() {
                continue;
            }
            let mut matched = true;
            for (i, expected) in expected_params.iter().enumerate() {
                let p_ty = il2cpp::method_get_param(m, i as u32);
                let p_name = il2cpp::type_name_string(p_ty);
                if p_name != *expected {
                    matched = false;
                    break;
                }
            }
            if matched {
                return m;
            }
        }
        std::ptr::null()
    }
}

pub(super) unsafe fn invoke_no_throw(
    method: *const MethodInfo,
    obj: *mut c_void,
    params: &mut [*mut c_void],
    label: &str,
) -> *mut c_void {
    if method.is_null() {
        return std::ptr::null_mut();
    }
    unsafe {
        let mut exc: *mut c_void = std::ptr::null_mut();
        let params_ptr = if params.is_empty() {
            std::ptr::null_mut()
        } else {
            params.as_mut_ptr()
        };
        let ret = il2cpp::runtime_invoke(method, obj, params_ptr, &mut exc);
        if !exc.is_null() {
            println!("[Font] Exception in {label}: {exc:?}");
            return std::ptr::null_mut();
        }
        ret
    }
}

