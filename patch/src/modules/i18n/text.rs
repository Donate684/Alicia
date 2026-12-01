use std::ffi::c_void;
use crate::il2cpp::{self, Il2CppString, MethodInfo};
use std::collections::HashSet;
use std::sync::{LazyLock, Mutex};
use ilhook::x64::Registers;
use super::helpers::*;
use super::font::ensure_cyrillic_font;

pub(super) unsafe fn install_text_overloads(
    domain: *mut crate::il2cpp::Il2CppDomain,
    context: &mut super::HgContext<super::I18n>,
    hooked: &mut HashSet<usize>,
) {
    // TMP frequently uses SetText(string, bool) and formatted overloads rather
    // than SetText(string). All instance overloads have the string in RDX.
    unsafe {
        for (assembly, namespace, name) in [
            ("Unity.TextMeshPro.dll", "TMPro", "TMP_Text"),
            ("Unity.TextMeshPro.dll", "TMPro", "TextMeshProUGUI"),
            ("Unity.TextMeshPro.dll", "TMPro", "TextMeshPro"),
            ("UI.Beyond.dll", "Beyond.UI", "UIText"),
        ] {
            let class = find_class(domain, assembly, namespace, name);
            if class.is_null() { continue; }
            let mut iterator = std::ptr::null_mut();
            loop {
                let method = il2cpp::class_get_methods(class, &mut iterator);
                if method.is_null() { break; }
                let method_name = std::ffi::CStr::from_ptr(il2cpp::method_get_name(method)).to_string_lossy();
                if !matches!(method_name.as_ref(), "set_text" | "SetText") ||
                    il2cpp::method_get_param_count(method) == 0 || (*method).address == 0 { continue; }
                let mut implementation_flags = 0;
                if il2cpp::method_get_flags(method, &mut implementation_flags) & 0x10 != 0 ||
                    il2cpp::type_name_string(il2cpp::method_get_param(method, 0)) != "System.String" { continue; }
                if hooked.insert((*method).address) {
                    match context.interceptor.attach((*method).address, on_tmp_set_text_rdx) {
                        Ok(()) => println!("[I18n] Hooked {namespace}.{name}::{method_name} string overload"),
                        Err(error) => println!("[I18n] UI string overload hook failed: {error}"),
                    }
                }
            }
        }
    }
}
pub(super) static TEXT_API: LazyLock<Mutex<Option<TextApi>>> = LazyLock::new(|| Mutex::new(None));
static SEEN_TEXTS: LazyLock<Mutex<HashSet<String>>> = LazyLock::new(|| Mutex::new(HashSet::new()));

pub(super) struct TextApi {
    pub(super) tmp_get_text: *const MethodInfo,
    pub(super) tmp_set_text: *const MethodInfo,
    pub(super) ui_get_text: *const MethodInfo,
    pub(super) ui_set_text: *const MethodInfo,
}

unsafe impl Sync for TextApi {}
unsafe impl Send for TextApi {}

pub(super) unsafe extern "win64" fn on_tmp_set_text_rdx(reg: *mut Registers, _: usize) {
    unsafe {
        let this_ptr = (*reg).rcx as *mut c_void;
        let str_ptr = (*reg).rdx as *mut Il2CppString;
        if let Some(new_ptr) = process_text(str_ptr) {
            ensure_cyrillic_font(this_ptr);
            (*reg).rdx = new_ptr as u64;
        }
    }
}

pub(super) unsafe extern "win64" fn on_legacy_set_text_rdx(reg: *mut Registers, _: usize) {
    unsafe {
        let str_ptr = (*reg).rdx as *mut Il2CppString;
        if let Some(new_ptr) = process_text(str_ptr) {
            (*reg).rdx = new_ptr as u64;
        }
    }
}

pub(super) unsafe extern "win64" fn on_static_set_text_rcx(reg: *mut Registers, _: usize) {
    unsafe {
        let str_ptr = (*reg).rcx as *mut Il2CppString;
        if let Some(new_ptr) = process_text(str_ptr) {
            (*reg).rcx = new_ptr as u64;
        }
    }
}

pub(super) unsafe extern "win64" fn on_tmp_enable(reg: *mut Registers, _: usize) {
    unsafe {
        let this_ptr = (*reg).rcx as *mut c_void;
        if this_ptr.is_null() {
            return;
        }
        let (get_m, set_m) = match TEXT_API.lock() {
            Ok(g) => match g.as_ref() {
                Some(a) => (a.tmp_get_text, a.tmp_set_text),
                None => return,
            },
            Err(_) => return,
        };
        let str_ptr = invoke_no_throw(get_m, this_ptr, &mut [], "TMP_Text.get_text") as *mut Il2CppString;
        if let Some(new_ptr) = process_text(str_ptr) {
            ensure_cyrillic_font(this_ptr);
            let mut args = [new_ptr.cast::<c_void>()];
            invoke_no_throw(set_m, this_ptr, &mut args, "TMP_Text.set_text");
        }
    }
}

pub(super) unsafe extern "win64" fn on_ui_text_enable(reg: *mut Registers, _: usize) {
    unsafe {
        let this_ptr = (*reg).rcx as *mut c_void;
        if this_ptr.is_null() {
            return;
        }
        let (get_m, set_m) = match TEXT_API.lock() {
            Ok(g) => match g.as_ref() {
                Some(a) => (a.ui_get_text, a.ui_set_text),
                None => return,
            },
            Err(_) => return,
        };
        let str_ptr = invoke_no_throw(get_m, this_ptr, &mut [], "UI.Text.get_text") as *mut Il2CppString;
        if let Some(new_ptr) = process_text(str_ptr) {
            let mut args = [new_ptr.cast::<c_void>()];
            invoke_no_throw(set_m, this_ptr, &mut args, "UI.Text.set_text");
        }
    }
}

unsafe fn process_text(str_ptr: *mut Il2CppString) -> Option<*mut Il2CppString> {
    if !super::translation_store::enabled() { return None; }
    if str_ptr.is_null() {
        return None;
    }
    unsafe {
        let len = (*str_ptr).length;
        if len == 0 || len > 8192 {
            return None;
        }
        let original = (*str_ptr).to_string();
        if let Some(translated) = super::translation_store::translate_text(&original) {
            let first_time = SEEN_TEXTS
                .lock()
                .map(|mut s| s.insert(original.clone()))
                .unwrap_or(true);
            if first_time {
                println!("[I18n] Replaced: {:?} -> {:?}", original, translated);
            }
            let new_str = il2cpp::string_from_str(&translated);
            if !new_str.is_null() {
                return Some(new_str);
            }
        }
        // Key/getter hooks may already have returned Russian before the UI setter.
        // Run the existing main-thread font fallback for these strings as well.
        if original.chars().any(|c| ('\u{0400}'..='\u{052f}').contains(&c)) {
            return Some(str_ptr);
        }
        None
    }
}

fn translate_prototype(text: &str) -> Option<String> {
    if text.starts_with("Failed to acquire network configurations.") {
        let code = text
            .split("Error code:")
            .nth(1)
            .map(str::trim)
            .filter(|s| !s.is_empty())
            .unwrap_or("0");
        return Some(format!(
            "Не удалось получить сетевые конфигурации. Проверьте подключение к сети и повторите попытку.\nКод ошибки: {code}"
        ));
    }

    match text {
        "Confirm" => Some("Подтвердить".to_string()),
        "服务器" => Some("Сервер".to_string()),
        "用户名" => Some("UID".to_string()),
        "删除存档" => Some("Удалить сейв".to_string()),
        "登录" => Some("Войти".to_string()),
        "请选择要使用的服务器" => Some("Выберите сервер".to_string()),
        "当前账号" => Some("Текущий UID".to_string()),
        _ => None,
    }
}
