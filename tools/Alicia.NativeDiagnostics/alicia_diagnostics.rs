// Optional, read-only IL2CPP diagnostics for the existing local client loader.
use std::ffi::{c_void, CStr, CString};
use std::io::Write;
use std::time::{Duration, SystemTime, UNIX_EPOCH};
use windows::{core::{s, PCSTR}, Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress}};
use windows::Win32::System::Memory::{VirtualQuery, MEMORY_BASIC_INFORMATION, MEM_COMMIT, PAGE_GUARD, PAGE_NOACCESS};

pub fn start() {
    std::thread::spawn(|| unsafe {
        let Ok(exe) = std::env::current_exe() else { return; };
        let Some(root) = exe.parent() else { return; };
        let targets = root.join("AliciaDiagnostics.targets.tsv");
        let mut previous = String::new();
        loop {
            if let Ok(text) = std::fs::read_to_string(&targets) {
                if !text.trim().is_empty() && text != previous {
                    match capture(&text, root) {
                        Ok(()) => previous = text,
                        Err(error) => {
                            eprintln!("Alicia diagnostics: {error}");
                            previous = text; // Retry only when the request file is edited.
                        }
                    }
                }
            }
            std::thread::sleep(Duration::from_secs(1));
        }
    });
}

unsafe fn capture(text: &str, root: &std::path::Path) -> Result<(), Box<dyn std::error::Error>> {
    let module = GetModuleHandleA(s!("GameAssembly.dll"))?;
    macro_rules! api {
        ($name:literal, $ty:ty) => {{
            let name = concat!("il2cpp_", $name, "\0");
            let proc = GetProcAddress(module, PCSTR(name.as_ptr())).ok_or("Missing IL2CPP export")?;
            std::mem::transmute::<unsafe extern "system" fn() -> isize, $ty>(proc)
        }};
    }
    let domain = api!("domain_get", unsafe extern "C" fn() -> *mut c_void)();
    api!("thread_attach", unsafe extern "C" fn(*mut c_void) -> *mut c_void)(domain);
    let mut count = 0usize;
    let assemblies = api!("domain_get_assemblies", unsafe extern "C" fn(*mut c_void, *mut usize) -> *const *const c_void)(domain, &mut count);
    if assemblies.is_null() { return Err("No IL2CPP assemblies".into()); }
    let get_image = api!("assembly_get_image", unsafe extern "C" fn(*const c_void) -> *const c_void);
    let image_name = api!("image_get_name", unsafe extern "C" fn(*const c_void) -> *const i8);
    let find = api!("class_from_name", unsafe extern "C" fn(*const c_void, *const i8, *const i8) -> *mut c_void);
    let methods = api!("class_get_methods", unsafe extern "C" fn(*mut c_void, *mut *mut c_void) -> *const c_void);
    let method_name = api!("method_get_name", unsafe extern "C" fn(*const c_void) -> *const i8);
    let fields = api!("class_get_fields", unsafe extern "C" fn(*mut c_void, *mut *mut c_void) -> *mut c_void);
    let field_name = api!("field_get_name", unsafe extern "C" fn(*mut c_void) -> *const i8);
    let field_value = api!("field_static_get_value", unsafe extern "C" fn(*mut c_void, *mut c_void));
    let field_flags = api!("field_get_flags", unsafe extern "C" fn(*mut c_void) -> i32);
    let epoch = SystemTime::now().duration_since(UNIX_EPOCH)?.as_millis();
    let output = root.join("AliciaDiagnostics").join(epoch.to_string());
    std::fs::create_dir_all(&output)?;
    let mut log = std::fs::File::create(output.join("symbols.log"))?;
    std::fs::write(output.join("targets.tsv"), text)?;
    writeln!(log, "GameAssembly base {:X}", module.0 as usize)?;
    for line in text.lines().map(str::trim).filter(|s| !s.is_empty() && !s.starts_with('#')) {
        let parts: Vec<_> = line.split('|').map(str::trim).collect();
        if parts.len() != 3 || parts.iter().any(|p| p.is_empty()) {
            writeln!(log, "INVALID TARGET {line}")?;
            continue;
        }
        let ns = CString::new(parts[0])?;
        let name = CString::new(parts[1])?;
        let mut found = false;
        for &assembly in std::slice::from_raw_parts(assemblies, count) {
            let image = get_image(assembly);
            let class = find(image, ns.as_ptr(), name.as_ptr());
            if class.is_null() { continue; }
            found = true;
            writeln!(log, "CLASS {}.{} image={}", parts[0], parts[1], CStr::from_ptr(image_name(image)).to_string_lossy())?;
            if parts[2] == "@enum" {
                // @enum is for 32-bit enums only; do not point it at arbitrary static fields.
                let mut it = std::ptr::null_mut();
                loop {
                    let field = fields(class, &mut it);
                    if field.is_null() { break; }
                    if field_flags(field) & 0x40 == 0 { continue; }
                    let mut value = 0i64; // Reserve space for a wider underlying enum too.
                    field_value(field, (&mut value as *mut i64).cast());
                    writeln!(log, " ENUM {}={}", CStr::from_ptr(field_name(field)).to_string_lossy(), value as i32)?;
                }
                continue;
            }
            let mut it = std::ptr::null_mut();
            let mut matched = false;
            loop {
                let method = methods(class, &mut it);
                if method.is_null() { break; }
                let method_label = CStr::from_ptr(method_name(method)).to_string_lossy();
                if parts[2] != "@methods" && method_label != parts[2] { continue; }
                matched = true;
                let address = *(method as *const usize);
                let Some(rva) = address.checked_sub(module.0 as usize) else { continue; };
                if rva >= 0x20000000 { continue; } // Not a method in this GameAssembly image.
                writeln!(log, " METHOD {method_label} RVA={rva:X}")?;
                if parts[2] != "@methods" {
                    // This is a code window, not a discovered function boundary; it may include neighbours.
                    let mut region = MEMORY_BASIC_INFORMATION::default();
                    if VirtualQuery(Some(address as *const c_void), &mut region, std::mem::size_of_val(&region)) == 0 ||
                        region.State != MEM_COMMIT || region.Protect.0 & (PAGE_GUARD.0 | PAGE_NOACCESS.0) != 0 {
                        writeln!(log, " CODE WINDOW UNREADABLE {rva:X}")?;
                        continue;
                    }
                    let end = (region.BaseAddress as usize).checked_add(region.RegionSize).ok_or("Invalid memory region")?;
                    let size = end.saturating_sub(address).min(8192);
                    if size == 0 { continue; }
                    std::fs::write(output.join(format!("{rva:X}.bin")), std::slice::from_raw_parts(address as *const u8, size))?;
                }
            }
            if !matched { writeln!(log, " METHOD NOT FOUND {}", parts[2])?; }
        }
        if !found { writeln!(log, "CLASS NOT FOUND {}.{}", parts[0], parts[1])?; }
    }
    log.flush()?;
    println!("Alicia native diagnostics saved to {}", output.display());
    Ok(())
}
