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
    let method_return = api!("method_get_return_type", unsafe extern "C" fn(*const c_void) -> *const c_void);
    let type_name = api!("type_get_name", unsafe extern "C" fn(*const c_void) -> *mut i8);
    let free = api!("free", unsafe extern "C" fn(*mut c_void));
    let class_count = api!("image_get_class_count", unsafe extern "C" fn(*const c_void) -> usize);
    let class_at = api!("image_get_class", unsafe extern "C" fn(*const c_void, usize) -> *const c_void);
    let class_name = api!("class_get_name", unsafe extern "C" fn(*const c_void) -> *const i8);
    let class_namespace = api!("class_get_namespace", unsafe extern "C" fn(*const c_void) -> *const i8);
    let fields = api!("class_get_fields", unsafe extern "C" fn(*mut c_void, *mut *mut c_void) -> *mut c_void);
    let field_name = api!("field_get_name", unsafe extern "C" fn(*mut c_void) -> *const i8);
    let field_value = api!("field_static_get_value", unsafe extern "C" fn(*mut c_void, *mut c_void));
    let field_flags = api!("field_get_flags", unsafe extern "C" fn(*mut c_void) -> i32);
    let field_type = api!("field_get_type", unsafe extern "C" fn(*mut c_void) -> *const c_void);
    let field_offset = api!("field_get_offset", unsafe extern "C" fn(*mut c_void) -> usize);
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
        if parts[0] == "@literal" {
            // Explicit GameAssembly RVA of an initialized IL2CPP string-literal slot.
            // Do not invoke initialization or any gameplay method to resolve an empty slot.
            match usize::from_str_radix(parts[1].trim_start_matches("0x"), 16) {
                Ok(rva) if rva < 0x20000000 => {
                    let slot = (module.0 as usize).checked_add(rva).ok_or("Invalid slot RVA")?;
                    if let Some(value) = read_string_slot(slot) {
                        writeln!(log, " LITERAL {} RVA={rva:X} {value:?}", parts[2])?;
                    } else {
                        writeln!(log, " LITERAL {} RVA={rva:X} unresolved/unreadable", parts[2])?;
                    }
                }
                _ => writeln!(log, "INVALID LITERAL TARGET {line}")?,
            }
            continue;
        }
        let ns = CString::new(parts[0])?;
        let name = CString::new(parts[1])?;
        if parts[2] == "@classes" {
            for &assembly in std::slice::from_raw_parts(assemblies, count) {
                let image = get_image(assembly);
                for index in 0..class_count(image) {
                    let class = class_at(image, index);
                    if class.is_null() { continue; }
                    let label = CStr::from_ptr(class_name(class)).to_string_lossy();
                    let namespace = CStr::from_ptr(class_namespace(class)).to_string_lossy();
                    if (parts[0] == "*" || namespace.starts_with(parts[0])) && label.contains(parts[1]) {
                        writeln!(log, "CLASS {namespace}.{label} image={}", CStr::from_ptr(image_name(image)).to_string_lossy())?;
                    }
                }
            }
            continue;
        }
        let mut found = false;
        for &assembly in std::slice::from_raw_parts(assemblies, count) {
            let image = get_image(assembly);
            let class = find(image, ns.as_ptr(), name.as_ptr());
            if class.is_null() { continue; }
            found = true;
            writeln!(log, "CLASS {}.{} image={}", parts[0], parts[1], CStr::from_ptr(image_name(image)).to_string_lossy())?;
            if parts[2] == "@fields" {
                let mut it = std::ptr::null_mut();
                loop {
                    let field = fields(class, &mut it);
                    if field.is_null() { break; }
                    let label = type_name(field_type(field));
                    if !label.is_null() {
                        writeln!(log, " FIELD {} offset={:X} type={}", CStr::from_ptr(field_name(field)).to_string_lossy(),
                            field_offset(field), CStr::from_ptr(label).to_string_lossy())?;
                        free(label.cast());
                    }
                }
                continue;
            }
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
                let return_label = type_name(method_return(method));
                if !return_label.is_null() {
                    writeln!(log, " RETURN {}", CStr::from_ptr(return_label).to_string_lossy())?;
                    free(return_label.cast());
                }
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

unsafe fn readable(address: usize, size: usize) -> bool {
    let mut region = MEMORY_BASIC_INFORMATION::default();
    if size == 0 || VirtualQuery(Some(address as *const c_void), &mut region, std::mem::size_of_val(&region)) == 0 ||
        region.State != MEM_COMMIT || region.Protect.0 & (PAGE_GUARD.0 | PAGE_NOACCESS.0) != 0 {
        return false;
    }
    match (address.checked_add(size), (region.BaseAddress as usize).checked_add(region.RegionSize)) {
        (Some(end), Some(region_end)) => end <= region_end,
        _ => false,
    }
}

unsafe fn read_string_slot(slot: usize) -> Option<String> {
    if !readable(slot, std::mem::size_of::<usize>()) { return None; }
    let address = std::ptr::read_unaligned(slot as *const usize);
    if address == 0 || address % 8 != 0 || !readable(address, 20) { return None; }
    let length = std::ptr::read_unaligned((address + 16) as *const i32);
    if !(0..=1024).contains(&length) { return None; }
    if length == 0 { return Some(String::new()); }
    let size = 20 + length as usize * 2;
    if !readable(address, size) { return None; }
    String::from_utf16(std::slice::from_raw_parts((address + 20) as *const u16, length as usize)).ok()
}
