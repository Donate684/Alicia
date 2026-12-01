use std::ffi::c_void;
use crate::il2cpp;
use std::sync::atomic::Ordering;
use super::font_api::*;
use super::helpers::*;
pub(super) unsafe fn unbox_i32(obj: *mut c_void) -> Option<i32> {
    if obj.is_null() {
        return None;
    }
    unsafe { Some(*(obj.cast::<u8>().add(std::mem::size_of::<u128>()).cast::<i32>())) }
}

unsafe fn unbox_bool(obj: *mut c_void) -> bool {
    if obj.is_null() {
        return false;
    }
    unsafe { *(obj.cast::<u8>().add(std::mem::size_of::<u128>())) != 0 }
}

unsafe fn add_to_font_list(list_obj: *mut c_void, font_asset: *mut c_void, label: &str) {
    if list_obj.is_null() || font_asset.is_null() {
        return;
    }
    unsafe {
        let list_cls = il2cpp::object_get_class(list_obj);
        if list_cls.is_null() {
            return;
        }
        let contains_m = (*list_cls).get_method("Contains", 1);
        if !contains_m.is_null() {
            let mut args = [font_asset];
            let ret = invoke_no_throw(contains_m, list_obj, &mut args, "List.Contains");
            if unbox_bool(ret) {
                return;
            }
        }
        let add_m = (*list_cls).get_method("Add", 1);
        if !add_m.is_null() {
            let mut args = [font_asset];
            invoke_no_throw(add_m, list_obj, &mut args, label);
            println!("[Font] Added Cyrillic fallback TMP_FontAsset to {label}");
        }
    }
}

unsafe fn try_create_cyrillic_tmp_font(api: &FontApi) -> *mut c_void {
    unsafe {
        if api.font_cls.is_null()
            || api.internal_create_font.is_null()
            || api.create_tmp_font_asset.is_null()
        {
            return std::ptr::null_mut();
        }

        let font_obj = il2cpp::object_new(api.font_cls);
        if font_obj.is_null() {
            return std::ptr::null_mut();
        }
        let name_str = il2cpp::string_from_str("Arial");
        let mut create_args = [font_obj, name_str.cast::<c_void>()];
        invoke_no_throw(
            api.internal_create_font,
            std::ptr::null_mut(),
            &mut create_args,
            "Font.Internal_CreateFont",
        );

        let _ = il2cpp::gchandle_new(font_obj, false);
        DUMMY_FONT_PTR.store(font_obj as usize, Ordering::Release);

        let mut asset_args = [font_obj];
        let tmp_asset = invoke_no_throw(
            api.create_tmp_font_asset,
            std::ptr::null_mut(),
            &mut asset_args,
            "TMP_FontAsset.CreateFontAsset",
        );
        println!("[Font] TMP_FontAsset.CreateFontAsset(arial_proxy) -> {tmp_asset:?}");
        if !tmp_asset.is_null() {
            let _ = il2cpp::gchandle_new(tmp_asset, false);
        }
        tmp_asset
    }
}

pub(super) unsafe fn ensure_cyrillic_font(tmp_text_obj: *mut c_void) {
    unsafe {
        let (
            font_cls,
            internal_create_font,
            load_font_face_path,
            create_tmp_font_asset,
            get_tmp_settings_fallbacks,
            get_tmp_settings_default_font,
            get_tmp_text_font,
            get_font_asset_fallbacks,
        ) = {
            let Ok(g) = FONT_API.lock() else { return };
            let Some(a) = g.as_ref() else { return };
            (
                a.font_cls,
                a.internal_create_font,
                a.load_font_face_path,
                a.create_tmp_font_asset,
                a.get_tmp_settings_fallbacks,
                a.get_tmp_settings_default_font,
                a.get_tmp_text_font,
                a.get_font_asset_fallbacks,
            )
        };
        let api = FontApi {
            font_cls,
            internal_create_font,
            load_font_face_path,
            create_tmp_font_asset,
            get_tmp_settings_fallbacks,
            get_tmp_settings_default_font,
            get_tmp_text_font,
            get_font_asset_fallbacks,
        };

        let mut cyril_font = CYRILLIC_FONT_ASSET.load(Ordering::Acquire) as *mut c_void;
        if cyril_font.is_null() {
            cyril_font = try_create_cyrillic_tmp_font(&api);
            if !cyril_font.is_null() {
                CYRILLIC_FONT_ASSET.store(cyril_font as usize, Ordering::Release);
            }
        }

        if cyril_font.is_null() {
            return;
        }

        if !GLOBAL_FALLBACK_ADDED.swap(true, Ordering::AcqRel) {
            if !api.get_tmp_settings_fallbacks.is_null() {
                let list = invoke_no_throw(
                    api.get_tmp_settings_fallbacks,
                    std::ptr::null_mut(),
                    &mut [],
                    "TMP_Settings.get_fallbackFontAssets",
                );
                add_to_font_list(list, cyril_font, "TMP_Settings.fallbackFontAssets");
            }
            if !api.get_tmp_settings_default_font.is_null() && !api.get_font_asset_fallbacks.is_null()
            {
                let def_font = invoke_no_throw(
                    api.get_tmp_settings_default_font,
                    std::ptr::null_mut(),
                    &mut [],
                    "TMP_Settings.get_defaultFontAsset",
                );
                if !def_font.is_null() {
                    let list = invoke_no_throw(
                        api.get_font_asset_fallbacks,
                        def_font,
                        &mut [],
                        "defaultFont.get_fallbackFontAssetTable",
                    );
                    add_to_font_list(list, cyril_font, "defaultFont.fallbackFontAssetTable");
                }
            }
        }

        if !tmp_text_obj.is_null()
            && !api.get_tmp_text_font.is_null()
            && !api.get_font_asset_fallbacks.is_null()
        {
            let font_asset = invoke_no_throw(
                api.get_tmp_text_font,
                tmp_text_obj,
                &mut [],
                "TMP_Text.get_font",
            );
            if !font_asset.is_null() {
                let key = font_asset as usize;
                let should_patch = PATCHED_FONTS
                    .lock()
                    .map(|mut s| s.insert(key))
                    .unwrap_or(false);
                if should_patch {
                    let list = invoke_no_throw(
                        api.get_font_asset_fallbacks,
                        font_asset,
                        &mut [],
                        "TMP_FontAsset.get_fallbackFontAssetTable",
                    );
                    add_to_font_list(list, cyril_font, "TMP_Text.font.fallbackFontAssetTable");
                }
            }
        }
    }
}

