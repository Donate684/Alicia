use std::ffi::c_void;
use std::sync::OnceLock;

use windows::core::s;
use windows::Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress};

use crate::il2cpp::{self, Il2CppClass, Il2CppDomain, Il2CppField, Il2CppString, MethodInfo};
use super::helpers::{find_class, find_method_exact, invoke_no_throw};

type IsAssignable = unsafe extern "C" fn(*const Il2CppClass, *const Il2CppClass) -> bool;

struct FitApi {
    ugui: *const Il2CppClass,
    is_assignable: IsAssignable,
    preferred_values: *const MethodInfo,
    rect_transform: *const MethodInfo,
    rect: *const MethodInfo,
    rich_text: *const MethodInfo,
    auto_sizing: *const MethodInfo,
}

// All stored pointers refer to loaded IL2CPP metadata. UI objects are never retained.
unsafe impl Send for FitApi {}
unsafe impl Sync for FitApi {}

static FIT_API: OnceLock<FitApi> = OnceLock::new();

type GetFieldValue = unsafe extern "C" fn(*mut c_void, *const Il2CppField, *mut c_void);

struct BadgeApi {
    class: *mut Il2CppClass,
    text_id: *const Il2CppField,
    get_field: GetFieldValue,
    auto_sizing: *const MethodInfo,
    min_size: *const MethodInfo,
    max_size: *const MethodInfo,
    set_min_size: *const MethodInfo,
    set_wrap: *const MethodInfo,
}

unsafe impl Send for BadgeApi {}
unsafe impl Sync for BadgeApi {}

static BADGE_API: OnceLock<BadgeApi> = OnceLock::new();
const NEW_BADGE_ID: &str = "ui_common_new_eng";

pub(super) unsafe fn initialize(domain: *mut Il2CppDomain) {
    let Ok(module) = (unsafe { GetModuleHandleA(s!("GameAssembly.dll")) }) else { return };
    let Some(assignable) = (unsafe { GetProcAddress(module, s!("il2cpp_class_is_assignable_from")) }) else {
        return;
    };

    unsafe {
        let tmp = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TMP_Text");
        if let Some(get_field) = GetProcAddress(module, s!("il2cpp_field_get_value")) {
            let class = find_class(domain, "UI.Beyond.dll", "Beyond.UI", "UIText");
            if !class.is_null() {
                let text_id = il2cpp::class_get_field_from_name(class, b"_textId\0".as_ptr().cast());
                let api = BadgeApi {
                    class,
                    text_id,
                    get_field: std::mem::transmute::<unsafe extern "system" fn() -> isize, GetFieldValue>(get_field),
                    auto_sizing: find_method_exact(tmp, "get_enableAutoSizing", &[]),
                    min_size: find_method_exact(tmp, "get_fontSizeMin", &[]),
                    max_size: find_method_exact(tmp, "get_fontSizeMax", &[]),
                    set_min_size: find_method_exact(tmp, "set_fontSizeMin", &["System.Single"]),
                    set_wrap: find_method_exact(tmp, "set_enableWordWrapping", &["System.Boolean"]),
                };
                if !text_id.is_null() && il2cpp::type_name_string(il2cpp::field_get_type(text_id)) == "System.String"
                    && [api.auto_sizing, api.min_size, api.max_size, api.set_min_size, api.set_wrap].iter().all(|m| !m.is_null())
                    && BADGE_API.set(api).is_ok()
                {
                    println!("[I18n] Item badge sizing initialized");
                }
            }
        }
        let ugui = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TextMeshProUGUI");
        let rect_transform = find_class(domain, "UnityEngine.CoreModule.dll", "UnityEngine", "RectTransform");
        if tmp.is_null() || ugui.is_null() || rect_transform.is_null() {
            return;
        }

        let api = FitApi {
            ugui,
            is_assignable: std::mem::transmute::<unsafe extern "system" fn() -> isize, IsAssignable>(assignable),
            preferred_values: find_method_exact(tmp, "GetPreferredValues", &["System.String", "System.Single", "System.Single"]),
            rect_transform: find_method_exact(tmp, "get_rectTransform", &[]),
            rect: find_method_exact(rect_transform, "get_rect", &[]),
            rich_text: find_method_exact(tmp, "get_richText", &[]),
            auto_sizing: find_method_exact(tmp, "get_enableAutoSizing", &[]),
        };
        let required = [
            (api.preferred_values, "UnityEngine.Vector2"),
            (api.rect_transform, "UnityEngine.RectTransform"),
            (api.rect, "UnityEngine.Rect"),
            (api.rich_text, "System.Boolean"),
            (api.auto_sizing, "System.Boolean"),
        ];
        if required.into_iter().all(|(method, result)| {
            !method.is_null() && il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == result
        }) && FIT_API.set(api).is_ok() {
            println!("[I18n] Short Russian label fitting initialized");
        }
    }
}

pub(super) unsafe fn configure_new_badge(object: *mut c_void) {
    let Some(api) = BADGE_API.get() else { return };
    if object.is_null() || !super::translation_store::enabled() {
        return;
    }
    unsafe {
        if il2cpp::object_get_class(object) != api.class {
            return;
        }
        let mut id: *mut Il2CppString = std::ptr::null_mut();
        (api.get_field)(object, api.text_id, std::ptr::from_mut(&mut id).cast());
        if id.is_null() || (*id).length as usize != NEW_BADGE_ID.len() || (*id).to_string() != NEW_BADGE_ID {
            return;
        }
        if unbox::<bool>(invoke_no_throw(api.auto_sizing, object, &mut [], "TMP_Text.get_enableAutoSizing")) != Some(true) {
            return;
        }
        let min = unbox::<f32>(invoke_no_throw(api.min_size, object, &mut [], "TMP_Text.get_fontSizeMin"));
        let max = unbox::<f32>(invoke_no_throw(api.max_size, object, &mut [], "TMP_Text.get_fontSizeMax"));
        if let (Some(min), Some(max)) = (min, max) {
            if let Some(mut target) = badge_min_size(min, max) {
                invoke_no_throw(api.set_min_size, object, &mut [std::ptr::from_mut(&mut target).cast()],
                    "TMP_Text.set_fontSizeMin");
                let mut wrap = false;
                invoke_no_throw(api.set_wrap, object, &mut [std::ptr::from_mut(&mut wrap).cast()],
                    "TMP_Text.set_enableWordWrapping");
            }
        }
    }
}

fn badge_min_size(min: f32, max: f32) -> Option<f32> {
    // The source badge enables auto-size but fixes both endpoints to 15pt.
    ((min - 15.0).abs() < 0.01 && (max - 15.0).abs() < 0.01).then_some(10.5)
}

pub(super) unsafe fn fit_short_label(
    object: *mut c_void,
    text: *mut Il2CppString,
) -> Option<*mut Il2CppString> {
    let api = FIT_API.get()?;
    if object.is_null() || text.is_null() {
        return None;
    }

    unsafe {
        if !(3..=12).contains(&(*text).length) {
            return None;
        }
        let label = (*text).to_string();
        if !is_short_label(&label) {
            return None;
        }

        let class = il2cpp::object_get_class(object);
        if class.is_null() || !(api.is_assignable)(api.ugui, class) {
            return None;
        }
        if unbox::<bool>(invoke_no_throw(api.rich_text, object, &mut [], "TMP_Text.get_richText")) != Some(true)
            || unbox::<bool>(invoke_no_throw(api.auto_sizing, object, &mut [], "TMP_Text.get_enableAutoSizing")) != Some(false)
        {
            return None;
        }

        let transform = invoke_no_throw(api.rect_transform, object, &mut [], "TMP_Text.get_rectTransform");
        if transform.is_null() {
            return None;
        }
        let [_, _, width, height] = unbox::<[f32; 4]>(invoke_no_throw(
            api.rect, transform, &mut [], "RectTransform.get_rect",
        ))?;
        if !valid_box(width, height) {
            return None;
        }

        let mut unbounded_width = 32_768.0_f32;
        let mut unbounded_height = 32_768.0_f32;
        let mut args = [
            text.cast(),
            std::ptr::from_mut(&mut unbounded_width).cast(),
            std::ptr::from_mut(&mut unbounded_height).cast(),
        ];
        let [preferred_width, preferred_height] = unbox::<[f32; 2]>(invoke_no_throw(
            api.preferred_values, object, &mut args, "TMP_Text.GetPreferredValues",
        ))?;
        let scale = fit_percent(width, height, preferred_width, preferred_height)?;
        let replacement = il2cpp::string_from_str(&format!("<nobr><size={scale}%>{label}</size></nobr>"));
        (!replacement.is_null()).then_some(replacement)
    }
}

unsafe fn unbox<T: Copy>(object: *mut c_void) -> Option<T> {
    if object.is_null() {
        return None;
    }
    unsafe { il2cpp::object_unbox(object).cast::<T>().as_ref().copied() }
}

fn is_short_label(text: &str) -> bool {
    (3..=12).contains(&text.chars().count())
        && text.chars().all(|c| matches!(c, 'А'..='Я' | 'Ё'))
}

fn valid_box(width: f32, height: f32) -> bool {
    (8.0..=256.0).contains(&width) && (8.0..=96.0).contains(&height)
}

fn fit_percent(width: f32, height: f32, preferred_width: f32, preferred_height: f32) -> Option<u8> {
    if !valid_box(width, height)
        || !preferred_width.is_finite() || !preferred_height.is_finite()
        || preferred_width <= width || preferred_height <= 0.0
    {
        return None;
    }

    // A small margin absorbs pixel rounding. Keep very narrow layouts readable
    // by letting the prefab handle strings that would need more than 30% shrink.
    let percent = (98.0 * (width / preferred_width).min(height / preferred_height)).floor() as u8;
    (70..100).contains(&percent).then_some(percent)
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn matches_plain_uppercase_russian_badges_only() {
        assert!(is_short_label("НОВОЕ"));
        assert!(is_short_label("ЕЩЁ"));
        for text in ["NEW", "новое", "НОВАЯ ЦЕЛЬ", "НОВОЕ\n", "<b>НОВОЕ</b>", "12", "СВЕРХДЛИННОЕСЛОВО"] {
            assert!(!is_short_label(text), "{text}");
        }
    }

    #[test]
    fn fits_minor_overflow_and_preserves_existing_size_otherwise() {
        assert_eq!(fit_percent(44.0, 24.0, 52.0, 22.0), Some(82));
        assert_eq!(fit_percent(44.0, 24.0, 42.0, 22.0), None);
        assert_eq!(fit_percent(44.0, 24.0, 90.0, 22.0), None);
        assert_eq!(fit_percent(0.0, 24.0, 50.0, 22.0), None);
        assert_eq!(fit_percent(44.0, 24.0, f32::NAN, 22.0), None);
    }

    #[test]
    fn unlocks_the_original_badge_range_once() {
        assert_eq!(badge_min_size(15.0, 15.0), Some(10.5));
        assert_eq!(badge_min_size(10.5, 15.0), None);
        assert_eq!(badge_min_size(24.0, 24.0), None);
    }
}
