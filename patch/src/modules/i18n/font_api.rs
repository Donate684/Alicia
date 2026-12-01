use std::ffi::c_void;
use crate::il2cpp::{self, Il2CppClass, Il2CppDomain, MethodInfo};
use std::path::PathBuf;
use std::collections::HashSet;
use std::sync::{LazyLock, Mutex};
use std::sync::atomic::{AtomicBool, AtomicUsize, Ordering};
use ilhook::x64::Registers;
use super::{HgContext, I18n};
use super::helpers::*;
use super::font::unbox_i32;
pub(super) static SELECTED_FONT_PATH: LazyLock<String> = LazyLock::new(resolve_font_path);

fn resolve_font_path() -> String {
    let mut candidates: Vec<PathBuf> = Vec::new();
    if let Ok(exe) = std::env::current_exe() {
        if let Some(dir) = exe.parent() {
            candidates.push(dir.join("ru_font.ttf"));
            candidates.push(dir.join("NotoSans-Medium.ttf"));
        }
    }
    candidates.push(PathBuf::from("C:\\Windows\\Fonts\\segoeui.ttf"));
    candidates.push(PathBuf::from("C:\\Windows\\Fonts\\arial.ttf"));

    for path in candidates {
        if path.exists() {
            let s = path.to_string_lossy().into_owned();
            println!("[Font] Selected fallback font: {s}");
            return s;
        }
    }
    "C:\\Windows\\Fonts\\arial.ttf".to_string()
}

pub(super) struct FontApi {
    pub(super) font_cls: *mut Il2CppClass,
    pub(super) internal_create_font: *const MethodInfo,
    pub(super) load_font_face_path: *const MethodInfo,
    pub(super) create_tmp_font_asset: *const MethodInfo,
    pub(super) get_tmp_settings_fallbacks: *const MethodInfo,
    pub(super) get_tmp_settings_default_font: *const MethodInfo,
    pub(super) get_tmp_text_font: *const MethodInfo,
    pub(super) get_font_asset_fallbacks: *const MethodInfo,
}

unsafe impl Sync for FontApi {}
unsafe impl Send for FontApi {}

pub(super) static FONT_API: LazyLock<Mutex<Option<FontApi>>> = LazyLock::new(|| Mutex::new(None));
pub(super) static DUMMY_FONT_PTR: AtomicUsize = AtomicUsize::new(0);
pub(super) static CYRILLIC_FONT_ASSET: AtomicUsize = AtomicUsize::new(0);
pub(super) static GLOBAL_FALLBACK_ADDED: AtomicBool = AtomicBool::new(false);
pub(super) static PATCHED_FONTS: LazyLock<Mutex<HashSet<usize>>> = LazyLock::new(|| Mutex::new(HashSet::new()));
pub(super) unsafe fn init_font_api(domain: *mut Il2CppDomain, ctx: &mut HgContext<I18n>) {
    unsafe {
        let font_cls = find_class(domain, "UnityEngine.TextRenderingModule.dll", "UnityEngine", "Font");
        let tmp_font_cls = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TMP_FontAsset");
        let tmp_settings_cls = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TMP_Settings");
        let tmp_text_cls = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TMP_Text");
        let font_engine_cls = find_class(
            domain,
            "UnityEngine.TextCoreFontEngineModule.dll",
            "UnityEngine.TextCore.LowLevel",
            "FontEngine",
        );

        let internal_create_font = find_method_exact(
            font_cls,
            "Internal_CreateFont",
            &["UnityEngine.Font", "System.String"],
        );
        let load_font_face_path = find_method_exact(
            font_engine_cls,
            "LoadFontFace",
            &["System.String", "System.Int32", "System.Int32"],
        );
        let create_tmp_font_asset =
            find_method_exact(tmp_font_cls, "CreateFontAsset", &["UnityEngine.Font"]);
        let get_tmp_settings_fallbacks =
            find_method_exact(tmp_settings_cls, "get_fallbackFontAssets", &[]);
        let get_tmp_settings_default_font =
            find_method_exact(tmp_settings_cls, "get_defaultFontAsset", &[]);
        let get_tmp_text_font = find_method_exact(tmp_text_cls, "get_font", &[]);
        let get_font_asset_fallbacks =
            find_method_exact(tmp_font_cls, "get_fallbackFontAssetTable", &[]);

        // Hook FontEngine.LoadFontFace(Font, ...) so our dummy Font resolves to arial.ttf
        let mut hooked = HashSet::new();
        for name in [
            "LoadFontFace",
            "LoadFontFace_With_Size_FromFont_Internal",
        ] {
            let m = find_method_exact(font_engine_cls, name, &["UnityEngine.Font", "System.Int32"]);
            if !m.is_null() && (*m).address != 0 && hooked.insert((*m).address) {
                let _ = ctx.interceptor.replace((*m).address, on_load_font_face_2);
                println!("[Font] Hooked FontEngine::{name}(Font, int) @ {:#x}", (*m).address);
            }
        }
        for name in [
            "LoadFontFace",
            "LoadFontFace_With_Size_and_FaceIndex_FromFont_Internal",
        ] {
            let m = find_method_exact(
                font_engine_cls,
                name,
                &["UnityEngine.Font", "System.Int32", "System.Int32"],
            );
            if !m.is_null() && (*m).address != 0 && hooked.insert((*m).address) {
                let _ = ctx.interceptor.replace((*m).address, on_load_font_face_3);
                println!("[Font] Hooked FontEngine::{name}(Font, int, int) @ {:#x}", (*m).address);
            }
        }

        if let Ok(mut guard) = FONT_API.lock() {
            *guard = Some(FontApi {
                font_cls,
                internal_create_font,
                load_font_face_path,
                create_tmp_font_asset,
                get_tmp_settings_fallbacks,
                get_tmp_settings_default_font,
                get_tmp_text_font,
                get_font_asset_fallbacks,
            });
        }
    }
}

unsafe fn invoke_load_ttf_path(point_size: i32) -> i32 {
    unsafe {
        let method = FONT_API
            .lock()
            .ok()
            .and_then(|g| g.as_ref().map(|a| a.load_font_face_path))
            .unwrap_or(std::ptr::null());
        if method.is_null() {
            return -1;
        }
        let path_s = il2cpp::string_from_str(SELECTED_FONT_PATH.as_str());
        let mut sz = if point_size > 0 { point_size } else { 36 };
        let mut idx: i32 = 0;
        let mut args = [
            path_s.cast::<c_void>(),
            (&mut sz as *mut i32).cast::<c_void>(),
            (&mut idx as *mut i32).cast::<c_void>(),
        ];
        let ret = invoke_no_throw(method, std::ptr::null_mut(), &mut args, "LoadFontFace(path)");
        unbox_i32(ret).unwrap_or(-1)
    }
}

unsafe extern "win64" fn on_load_font_face_2(
    regs: *mut Registers,
    ori_func_ptr: usize,
    _: usize,
) -> usize {
    unsafe {
        let font = (*regs).rcx as usize;
        let dummy = DUMMY_FONT_PTR.load(Ordering::Acquire);
        if dummy != 0 && font == dummy {
            let size = (*regs).rdx as i32;
            let err = invoke_load_ttf_path(size);
            return err as usize;
        }
        let orig: unsafe extern "win64" fn(u64, u64, u64) -> usize =
            std::mem::transmute(ori_func_ptr);
        orig((*regs).rcx, (*regs).rdx, (*regs).r8)
    }
}

unsafe extern "win64" fn on_load_font_face_3(
    regs: *mut Registers,
    ori_func_ptr: usize,
    _: usize,
) -> usize {
    unsafe {
        let font = (*regs).rcx as usize;
        let dummy = DUMMY_FONT_PTR.load(Ordering::Acquire);
        if dummy != 0 && font == dummy {
            let size = (*regs).rdx as i32;
            let err = invoke_load_ttf_path(size);
            return err as usize;
        }
        let orig: unsafe extern "win64" fn(u64, u64, u64, u64) -> usize =
            std::mem::transmute(ori_func_ptr);
        orig((*regs).rcx, (*regs).rdx, (*regs).r8, (*regs).r9)
    }
}

