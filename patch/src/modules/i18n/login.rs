use std::ffi::c_void;
use crate::il2cpp::{self, Il2CppDomain, Il2CppString};
use ilhook::x64::Registers;
use super::{HgContext, I18n};
use super::helpers::*;
pub(super) unsafe fn init_mock_login_skip(domain: *mut Il2CppDomain, ctx: &mut HgContext<I18n>) {
    unsafe {
        let login_ctrl = find_class(domain, "Assembly-CSharp.dll", "Beyond", "LoginController");
        let m = find_method_exact(
            login_ctrl,
            "MockLoginWithCallback",
            &["System.String", "System.Action`1<System.String>"],
        );
        // Fallback by name + arity in case IL2CPP formats generic Action differently
        let m = if m.is_null() && !login_ctrl.is_null() {
            (*login_ctrl).get_method("MockLoginWithCallback", 2)
        } else {
            m
        };
        if !m.is_null() && (*m).address != 0 {
            match ctx.interceptor.replace((*m).address, on_mock_login_with_callback) {
                Ok(()) => println!(
                    "[Login] Auto-skip MockLogin hooked @ {:#x}",
                    (*m).address
                ),
                Err(e) => println!("[Login] Failed to hook MockLogin: {e}"),
            }
        } else {
            println!("[Login] MockLoginWithCallback not found");
        }
    }
}

fn read_configured_uid(default_uid: &str) -> String {
    if let Ok(exe) = std::env::current_exe() {
        if let Some(dir) = exe.parent() {
            let uid_path = dir.join("uid.txt");
            if let Ok(raw) = std::fs::read_to_string(&uid_path) {
                let trimmed = raw.trim();
                if !trimmed.is_empty() {
                    return trimmed.to_string();
                }
            }
        }
    }
    if !default_uid.is_empty() {
        default_uid.to_string()
    } else {
        "000000001".to_string()
    }
}

unsafe extern "win64" fn on_mock_login_with_callback(
    regs: *mut Registers,
    _ori_func_ptr: usize,
    _: usize,
) -> usize {
    unsafe {
        let default_ptr = (*regs).rdx as *mut Il2CppString;
        let callback_obj = (*regs).r8 as *mut c_void;

        let default_uid = if !default_ptr.is_null() && (*default_ptr).length <= 256 {
            (*default_ptr).to_string()
        } else {
            String::new()
        };
        let uid = read_configured_uid(&default_uid);
        println!("[Login] Skipping MockLogin window -> UID={uid}");

        if !callback_obj.is_null() {
            let cb_cls = il2cpp::object_get_class(callback_obj);
            if !cb_cls.is_null() {
                let invoke_m = (*cb_cls).get_method("Invoke", 1);
                if !invoke_m.is_null() {
                    let uid_str = il2cpp::string_from_str(&uid);
                    let mut args = [uid_str.cast::<c_void>()];
                    invoke_no_throw(invoke_m, callback_obj, &mut args, "Action<string>.Invoke");
                }
            }
        }
    }
    0
}

