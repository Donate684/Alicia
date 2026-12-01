use std::ffi::c_void;
use std::sync::OnceLock;
use std::{fmt, ptr};
use windows::core::{s, PCSTR};
use windows::Win32::System::LibraryLoader::{GetModuleHandleA, GetProcAddress};

static IL2CPP: OnceLock<Il2cpp> = OnceLock::new();

pub fn init() -> Result<(), &'static str> {
    let il2cpp = unsafe { Il2cpp::load() };
    IL2CPP.set(il2cpp).map_err(|_| "IL2CPP already initialized")
}

pub trait AsCStr {
    fn as_cstr(&self) -> *const i8;
}

impl AsCStr for str {
    fn as_cstr(&self) -> *const i8 {
        let bytes = format!("{self}\0");
        let ptr = bytes.as_ptr().cast();
        std::mem::forget(bytes);
        ptr
    }
}

impl AsCStr for &str {
    fn as_cstr(&self) -> *const i8 {
        (*self).as_cstr()
    }
}

macro_rules! il2cpp_struct {
    ($(fn $name:ident($($arg:ident: $ty:ty),*) -> $ret:ty;)*) => {
        pub struct Il2cpp {
            $(pub $name: unsafe extern "C" fn($($ty),*) -> $ret,)*
        }

        impl Il2cpp {
            pub unsafe fn load() -> Self {
                let module = unsafe { GetModuleHandleA(s!("GameAssembly.dll")).unwrap() };
                println!("GameAssembly: {:#x}", module.0 as usize);
                Self {
                    $($name: {
                        let sym = concat!("il2cpp_", stringify!($name), "\0");
                        let proc = unsafe { GetProcAddress(module, PCSTR(sym.as_ptr())) }
                            .expect(concat!("export not found: il2cpp_", stringify!($name)));
                        unsafe { std::mem::transmute::<unsafe extern "system" fn() -> isize,
                                                        unsafe extern "C" fn($($ty),*) -> $ret>(proc) }
                    },)*
                }
            }
        }

        $(pub unsafe fn $name($($arg: $ty),*) -> $ret {
            unsafe { (crate::il2cpp::IL2CPP.get().unwrap().$name)($($arg),*) }
        })*
    };
}

il2cpp_struct! {
    fn domain_get() -> *mut Il2CppDomain;
    fn domain_get_assemblies(domain: *const Il2CppDomain, size: *mut usize) -> *const *const Il2CppAssembly;
    fn domain_assembly_open(domain: *mut Il2CppDomain, name: *const i8) -> *const Il2CppAssembly;
    fn assembly_get_image(assembly: *const Il2CppAssembly) -> *const Il2CppImage;
    fn image_get_name(image: *const Il2CppImage) -> *const i8;
    fn image_get_class_count(image: *const Il2CppImage) -> usize;
    fn image_get_class(image: *const Il2CppImage, index: usize) -> *const Il2CppClass;
    fn class_from_name(image: *const Il2CppImage, namespace: *const i8, name: *const i8) -> *mut Il2CppClass;
    fn class_get_name(klass: *const Il2CppClass) -> *const i8;
    fn class_get_namespace(klass: *const Il2CppClass) -> *const i8;
    fn class_get_declaring_type(klass: *const Il2CppClass) -> *const Il2CppClass;
    fn class_get_method_from_name(klass: *mut Il2CppClass, name: *const i8, args_count: i32) -> *mut MethodInfo;
    fn class_get_methods(klass: *mut Il2CppClass, iter: *mut *mut c_void) -> *const MethodInfo;
    fn class_get_field_from_name(klass: *mut Il2CppClass, name: *const i8) -> *mut Il2CppField;
    fn class_get_fields(klass: *mut Il2CppClass, iter: *mut *mut c_void) -> *const Il2CppField;
    fn field_get_name(field: *const Il2CppField) -> *const i8;
    fn field_get_flags(field: *const Il2CppField) -> i32;
    fn field_get_type(field: *const Il2CppField) -> *const Il2CppType;
    fn field_static_get_value(field: *const Il2CppField, value: *mut c_void) -> ();
    fn object_unbox(obj: *mut c_void) -> *mut c_void;
    fn method_get_name(method: *const MethodInfo) -> *const i8;
    fn method_get_param_count(method: *const MethodInfo) -> u32;
    fn method_get_return_type(method: *const MethodInfo) -> *const Il2CppType;
    fn method_get_flags(method: *const MethodInfo, implementation_flags: *mut u32) -> u32;
    fn method_get_param(method: *const MethodInfo, index: u32) -> *const Il2CppType;
    fn type_get_name(ty: *const Il2CppType) -> *mut i8;
    fn free(ptr: *mut c_void) -> ();
    fn field_get_offset(field: *mut Il2CppField) -> usize;
    fn string_new(str: *const i8) -> *mut Il2CppString;
    fn string_new_utf16(text: *const u16, len: i32) -> *mut Il2CppString;
    fn object_new(klass: *mut Il2CppClass) -> *mut c_void;
    fn object_get_class(obj: *mut c_void) -> *mut Il2CppClass;
    fn runtime_invoke(method: *const MethodInfo, obj: *mut c_void, params: *mut *mut c_void, exc: *mut *mut c_void) -> *mut c_void;
    fn gchandle_new(obj: *mut c_void, pinned: bool) -> u32;
}

pub unsafe fn string_from_str(s: &str) -> *mut Il2CppString {
    let utf16: Vec<u16> = s.encode_utf16().collect();
    unsafe { string_new_utf16(utf16.as_ptr(), utf16.len() as i32) }
}

pub unsafe fn type_name_string(ty: *const Il2CppType) -> String {
    if ty.is_null() {
        return String::new();
    }
    unsafe {
        let ptr = type_get_name(ty);
        if ptr.is_null() {
            return String::new();
        }
        let s = std::ffi::CStr::from_ptr(ptr).to_string_lossy().into_owned();
        free(ptr.cast());
        s
    }
}

#[repr(C)]
pub struct Il2CppString {
    pub header: u128,
    pub length: u32,
    pub first_char: u16,
}

impl fmt::Display for Il2CppString {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        let chars = unsafe {
            std::slice::from_raw_parts(
                (ptr::from_ref(&self.first_char)).cast::<u16>(),
                self.length as usize,
            )
        };
        write!(f, "{}", String::from_utf16_lossy(chars))
    }
}

#[repr(C)]
pub struct Il2CppDomain;
#[repr(C)]
pub struct Il2CppAssembly;
#[repr(C)]
pub struct Il2CppImage;
#[repr(C)]
pub struct Il2CppClass;
#[repr(C)]
pub struct Il2CppField;

#[repr(C)]
pub struct Il2CppType;

#[repr(C)]
pub struct MethodInfo {
    pub address: usize,
}

impl Il2CppDomain {
    pub unsafe fn assembly_open(&self, name: &str) -> *const Il2CppAssembly {
        unsafe {
            domain_assembly_open(
                ptr::from_ref::<Il2CppDomain>(self).cast_mut(),
                name.as_cstr(),
            )
        }
    }
}

impl Il2CppAssembly {
    pub unsafe fn get_image(&self) -> *const Il2CppImage {
        unsafe { assembly_get_image(ptr::from_ref(self)) }
    }
}

impl Il2CppImage {
    pub unsafe fn class_from_name(&self, namespace: &str, name: &str) -> *mut Il2CppClass {
        unsafe { class_from_name(ptr::from_ref(self), namespace.as_cstr(), name.as_cstr()) }
    }
}

impl Il2CppClass {
    pub unsafe fn get_method(&self, name: &str, args: i32) -> *mut MethodInfo {
        unsafe {
            class_get_method_from_name(
                ptr::from_ref::<Il2CppClass>(self).cast_mut(),
                name.as_cstr(),
                args,
            )
        }
    }

    pub unsafe fn get_field(&self, name: &str) -> *mut Il2CppField {
        unsafe {
            class_get_field_from_name(
                ptr::from_ref::<Il2CppClass>(self).cast_mut(),
                name.as_cstr(),
            )
        }
    }
}

impl Il2CppField {
    pub unsafe fn get_offset(&self) -> usize {
        unsafe { field_get_offset(ptr::from_ref::<Il2CppField>(self).cast_mut()) }
    }
}
