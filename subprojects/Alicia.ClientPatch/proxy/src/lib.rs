use core::arch::naked_asm;
use std::ffi::c_void;
#[cfg(feature = "locale-test")]
mod locale_test;

extern "system" {
    fn GetSystemDirectoryW(lpBuffer: *mut u16, uSize: u32) -> u32;
    fn GetModuleFileNameW(hModule: *mut c_void, lpFilename: *mut u16, nSize: u32) -> u32;
    fn LoadLibraryW(lpLibFileName: *const u16) -> *mut c_void;
    fn GetProcAddress(hModule: *mut c_void, lpProcName: *const u8) -> usize;
}

macro_rules! export_forward {
    ($($orig:ident, $func:ident);* $(;)?) => {
        $(
            #[unsafe(no_mangle)]
            pub static mut $orig: usize = 0;

            #[unsafe(no_mangle)]
            #[unsafe(naked)]
            pub unsafe extern "system" fn $func() {
                naked_asm!(concat!("jmp [rip + ", stringify!($orig), "]"));
            }
        )*

        unsafe fn resolve_all(orig_module: *mut c_void) {
            $(
                $orig = GetProcAddress(orig_module, concat!(stringify!($func), "\0").as_ptr());
            )*
        }
    };
}

export_forward! {
    ORIG_GetFileVersionInfoA, GetFileVersionInfoA;
    ORIG_GetFileVersionInfoByHandle, GetFileVersionInfoByHandle;
    ORIG_GetFileVersionInfoExA, GetFileVersionInfoExA;
    ORIG_GetFileVersionInfoExW, GetFileVersionInfoExW;
    ORIG_GetFileVersionInfoSizeA, GetFileVersionInfoSizeA;
    ORIG_GetFileVersionInfoSizeExA, GetFileVersionInfoSizeExA;
    ORIG_GetFileVersionInfoSizeExW, GetFileVersionInfoSizeExW;
    ORIG_GetFileVersionInfoSizeW, GetFileVersionInfoSizeW;
    ORIG_GetFileVersionInfoW, GetFileVersionInfoW;
    ORIG_VerFindFileA, VerFindFileA;
    ORIG_VerFindFileW, VerFindFileW;
    ORIG_VerInstallFileA, VerInstallFileA;
    ORIG_VerInstallFileW, VerInstallFileW;
    ORIG_VerLanguageNameA, VerLanguageNameA;
    ORIG_VerLanguageNameW, VerLanguageNameW;
    ORIG_VerQueryValueA, VerQueryValueA;
    ORIG_VerQueryValueW, VerQueryValueW;
}

unsafe fn init() {
    let mut path = [0u16; 512];
    let len = GetSystemDirectoryW(path.as_mut_ptr(), 512) as usize;
    if len > 0 && len + 13 < 512 {
        let suffix: [u16; 13] = [
            '\\' as u16, 'v' as u16, 'e' as u16, 'r' as u16, 's' as u16, 'i' as u16,
            'o' as u16, 'n' as u16, '.' as u16, 'd' as u16, 'l' as u16, 'l' as u16, 0,
        ];
        path[len..len + 13].copy_from_slice(&suffix);

        let orig = LoadLibraryW(path.as_ptr());
        if !orig.is_null() {
            resolve_all(orig);
        }
    }

    // Only inject ext.dll into the game process, ignore UnityCrashHandler and uninstaller
    let mut exe_buf = [0u16; 512];
    let exe_len = GetModuleFileNameW(std::ptr::null_mut(), exe_buf.as_mut_ptr(), 512) as usize;
    if exe_len > 0 {
        let exe_str = String::from_utf16_lossy(&exe_buf[..exe_len]).to_lowercase();
        if exe_str.contains("crashhandler") || !exe_str.contains("endfield") {
            return;
        }
    }

    // This opt-in experiment must run before Unity caches its startup language.
    #[cfg(feature = "locale-test")]
    locale_test::initialize();

    // Load ext.dll from the current game directory
    let ext_name: [u16; 8] = [
        'e' as u16, 'x' as u16, 't' as u16, '.' as u16, 'd' as u16, 'l' as u16, 'l' as u16, 0,
    ];
    LoadLibraryW(ext_name.as_ptr());
}

#[unsafe(no_mangle)]
#[allow(non_snake_case)]
pub unsafe extern "system" fn DllMain(
    _hinst: *mut c_void,
    reason: u32,
    _reserved: *mut c_void,
) -> i32 {
    if reason == 1 {
        // DLL_PROCESS_ATTACH
        init();
    }
    1
}
