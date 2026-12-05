//! Opt-in, process-only Windows locale experiment. No registry writes or text replacement.
use ilhook::x64::{CallbackOption, HookFlags, HookType, Hooker, Registers};
use std::sync::atomic::{AtomicU64, Ordering};
use std::time::Duration;
use std::ffi::c_void;
use super::GetProcAddress;

const CHINESE: usize = 0x0804;
const NAME: [u16; 6] = [122, 104, 45, 67, 78, 0]; // zh-CN
const APIS: [&str; 10] = [
    "GetUserDefaultUILanguage", "GetSystemDefaultUILanguage", "GetThreadUILanguage",
    "GetUserDefaultLangID", "GetSystemDefaultLangID", "GetUserDefaultLCID",
    "GetSystemDefaultLCID", "GetThreadLocale", "GetUserDefaultLocaleName",
    "GetSystemDefaultLocaleName",
];
static CALLS: [AtomicU64; 10] = [const { AtomicU64::new(0) }; 10];

#[link(name = "kernel32")]
extern "system" {
    fn GetModuleHandleW(name: *const u16) -> *mut c_void;
    fn SetLastError(error: u32);
}

unsafe extern "win64" fn locale_id(_: *mut Registers, _: usize, index: usize) -> usize {
    CALLS[index].fetch_add(1, Ordering::Relaxed);
    CHINESE
}

unsafe fn write_name(buffer: *mut u16, capacity: i32) -> usize {
    if buffer.is_null() || capacity < NAME.len() as i32 {
        SetLastError(if buffer.is_null() { 87 } else { 122 });
        return 0;
    }
    std::ptr::copy_nonoverlapping(NAME.as_ptr(), buffer, NAME.len());
    NAME.len()
}

unsafe extern "win64" fn locale_name(reg: *mut Registers, _: usize, index: usize) -> usize {
    CALLS[index].fetch_add(1, Ordering::Relaxed);
    write_name((*reg).rcx as *mut u16, (*reg).rdx as i32)
}

fn enabled() -> bool {
    std::env::var("ALICIA_LOCALE_TEST").as_deref() == Ok("zh-CN")
}

/// Called only for the game executable from the proxy's existing startup path.
pub unsafe fn initialize() {
    if !enabled() { return; }
    let report = install();
    let Some(directory) = std::env::current_exe().ok().and_then(|path| path.parent().map(|p| p.to_path_buf())) else { return; };
    let path = directory.join("alicia_locale_test.log");
    let header = format!("PID={}\nLocale=zh-CN (0x0804)\nOnly this process; Windows settings unchanged.\n{}\n",
        std::process::id(), report);
    let _ = std::fs::write(&path, &header);
    // Never do file I/O or allocation from inside an intercepted locale function.
    std::thread::spawn(move || loop {
        std::thread::sleep(Duration::from_secs(2));
        let counts = APIS.iter().enumerate().map(|(i, name)|
            format!("{name}: {}", CALLS[i].load(Ordering::Relaxed))).collect::<Vec<_>>().join("\n");
        let _ = std::fs::write(&path, format!("{header}Calls since hook installation:\n{counts}\n"));
    });
}

unsafe fn install() -> String {
    let kernel: Vec<u16> = "kernel32.dll\0".encode_utf16().collect();
    let module = GetModuleHandleW(kernel.as_ptr());
    if module.is_null() { return "ERROR: kernel32 not loaded".to_owned(); }
    let mut addresses = std::collections::HashSet::new();
    let mut report = Vec::new();
    for (index, name) in APIS.iter().enumerate() {
        let symbol = format!("{name}\0");
        let address = GetProcAddress(module, symbol.as_ptr());
        if address == 0 { report.push(format!("{name}: unavailable")); continue; }
        // Some Windows exports can resolve to the same implementation.
        if !addresses.insert(address) { report.push(format!("{name}: alias of hooked address")); continue; }
        let callback = if index < 8 { locale_id } else { locale_name };
        let hooker = Hooker::new(address, HookType::Retn(callback), CallbackOption::None, index, HookFlags::empty());
        match hooker.hook() {
            Ok(hook) => {
                // Hooks intentionally live until process exit, like the proxy itself.
                Box::leak(Box::new(hook));
                report.push(format!("{name}: hooked"));
            }
            Err(error) => report.push(format!("{name}: ERROR {error:?}")),
        }
    }
    report.join("\n")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn name_buffer_contract_preserves_bounds_and_terminator() {
        unsafe {
            let mut buffer = [99u16; 8];
            assert_eq!(write_name(buffer.as_mut_ptr(), 5), 0);
            assert_eq!(buffer, [99; 8]);
            assert_eq!(write_name(buffer.as_mut_ptr(), 6), 6);
            assert_eq!(&buffer[..6], &NAME);
            assert_eq!(buffer[6], 99);
            assert_eq!(write_name(std::ptr::null_mut(), 6), 0);
        }
    }

    #[test]
    fn win32_queries_return_chinese_in_this_test_process() {
        unsafe {
            let report = install();
            assert!(!report.contains("ERROR"), "{report}");
            let kernel: Vec<u16> = "kernel32.dll\0".encode_utf16().collect();
            let module = GetModuleHandleW(kernel.as_ptr());
            for name in &APIS[..8] {
                let symbol = format!("{name}\0");
                let query: unsafe extern "system" fn() -> u32 =
                    std::mem::transmute(GetProcAddress(module, symbol.as_ptr()));
                assert_eq!(query(), CHINESE as u32, "{name}");
            }
            for name in &APIS[8..] {
                let symbol = format!("{name}\0");
                let query: unsafe extern "system" fn(*mut u16, i32) -> i32 =
                    std::mem::transmute(GetProcAddress(module, symbol.as_ptr()));
                let mut buffer = [0u16; 85];
                assert_eq!(query(buffer.as_mut_ptr(), 85), 6);
                assert_eq!(&buffer[..6], &NAME);
            }
        }
    }
}
