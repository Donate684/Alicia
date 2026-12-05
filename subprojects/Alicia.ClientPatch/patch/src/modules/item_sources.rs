//! Reconstructed navigation for Alpha's otherwise text-only Western Wildlands source.
//! Uses an existing regional landmark, not a claim that every plant grows at that point.
use std::{ffi::c_void, sync::atomic::{AtomicUsize, Ordering}};
use anyhow::Result;
use ilhook::x64::Registers;
use crate::il2cpp::{self, Il2CppString, MethodInfo};
use super::{HgContext, HgModule};

pub struct ItemSources;
static ID_GETTER: AtomicUsize = AtomicUsize::new(0);

fn reconstructed_destination(source_id: &str, original: &str) -> Option<&'static str> {
    if original.is_empty() && source_id == "item_obtain_gather_001" {
        Some("camp_lv001_61")
    } else {
        None
    }
}

unsafe fn is_string_getter(method: *mut MethodInfo) -> bool {
    if method.is_null() || (*method).address == 0 { return false; }
    let mut flags = 0;
    il2cpp::method_get_param_count(method) == 0 &&
        il2cpp::method_get_flags(method, &mut flags) & 0x10 == 0 &&
        il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == "System.String"
}

impl HgModule for HgContext<ItemSources> {
    unsafe fn init(&mut self) -> Result<()> {
        let domain = il2cpp::domain_get();
        if domain.is_null() { return Ok(()); }
        let assembly = (*domain).assembly_open("Common.Beyond.dll");
        if assembly.is_null() { return Ok(()); }
        let image = (*assembly).get_image();
        if image.is_null() { return Ok(()); }
        let class = (*image).class_from_name("Beyond.Cfg", "ItemObtainWayData");
        if class.is_null() { return Ok(()); }
        let id = (*class).get_method("get_id", 0);
        let map = (*class).get_method("get_mapId", 0);
        if !is_string_getter(id) || !is_string_getter(map) {
            println!("[ItemSources] Unsupported table ABI; original behavior retained.");
            return Ok(());
        }
        ID_GETTER.store(id as usize, Ordering::Release);
        match self.interceptor.replace((*map).address, on_map_id) {
            Ok(()) => println!("[ItemSources] RECONSTRUCTION: Western Wildlands Source -> map near camp_lv001_61; original unlock gates retained."),
            Err(error) => println!("[ItemSources] Hook unavailable, original behavior retained: {error}"),
        }
        Ok(())
    }
}

unsafe extern "win64" fn on_map_id(regs: *mut Registers, original_address: usize, _: usize) -> usize {
    type Getter = unsafe extern "win64" fn(*mut c_void, *const MethodInfo) -> *mut Il2CppString;
    let original: Getter = std::mem::transmute(original_address);
    let this = (*regs).rcx as *mut c_void;
    let result = original(this, (*regs).rdx as *const MethodInfo);
    // Never replace authored destinations or turn a failed lookup into success.
    if result.is_null() || (*result).length != 0 || this.is_null() { return result as usize; }
    let getter = ID_GETTER.load(Ordering::Acquire) as *const MethodInfo;
    if getter.is_null() { return result as usize; }
    let mut exception = std::ptr::null_mut();
    let id = il2cpp::runtime_invoke(getter, this, std::ptr::null_mut(), &mut exception) as *mut Il2CppString;
    if !exception.is_null() || id.is_null() || (*id).length > 128 { return result as usize; }
    if let Some(destination) = reconstructed_destination(&(*id).to_string(), "") {
        // Called by the original managed getter on its attached calling thread.
        let replacement = il2cpp::string_from_str(destination);
        if !replacement.is_null() { return replacement as usize; }
    }
    result as usize
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn only_empty_western_wildlands_source_gets_the_existing_regional_landmark() {
        assert_eq!(reconstructed_destination("item_obtain_gather_001", ""), Some("camp_lv001_61"));
        assert_eq!(reconstructed_destination("item_obtain_gather_001", "authored_mark"), None);
        assert_eq!(reconstructed_destination("item_obtain_gather_002", ""), None);
        assert_eq!(reconstructed_destination("", ""), None);
    }
}
