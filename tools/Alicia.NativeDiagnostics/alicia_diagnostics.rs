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
        if parts[0] == "@enemy-state" {
            if parts[1] == "TAlpha" && parts[2] == "summary" {
                if let Err(error) = world_entity_state(module.0 as usize, &mut log, false, &[], false) {
                    writeln!(log, " ENEMY STATE UNAVAILABLE: {error}")?;
                }
            } else { writeln!(log, "INVALID ENEMY STATE TARGET {line}")?; }
            continue;
        }
        if parts[0] == "@power-links" {
            if parts[1] == "TAlpha" && parts[2] == "summary" {
                if let Err(error) = world_entity_state(module.0 as usize, &mut log, true, &[], false) {
                    writeln!(log, " POWER LINK STATE UNAVAILABLE: {error}")?;
                }
            } else { writeln!(log, "INVALID POWER LINK TARGET {line}")?; }
            continue;
        }
        if parts[0] == "@warehouse-state" {
            if parts[1] == "TAlpha" && parts[2] == "summary" {
                if let Err(error) = world_entity_state(module.0 as usize, &mut log, false, &[70692, 70693, 70737, 950002], true) {
                    writeln!(log, " WAREHOUSE STATE UNAVAILABLE: {error}")?;
                }
            } else { writeln!(log, "INVALID WAREHOUSE STATE TARGET {line}")?; }
            continue;
        }
        if parts[0] == "@camp-gate-state" {
            if parts[1] == "TAlpha" && parts[2] == "summary" {
                if let Err(error) = world_entity_state(module.0 as usize, &mut log, false,
                    &[72, 81, 359, 369, 1025, 1058, 1061, 1086, 1098], true) {
                    writeln!(log, " CAMP GATE STATE UNAVAILABLE: {error}")?;
                }
            } else { writeln!(log, "INVALID CAMP GATE STATE TARGET {line}")?; }
            continue;
        }
        if parts[0] == "@gate-state" {
            let targets = parts[2].split(',').take(13)
                .map(|id| id.trim().parse::<u64>())
                .collect::<Result<Vec<_>, _>>();
            if let Ok(ids) = targets {
                if parts[1] == "TAlpha" && (1..=12).contains(&ids.len()) && ids.iter().all(|&id| id > 0) {
                    if let Err(error) = world_entity_state(module.0 as usize, &mut log, false, &ids, true) {
                        writeln!(log, " GATE STATE UNAVAILABLE: {error}")?;
                    }
                    continue;
                }
            }
            writeln!(log, "INVALID GATE STATE TARGET {line}")?;
            continue;
        }
        if parts[0] == "@factory-state" {
            if parts[1] == "TAlpha" && parts[2] == "summary" {
                if let Err(error) = factory_state(module.0 as usize, &mut log) {
                    writeln!(log, " FACTORY STATE UNAVAILABLE: {error}")?;
                }
            } else { writeln!(log, "INVALID FACTORY STATE TARGET {line}")?; }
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
    read_string_slot_bounded(slot, 1024)
}

unsafe fn read_string_slot_bounded(slot: usize, max_chars: i32) -> Option<String> {
    if !readable(slot, std::mem::size_of::<usize>()) { return None; }
    let address = std::ptr::read_unaligned(slot as *const usize);
    if address == 0 || address % 8 != 0 || !readable(address, 20) { return None; }
    let length = std::ptr::read_unaligned((address + 16) as *const i32);
    if !(0..=max_chars).contains(&length) { return None; }
    if length == 0 { return Some(String::new()); }
    let size = 20 + length as usize * 2;
    if !readable(address, size) { return None; }
    String::from_utf16(std::slice::from_raw_parts((address + 20) as *const u16, length as usize)).ok()
}

// TAlpha entity snapshot: fixed GameInstance chain, bounded ObjectContainer
// dictionaries and component lists. Reads only; no managed/gameplay invocation.
unsafe fn world_entity_state(base: usize, log: &mut std::fs::File, power_links: bool, targets: &[u64], dump_graphs: bool) -> Result<(), Box<dyn std::error::Error>> {
    let module = GetModuleHandleA(s!("GameAssembly.dll"))?;
    macro_rules! api {
        ($name:literal, $ty:ty) => {{
            std::mem::transmute::<unsafe extern "system" fn() -> isize, $ty>(
                GetProcAddress(module, PCSTR(concat!("il2cpp_", $name, "\0").as_ptr())).ok_or("Missing metadata export")?)
        }};
    }
    let get_name = api!("class_get_name", unsafe extern "C" fn(*const c_void) -> *const i8);
    let fields = api!("class_get_fields", unsafe extern "C" fn(*const c_void, *mut *mut c_void) -> *const c_void);
    let field_name = api!("field_get_name", unsafe extern "C" fn(*const c_void) -> *const i8);
    let field_offset = api!("field_get_offset", unsafe extern "C" fn(*const c_void) -> usize);
    let field_type = api!("field_get_type", unsafe extern "C" fn(*const c_void) -> *const c_void);
    let from_type = api!("class_from_type", unsafe extern "C" fn(*const c_void) -> *const c_void);
    let element = api!("class_get_element_class", unsafe extern "C" fn(*const c_void) -> *const c_void);
    let value_size = api!("class_value_size", unsafe extern "C" fn(*const c_void, *mut u32) -> i32);
    let get_field = api!("class_get_field_from_name", unsafe extern "C" fn(*const c_void, *const i8) -> *const c_void);
    unsafe fn ptr(address: usize) -> Option<usize> {
        if !readable(address, 8) { return None; }
        let p = std::ptr::read_unaligned(address as *const usize);
        (p != 0 && p % 8 == 0 && readable(p, 16)).then_some(p)
    }
    unsafe fn integer(address: usize, bytes: usize) -> Option<u64> {
        if !readable(address, bytes) { return None; }
        match bytes { 1 => Some(*(address as *const u8) as u64),
            4 => Some(std::ptr::read_unaligned(address as *const u32) as u64),
            8 => Some(std::ptr::read_unaligned(address as *const u64)), _ => None }
    }
    unsafe fn float(address: usize) -> Option<f32> {
        if !readable(address, 4) { return None; }
        let n = std::ptr::read_unaligned(address as *const f32); n.is_finite().then_some(n)
    }
    let label = |object: usize| -> Option<String> {
        let k = ptr(object)?; let p = get_name(k as *const c_void) as usize;
        let mut b = Vec::new();
        for i in 0..128 { if !readable(p + i, 1) { return None; }
            let v = *((p + i) as *const u8); if v == 0 { return String::from_utf8(b).ok(); } b.push(v); }
        None
    };
    let offset = |klass: usize, name: &str| -> Option<usize> {
        let name = CString::new(name).ok()?;
        let f = get_field(klass as *const c_void, name.as_ptr());
        (!f.is_null()).then(|| field_offset(f))
    };
    let vector = |address: usize| -> Option<[f32; 3]> { Some([float(address)?, float(address + 4)?, float(address + 8)?]) };
    let getter = base + 0x284CDCD;
    if !readable(getter, 7) || std::slice::from_raw_parts(getter as *const u8, 3) != [0x48, 0x8d, 0x0d] {
        return Err("Unsupported GameInstance getter".into());
    }
    let displacement = std::ptr::read_unaligned((getter + 3) as *const i32) as i64;
    let slot = (getter as i64 + 7 + displacement) as usize;
    if slot != base + 0x6EA33A8 { return Err("Unsupported GameInstance slot".into()); }
    let instance = ptr(slot).and_then(|p| ptr(p + 0x20)).and_then(|p| ptr(p + 0xc0))
        .and_then(|p|ptr(p)).and_then(|p| ptr(p + 0xb8)).and_then(|p|ptr(p)).ok_or("GameInstance unavailable")?;
    if label(instance).as_deref() != Some("GameInstance") { return Err("Unexpected instance type".into()); }
    let world = ptr(instance + 0x10).ok_or("World unavailable")?;
    if label(world).as_deref() != Some("GameWorld") { return Err("Unexpected world type".into()); }
    let container = ptr(world + 0x180).ok_or("ObjectContainer unavailable")?;
    if label(container).as_deref() != Some("ObjectContainer") { return Err("Unexpected container type".into()); }
    let targeted = !targets.is_empty();
    if power_links {
        writeln!(log, " POWER LINK SNAPSHOT non-atomic/read-only")?;
        if let Some(manager) = ptr(instance + 0x60).filter(|p| label(*p).as_deref() == Some("RemoteFactoryManager")) {
            if let Some(controller) = ptr(manager + 0x38).filter(|p| label(*p).as_deref() == Some("RemoteFactoryGameWorldController")) {
                if let Some(list) = ptr(controller + 0x80) {
                    if let Some(roots) = ptr(list + 0x10) {
                        let n = integer(list + 0x18, 4).unwrap_or(0).min(integer(roots + 0x18, 8).unwrap_or(0)).min(512);
                        for i in 0..n as usize {
                            let Some(root) = ptr(roots + 0x20 + i * 8)
                                .filter(|p| label(*p).as_deref() == Some("RemoteFactoryRootComponent")) else { continue; };
                            writeln!(log, " factory root node={:?} position={:?} born={:?}",
                                integer(root + 0x120, 4), vector(root + 0x60), vector(root + 0xd0))?;
                        }
                    }
                }
            }
        }
    } else if targeted {
        writeln!(log, " INTERACTIVE SNAPSHOT non-atomic/read-only; target logic IDs {targets:?}")?;
    } else {
        writeln!(log, " ENEMY SNAPSHOT non-atomic/read-only; max4096 entries/dictionary,64 enemies,128 components/entity")?;
    }
    if let Some(level) = ptr(world + 0x28) {
        writeln!(log, " scene={:?} started={:?} ready={:?}", read_string_slot(level + 0x20), integer(level + 0x58,1), integer(level + 0x59,1))?;
    }
    if let Some(battle) = ptr(world + 0x40).filter(|_| !power_links) {
        writeln!(log, " squadInFight={:?} fightBosses={:?}", integer(battle + 0x28,1), integer(battle + 0x54,4))?;
    }
    let mut seen = std::collections::HashSet::new(); let mut it = std::ptr::null_mut();
    let mut found_targets = std::collections::BTreeSet::new();
    let klass = ptr(container).ok_or("Container class unavailable")?;
    for _ in 0..64 {
        let f = fields(klass as *const c_void, &mut it); if f.is_null() { break; }
        let name = CStr::from_ptr(field_name(f)).to_string_lossy();
        let off = field_offset(f); if !(0x10..=0x400).contains(&off) { continue; }
        let Some(dict) = ptr(container + off) else { continue; };
        let Some(dk) = ptr(dict) else { continue; };
        let (Some(eo), Some(co)) = (offset(dk,"_entries"), offset(dk,"_count")) else { continue; };
        let Some(entries) = ptr(dict + eo) else { continue; };
        let Some(ak) = ptr(entries) else { continue; };
        let ek = element(ak as *const c_void); if ek.is_null() { continue; }
        let mut alignment = 0; let stride = value_size(ek, &mut alignment);
        if !(24..=128).contains(&stride) { continue; }
        let (Some(ho),Some(vo)) = (offset(ek as usize,"hashCode"),offset(ek as usize,"value")) else { continue; };
        // IL2CPP reports value-type fields including the virtual16-byte header.
        if ho < 16 || vo < 16 { continue; }
        let Some(capacity) = integer(entries + 0x18,8) else { continue; };
        let n = integer(dict + co,4).unwrap_or(0).min(capacity).min(4096) as usize;
        let vf = get_field(ek, s!("value").as_ptr().cast()); if vf.is_null() { continue; }
        let vk = from_type(field_type(vf)); if vk.is_null() { continue; }
        let object_offset = offset(vk as usize,"obj");
        if !power_links && !targeted {
            writeln!(log, " containerField={name} dictType={:?} usedBound={n} stride={stride} valueOffset={vo} objectPtrOffset={object_offset:?}", label(dict))?;
        }
        for index in 0..n {
            if seen.len() >= if power_links || targeted { 4096 } else { 64 } { break; }
            let entry = entries + 0x20 + index * stride as usize;
            if !readable(entry,stride as usize) || integer(entry + ho - 16,4).unwrap_or(u32::MAX as u64) == u32::MAX as u64 { continue; }
            let value = entry + vo - 16;
            let object_slot = match object_offset { Some(o) if o >= 16 && o < 128 => value + o - 16, Some(_) => continue, None => value };
            let Some(entity) = ptr(object_slot) else { continue; };
            if label(entity).as_deref() != Some("Entity") { continue; }
            let id = integer(entity + 0x30, 8);
            let logic_id = integer(entity + 0x88, 4);
            if targeted {
                let Some(target) = [logic_id, id].into_iter().flatten().find(|id| targets.contains(id)) else { continue; };
                if !seen.insert(entity) { continue; }
                found_targets.insert(target);
                let root = ptr(entity + 0x78);
                let level_data = ptr(entity + 0x68);
                writeln!(log, " actor target={target} serverId={id:?} logicId={logic_id:?} type={:?} entity={entity:X} levelData={:?} root={:?} position={:?} finished={:?}",
                    integer(entity + 0x3c, 4), level_data.and_then(&label), root.and_then(&label),
                    root.and_then(|p| vector(p + 0x60)), integer(entity + 0x48, 1))?;
                let Some(list) = ptr(entity + 0x58).and_then(|p| ptr(p + 0x20)) else { continue; };
                let Some(array) = ptr(list + 0x10) else { continue; };
                let count = integer(list + 0x18, 4).unwrap_or(0).min(integer(array + 0x18, 8).unwrap_or(0)).min(128);
                for i in 0..count as usize {
                    let Some(component) = ptr(array + 0x20 + i * 8) else { continue; };
                    let kind = label(component).unwrap_or_default();
                    writeln!(log, "  component={kind} state={:?} enabled={:?}", integer(component + 0x18, 4), integer(component + 0x50, 1))?;
                    if kind == "InteractiveRootComponent" {
                        writeln!(log, "   template={:?} config={:?}", ptr(component + 0x120).and_then(&label),
                            ptr(component + 0x128).and_then(&label))?;
                        if dump_graphs {
                            if let Some(config) = ptr(component + 0x128)
                                .filter(|address| label(*address).as_deref() == Some("InteractiveConfig")) {
                                if let Some(action_map) = read_string_slot_bounded(config + 0x30, 65_536) {
                                    writeln!(log, "   actionMapJson={action_map}")?;
                                }
                            }
                            if let Some(template) = ptr(component + 0x120)
                                .filter(|address| label(*address).as_deref() == Some("InteractiveTemplateData")) {
                                if let Some(template_config) = read_string_slot_bounded(template + 0x60, 65_536) {
                                    writeln!(log, "   templateConfigJson={template_config}")?;
                                }
                            }
                        }
                    }
                    if kind == "ElectricNodeComponent" {
                        let component_class = ptr(component).ok_or("Electric node class unavailable")?;
                        let field = |name| offset(component_class, name).filter(|off| (0x10..0x400).contains(off));
                        let channel = field("m_powerNetChannel").and_then(|off| integer(component + off, 4));
                        let phase = field("m_powerSignalPhase").and_then(|off| integer(component + off, 4));
                        let dirty = field("m_isDirty").and_then(|off| integer(component + off, 1));
                        let mut linked = Vec::new();
                        if let Some(list) = field("m_connectedNodeList").and_then(|off| ptr(component + off)) {
                            if let Some(items) = ptr(list + 0x10) {
                                let count = integer(list + 0x18, 4).unwrap_or(0)
                                    .min(integer(items + 0x18, 8).unwrap_or(0)).min(32);
                                for index in 0..count as usize {
                                    if let Some(node) = ptr(items + 0x20 + index * 8) {
                                        linked.push(format!("{node:X}"));
                                    }
                                }
                            }
                        }
                        let read = |name, size| field(name).and_then(|off| integer(component + off, size));
                        let online = read("<isOnline>k__BackingField", 1);
                        let generated = read("<powerGenerated>k__BackingField", 4);
                        let net = read("<netPower>k__BackingField", 4);
                        let total = read("<totalPower>k__BackingField", 4);
                        writeln!(log, "   node={component:X} channel={channel:?} phase={phase:?} dirty={dirty:?} online={online:?} generated={generated:?} net={net:?} total={total:?} connected={linked:?}")?;
                    }
                    if kind.contains("Model") {
                        let Some(ck) = ptr(component) else { continue; };
                        for key in ["m_modelPath", "_modelPath", "m_model", "_model", "m_gameObject",
                            "m_modelObject", "m_loadRequest", "m_asyncHandle"] {
                            if let Some(off) = offset(ck, key).filter(|off| (16..1024).contains(off)) {
                                let field = component + off;
                                writeln!(log, "   field={key} ref={:?} path={:?}", ptr(field).and_then(&label),
                                    if key.ends_with("Path") { read_string_slot(field) } else { None })?;
                            }
                        }
                    }
                }
                continue;
            }
            if (!power_links && integer(entity + 0x3c, 4) != Some(16)) || !seen.insert(entity) { continue; }
            if power_links {
                let root = ptr(entity + 0x78);
                let position = root.and_then(|p| vector(p + 0x60));
                if let Some(root) = root.filter(|p| label(*p).as_deref() == Some("RemoteFactoryRootComponent")) {
                    writeln!(log, " building node={:?} position={position:?}", integer(root + 0x120, 4))?;
                }
                let Some(components) = ptr(entity + 0x58).and_then(|p| ptr(p + 0x20)) else { continue; };
                let Some(items) = ptr(components + 0x10) else { continue; };
                let n = integer(components + 0x18, 4).unwrap_or(0).min(integer(items + 0x18, 8).unwrap_or(0)).min(128);
                let mut node = None;
                let mut links = None;
                for c in 0..n as usize {
                    let Some(component) = ptr(items + 0x20 + c * 8) else { continue; };
                    match label(component).as_deref() {
                        Some("FactoryBuildingWrapperComponent") => node = integer(component + 0x70, 4),
                        Some("LinkEffectModelComponent") => links = Some(component),
                        _ => {}
                    }
                }
                let Some(links) = links else { continue; };
                let id = integer(entity + 0x30, 8);
                writeln!(log, " wrapper node={node:?} serverId={id:?} entityPosition={position:?}")?;
                let Some(model) = ptr(links + 0x78).filter(|p| label(*p).as_deref() == Some("LinkEffectModelMono")) else { continue; };
                let Some(list) = ptr(model + 0x20) else { continue; };
                let Some(lines) = ptr(list + 0x10) else { continue; };
                let n = integer(list + 0x18, 4).unwrap_or(0).min(integer(lines + 0x18, 8).unwrap_or(0)).min(32);
                for line in 0..n as usize {
                    let Some(line) = ptr(lines + 0x20 + line * 8) else { continue; };
                    let kind = label(line);
                    if !matches!(kind.as_deref(), Some("StraightLineMono" | "PowerPoleLineMono" | "PowerPoleOutLineMono")) { continue; }
                    writeln!(log, "  wire {kind:?} targetLogicId={:?} source={:?} target={:?}",
                        integer(line + 0x20, 8), vector(line + 0x38), vector(line + 0x44))?;
                }
                continue;
            }
            writeln!(log, " enemy object={entity:X} uid={:?} id={:?} logicId={:?} dead={:?} finished={:?} cinematic={:?}",
                integer(entity+0x20,4),integer(entity+0x30,8),integer(entity+0x88,4),integer(entity+0x49,1),integer(entity+0x48,1),integer(entity+0x98,1))?;
            if let Some(root) = ptr(entity+0x78) { writeln!(log,"  rootType={:?} position={:?} born={:?}",label(root),vector(root+0x60),vector(root+0xd0))?; }
            if let Some(data) = ptr(entity+0x68) { writeln!(log,"  levelDataType={:?} level={:?} group={:?} overrideAI={:?}",label(data),integer(data+0x64,4),integer(data+0x78,4),read_string_slot(data+0x68))?; }
            let Some(components) = ptr(entity+0x58).and_then(|p|ptr(p+0x20)) else { continue; };
            let Some(array) = ptr(components+0x10) else { continue; };
            let length = integer(components+0x18,4).unwrap_or(0).min(integer(array+0x18,8).unwrap_or(0)).min(128) as usize;
            for c in 0..length {
                let Some(component) = ptr(array+0x20+c*8) else { continue; };
                let kind = label(component).unwrap_or_default();
                if kind == "AbilitySystem" {
                    let hp = integer(component+0x78,8).map(f64::from_bits).filter(|v|v.is_finite());
                    writeln!(log,"  ability hp={hp:?} state={:?} enabled={:?}",integer(component+0x18,4),integer(component+0x50,1))?;
                } else if kind == "EnemyController" {
                    writeln!(log,"  controller state={:?} enabled={:?} inFight={:?} hatred={:?} aiType={:?}",integer(component+0x18,4),integer(component+0x50,1),integer(component+0xdc,1),float(component+0xe0),ptr(component+0xa8).and_then(&label))?;
                } else if kind.contains("Movement") || kind == "EnemyAIComponent" {
                    writeln!(log,"  component={kind} state={:?} enabled={:?}",integer(component+0x18,4),integer(component+0x50,1))?;
                }
            }
        }
    }
    if targeted {
        writeln!(log, " interactiveIds={found_targets:?} (bounded/non-atomic)")?;
    } else if !power_links {
        writeln!(log," enemyCount={} (bounded/non-atomic; zero is not proof that no enemies exist)",seen.len())?;
    }
    Ok(())
}

// Fixed TAlpha read-only snapshot. No managed methods, setters, hooks or writes.
// Pointer chain is derived from GameInstance.get_remoteFactoryManager RVA284CDC0;
// validate its code and resulting runtime type before reading the known fields.
unsafe fn factory_state(base: usize, log: &mut std::fs::File) -> Result<(), Box<dyn std::error::Error>> {
    unsafe fn ptr(address: usize) -> Result<usize, Box<dyn std::error::Error>> {
        if !readable(address, 8) { return Err("Unreadable pointer".into()); }
        let value = std::ptr::read_unaligned(address as *const usize);
        if value == 0 || value % 8 != 0 || !readable(value, 16) { return Err("Null/unreadable object".into()); }
        Ok(value)
    }
    unsafe fn number(address: usize, size: usize) -> Option<i64> {
        if !readable(address, size) { return None; }
        Some(match size {
            1 => std::ptr::read_unaligned(address as *const u8) as i64,
            4 => std::ptr::read_unaligned(address as *const i32) as i64,
            8 => std::ptr::read_unaligned(address as *const i64),
            _ => return None,
        })
    }
    let module = GetModuleHandleA(s!("GameAssembly.dll"))?;
    let get_name: unsafe extern "C" fn(*const c_void) -> *const i8 = std::mem::transmute(
        GetProcAddress(module, s!("il2cpp_class_get_name")).ok_or("No class-name export")?);
    let get_field: unsafe extern "C" fn(*const c_void, *const i8) -> *const c_void = std::mem::transmute(
        GetProcAddress(module, s!("il2cpp_class_get_field_from_name")).ok_or("No field export")?);
    let get_offset: unsafe extern "C" fn(*const c_void) -> usize = std::mem::transmute(
        GetProcAddress(module, s!("il2cpp_field_get_offset")).ok_or("No field-offset export")?);
    let class_label = |object: usize| -> Option<String> {
        let klass = ptr(object).ok()?;
        let label = get_name(klass as *const c_void) as usize;
        let mut bytes = Vec::new();
        for n in 0..128 {
            if !readable(label + n, 1) { return None; }
            let b = *((label + n) as *const u8);
            if b == 0 { return String::from_utf8(bytes).ok(); }
            bytes.push(b);
        }
        None
    };
    let count = |slot: usize| -> Option<i64> {
        let object = ptr(slot).ok()?;
        let klass = ptr(object).ok()?;
        for name in ["_size", "_count", "count"] {
            let name = CString::new(name).ok()?;
            let field = get_field(klass as *const c_void, name.as_ptr());
            if !field.is_null() { return number(object + get_offset(field), 4); }
        }
        None
    };
    let getter = base + 0x284CDCD;
    if !readable(getter, 7) || std::slice::from_raw_parts(getter as *const u8, 3) != [0x48, 0x8d, 0x0d] {
        return Err("Unsupported manager-getter code".into());
    }
    let displacement = std::ptr::read_unaligned((getter + 3) as *const i32) as i64;
    let slot = (getter as i64 + 7 + displacement) as usize;
    if slot != base + 0x6EA33A8 { return Err("Unsupported manager-getter slot".into()); }
    let generic = ptr(slot)?;
    let owner = ptr(generic + 0x20)?;
    let context = ptr(owner + 0xc0)?;
    let singleton_class = ptr(context)?;
    let static_fields = ptr(singleton_class + 0xb8)?;
    let instance = ptr(static_fields)?;
    if class_label(instance).as_deref() != Some("GameInstance") { return Err("Unexpected instance type".into()); }
    let manager = ptr(instance + 0x60)?;
    if class_label(manager).as_deref() != Some("RemoteFactoryManager") { return Err("Unexpected manager type".into()); }
    writeln!(log, " FACTORY SNAPSHOT non-atomic/read-only, bounded fields; no gameplay methods invoked")?;
    writeln!(log, " currentRegion={:?} currentScene={:?}", read_string_slot(manager + 0xc0), read_string_slot(manager + 0xc8))?;
    writeln!(log, " fakeUpdate={:?} firstWorldUpdate={:?}", number(manager + 0xd8, 1), number(manager + 0xd9, 1))?;
    if let Ok(region) = ptr(manager + 0xd0) {
        writeln!(log, " regionProtoType={:?} name={:?} nodes={:?} scenes={:?}", class_label(region),
            read_string_slot(region + 0x18), count(region + 0x28), count(region + 0x30))?;
    } else { writeln!(log, " regionProto=null/unreadable")?; }
    if let Ok(timer) = ptr(manager + 0x60) {
        writeln!(log, " timerType={:?} origin={:?} localCalibration={:?} correction={:?}", class_label(timer),
            number(timer + 0x20, 8), number(timer + 0x28, 8), number(timer + 0x30, 8))?;
    }
    if let Ok(controller) = ptr(manager + 0x38) {
        writeln!(log, " controllerType={:?} rootsInWorld={:?} pendingBuildings={:?} regionRoots={:?} sceneRegionMap={:?}",
            class_label(controller), count(controller + 0x80), count(controller + 0x48), count(controller + 0xd0), count(controller + 0xd8))?;
    }
    for (label, offset) in [("directAgent", 0x40), ("cacheAgent", 0x48), ("predictor", 0x70)] {
        writeln!(log, " {label}={:?}", ptr(manager + offset).ok().and_then(&class_label))?;
    }
    if let Ok(core) = ptr(instance + 0x18).and_then(|player| ptr(player + 0xa8))
        .and_then(|system| ptr(system + 0x18)) {
        if class_label(core).as_deref() == Some("RemoteFactoryCoreSystem") {
            writeln!(log, " queuedFactoryMessages={:?} waitingOperations={:?}", count(core + 0x20), count(core + 0x18))?;
            if let Ok(state) = ptr(core + 0x10) {
                writeln!(log, " regionCache={:?} appendNodeMessages={:?}", count(state + 0x28), count(state + 0x30))?;
                if let Ok(context) = ptr(state + 0x20) {
                    writeln!(log, " contextTms={:?} currentRegion={:?} regions={:?}",
                        number(context + 0x18, 8), read_string_slot(context + 0x20), count(context + 0x28))?;
                }
            }
        }
    }
    Ok(())
}
