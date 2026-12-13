use std::{ffi::{CStr, c_void}, mem::transmute, ptr, sync::OnceLock};

use ilhook::x64::Registers;

use crate::{il2cpp::{self, Il2CppClass, Il2CppString, MethodInfo}, interceptor::Interceptor};

const ICON: usize = 0x10;
const MARK: usize = 0x18;
const IMAGE: usize = 0x28;
const INSTANCE_ID: usize = 0x10;
const PREFIX: &str = "alicia_side_";
const SURVEY_PREFIX: &str = "alicia_survey_";
const SIZE: i32 = 64;

struct SpriteApi {
    texture: usize,
    texture_ctor: usize,
    pixel: usize,
    apply: usize,
    create: usize,
    get_override: usize,
    set_override: usize,
}

static API: OnceLock<SpriteApi> = OnceLock::new();
static SPRITES: [OnceLock<Option<usize>>; 4] = [const { OnceLock::new() }; 4];
static RECYCLE_MINIMAP_ICON: OnceLock<usize> = OnceLock::new();

fn symbol(id: &str) -> Option<usize> {
    if id.starts_with(PREFIX) { Some(0) }
    else if id.starts_with("alicia_survey_ether_") { Some(1) }
    else if id.starts_with("alicia_survey_sphere_") { Some(2) }
    else if id.starts_with("alicia_survey_chest_") { Some(3) }
    else { None }
}

pub(super) unsafe fn install(interceptor: &mut Interceptor) -> Option<()> {
    let domain = il2cpp::domain_get().as_ref()?;
    let image = |assembly| domain.assembly_open(assembly).as_ref()?.get_image().as_ref();
    let ui = image("Assembly-CSharp.dll")?;
    let panel = ui.class_from_name("Beyond.UI", "UIMapPanel").as_ref()?;
    let refresh = method(panel, "_RefreshIconShow", "System.Boolean", &[
        "Beyond.UI.UIMapPanel.MapIconData", "System.Boolean", "System.Boolean",
    ], false)?;
    let classes = || (0..il2cpp::image_get_class_count(ui))
        .map(|index| il2cpp::image_get_class(ui, index))
        .filter(|class| !class.is_null());
    let data = classes().find(|&class| il2cpp::class_get_declaring_type(class) == ptr::from_ref(panel)
        && CStr::from_ptr(il2cpp::class_get_name(class)).to_bytes() == b"MapIconData")?;
    let icon = classes().find(|&class| CStr::from_ptr(il2cpp::class_get_name(class)).to_bytes() == b"UIMapIcon")?;
    let mark = image("Gameplay.Beyond.dll")?.class_from_name("Beyond.Gameplay", "MapMarkInsData").as_ref()?;
    let icon_type = field_type_at(data, ICON)?;
    if !(icon_type == "UIMapIcon" || icon_type.ends_with(".UIMapIcon"))
        || field_type_at(data, MARK).as_deref() != Some("Beyond.Gameplay.MapMarkInsData")
        || !matches!(field_type_at(icon, IMAGE).as_deref(), Some("Beyond.UI.UIImage" | "UnityEngine.UI.Image"))
        || field_type_at(mark, INSTANCE_ID).as_deref() != Some("System.String")
    {
        return None;
    }

    let core = image("UnityEngine.CoreModule.dll")?;
    let texture = core.class_from_name("UnityEngine", "Texture2D").as_ref()?;
    let sprite = core.class_from_name("UnityEngine", "Sprite").as_ref()?;
    let graphic = image("UnityEngine.UI.dll")?.class_from_name("UnityEngine.UI", "Image").as_ref()?;
    let api = SpriteApi {
        texture: ptr::from_ref(texture) as usize,
        texture_ctor: method(texture, ".ctor", "System.Void", &[
            "System.Int32", "System.Int32", "UnityEngine.TextureFormat", "System.Boolean",
        ], false)?,
        pixel: method(texture, "SetPixel", "System.Void", &[
            "System.Int32", "System.Int32", "UnityEngine.Color",
        ], false)?,
        apply: method(texture, "Apply", "System.Void", &["System.Boolean", "System.Boolean"], false)?,
        create: method(sprite, "Create", "UnityEngine.Sprite", &[
            "UnityEngine.Texture2D", "UnityEngine.Rect", "UnityEngine.Vector2",
            "System.Single", "System.UInt32", "UnityEngine.SpriteMeshType",
        ], true)?,
        get_override: method(graphic, "get_overrideSprite", "UnityEngine.Sprite", &[], false)?,
        set_override: method(graphic, "set_overrideSprite", "System.Void", &["UnityEngine.Sprite"], false)?,
    };
    API.set(api).ok()?;
    interceptor.replace((*(refresh as *const MethodInfo)).address, refresh_icon).ok()?;
    println!("[SideMissionIcons] Centered quest symbol enabled.");
    Some(())
}

pub(super) unsafe fn install_minimap_filter(interceptor: &mut Interceptor) -> Option<()> {
    const DATA: &str = "Beyond.UI.UIMiniMapPanel.MiniMapIconData";
    let domain = il2cpp::domain_get().as_ref()?;
    let image = |assembly| domain.assembly_open(assembly).as_ref()?.get_image().as_ref();
    let ui = image("Assembly-CSharp.dll")?;
    let panel = ui.class_from_name("Beyond.UI", "UIMiniMapPanel").as_ref()?;
    let data = (0..il2cpp::image_get_class_count(ui))
        .map(|index| il2cpp::image_get_class(ui, index))
        .find(|&class| !class.is_null()
            && il2cpp::class_get_declaring_type(class) == ptr::from_ref(panel)
            && CStr::from_ptr(il2cpp::class_get_name(class)).to_bytes() == b"MiniMapIconData")?;
    let mark = image("Gameplay.Beyond.dll")?.class_from_name("Beyond.Gameplay", "MapMarkInsData").as_ref()?;
    if field_type_at(data, MARK).as_deref() != Some("Beyond.Gameplay.MapMarkInsData")
        || field_type_at(data, ICON).as_deref() != Some("Beyond.UI.UIMiniMapIcon")
        || field_type_at(mark, INSTANCE_ID).as_deref() != Some("System.String")
    {
        return None;
    }
    let refresh = method(panel, "_RefreshIconShow", "System.Void", &[DATA, "System.Boolean", "System.Boolean"], false)?;
    let recycle = method(panel, "_RecycleItem", "System.Void", &[DATA], false)?;
    RECYCLE_MINIMAP_ICON.set(recycle).ok()?;
    interceptor.replace((*(refresh as *const MethodInfo)).address, refresh_minimap_icon).ok()?;
    println!("[SurveyMap] Survey marks restricted to the full map.");
    Some(())
}

unsafe fn field_type_at(class: *const Il2CppClass, offset: usize) -> Option<String> {
    let mut iter = ptr::null_mut();
    while let Some(field) = il2cpp::class_get_fields(class.cast_mut(), &mut iter).as_ref() {
        if field.get_offset() == offset && il2cpp::field_get_flags(field) & 0x10 == 0 {
            return Some(il2cpp::type_name_string(il2cpp::field_get_type(field)));
        }
    }
    None
}

unsafe fn method(class: &Il2CppClass, name: &str, result: &str, args: &[&str], is_static: bool) -> Option<usize> {
    let mut iter = ptr::null_mut();
    while let Some(method) = il2cpp::class_get_methods(ptr::from_ref(class).cast_mut(), &mut iter).as_ref() {
        let mut flags = 0;
        if method.address != 0
            && CStr::from_ptr(il2cpp::method_get_name(method)).to_bytes() == name.as_bytes()
            && il2cpp::method_get_param_count(method) == args.len() as u32
            && (il2cpp::method_get_flags(method, &mut flags) & 0x10 != 0) == is_static
            && il2cpp::type_name_string(il2cpp::method_get_return_type(method)) == result
            && args.iter().enumerate().all(|(i, &ty)|
                il2cpp::type_name_string(il2cpp::method_get_param(method, i as u32)) == ty)
        {
            return Some(ptr::from_ref(method) as usize);
        }
    }
    None
}

unsafe fn read_ref(object: *const u8, offset: usize) -> *mut u8 {
    if object.is_null() { return ptr::null_mut(); }
    object.add(offset).cast::<*mut u8>().read()
}

fn is_survey_mark(id: &str) -> bool {
    id.starts_with(SURVEY_PREFIX)
}

unsafe extern "win64" fn refresh_minimap_icon(regs: *mut Registers, original: usize, _: usize) -> usize {
    type Refresh = unsafe extern "win64" fn(*mut c_void, *const u8, bool, bool, *const MethodInfo);
    type Recycle = unsafe extern "win64" fn(*mut c_void, *const u8, *const MethodInfo);
    let regs = &*regs;
    let panel = regs.rcx as *mut c_void;
    let data = regs.rdx as *const u8;
    let id = read_ref(read_ref(data, MARK), INSTANCE_ID).cast::<Il2CppString>();
    if id.as_ref().is_some_and(|id| (SURVEY_PREFIX.len() as u32..=128).contains(&id.length)
        && is_survey_mark(&id.to_string()))
    {
        if !read_ref(data, ICON).is_null() {
            if let Some(&method) = RECYCLE_MINIMAP_ICON.get() {
                let method = method as *const MethodInfo;
                let recycle: Recycle = transmute((*method).address);
                recycle(panel, data, method);
            }
        }
        return 0;
    }
    let native: Refresh = transmute(original);
    native(panel, data, regs.r8 as u8 != 0, regs.r9 as u8 != 0, regs.get_stack(5) as *const MethodInfo);
    0
}

unsafe extern "win64" fn refresh_icon(regs: *mut Registers, original: usize, _: usize) -> usize {
    type Refresh = unsafe extern "win64" fn(*mut c_void, *const u8, bool, bool, *const MethodInfo) -> bool;
    let native: Refresh = transmute(original);
    let regs = &*regs;
    let data = regs.rdx as *const u8;
    let shown = native(regs.rcx as *mut c_void, data, regs.r8 as u8 != 0, regs.r9 as u8 != 0,
        regs.get_stack(5) as *const MethodInfo);
    if shown {
        let id = read_ref(read_ref(data, MARK), INSTANCE_ID).cast::<Il2CppString>();
        let graphic = read_ref(read_ref(data, ICON), IMAGE).cast::<c_void>();
        if let (Some(api), Some(id)) = (API.get(), id.as_ref()) {
            if graphic.is_null() { return shown as usize; }
            let kind = (PREFIX.len() as u32..=128).contains(&id.length)
                .then(|| id.to_string()).as_deref().and_then(symbol);
            let desired = kind.and_then(|index| {
                *SPRITES[index].get_or_init(|| {
                    let sprite = make_sprite(api, index);
                    if sprite.is_none() {
                        println!("[SideMissionIcons] Map symbol {index} creation failed.");
                    }
                    sprite
                })
            });
            if desired.is_some() || SPRITES.iter().any(|slot| matches!(slot.get(), Some(Some(_)))) {
                let current = invoke(api.get_override, graphic, &mut []).unwrap_or(ptr::null_mut());
                if let Some(sprite) = desired.filter(|&sprite| sprite != current as usize) {
                    let _ = invoke(api.set_override, graphic, &mut [sprite as *mut c_void]);
                } else if desired.is_none() && SPRITES.iter().any(|slot| slot.get() == Some(&Some(current as usize))) {
                    // The native panel reuses image widgets between pins.
                    let _ = invoke(api.set_override, graphic, &mut [ptr::null_mut()]);
                }
            }
        }
    }
    shown as usize
}

unsafe fn invoke(method: usize, object: *mut c_void, args: &mut [*mut c_void]) -> Option<*mut c_void> {
    let mut exception = ptr::null_mut();
    let params = if args.is_empty() { ptr::null_mut() } else { args.as_mut_ptr() };
    let value = il2cpp::runtime_invoke(method as *const MethodInfo, object, params, &mut exception);
    exception.is_null().then_some(value)
}

fn arg<T>(value: &mut T) -> *mut c_void {
    ptr::from_mut(value).cast()
}

unsafe fn make_sprite(api: &SpriteApi, kind: usize) -> Option<usize> {
    let texture = il2cpp::object_new(api.texture as *mut Il2CppClass);
    if texture.is_null() { return None; }
    let (mut width, mut height) = (SIZE, SIZE);
    invoke(api.texture_ctor, texture, &mut [arg(&mut width), arg(&mut height),
        arg(&mut 4_i32), arg(&mut false)])?; // TextureFormat.RGBA32
    for y in 0..SIZE {
        for x in 0..SIZE {
            let (mut pixel_x, mut pixel_y, mut color) = (x, y, symbol_pixel(kind, x, y));
            invoke(api.pixel, texture, &mut [arg(&mut pixel_x), arg(&mut pixel_y), arg(&mut color)])?;
        }
    }
    invoke(api.apply, texture, &mut [arg(&mut false), arg(&mut true)])?;
    let sprite = invoke(api.create, ptr::null_mut(), &mut [
        texture, arg(&mut [0.0_f32, 0.0, SIZE as f32, SIZE as f32]), arg(&mut [0.5_f32, 0.5]),
        arg(&mut 100.0_f32), arg(&mut 0_u32), arg(&mut 0_i32), // SpriteMeshType.FullRect
    ])?;
    if sprite.is_null() { return None; }
    il2cpp::gchandle_new(sprite, false);
    Some(sprite as usize)
}

fn symbol_pixel(kind: usize, x: i32, y: i32) -> [f32; 4] {
    if kind == 0 { return pin_pixel(x, y); }
    let dx = (2 * x + 1 - SIZE).abs();
    let dy = (2 * y + 1 - SIZE).abs();
    let (distance, fill) = match kind {
        1 => (dx + dy, [0.40, 0.87, 1.0, 1.0]),
        2 => (dx * dx + dy * dy, [0.80, 0.66, 1.0, 1.0]),
        _ => (dx.max(dy * 3 / 2), [1.0, 0.77, 0.40, 1.0]),
    };
    let (inside, edge) = if kind == 2 { (240, 360) } else { (16, 22) };
    if distance <= inside && !(kind == 3 && dy <= 2) { fill }
    else if distance <= edge { [0.12, 0.13, 0.18, 1.0] }
    else { [0.0; 4] }
}

fn pin_pixel(x: i32, y: i32) -> [f32; 4] {
    let dx = (2 * x + 1 - SIZE).abs();
    let dy = (2 * y + 1 - SIZE).abs();
    match dx + dy {
        0..=30 if dx <= 4 && ((SIZE / 2 + 1..=SIZE / 2 + 8).contains(&y)
            || (SIZE / 2 - 7..=SIZE / 2 - 4).contains(&y)) => [0.12, 0.10, 0.07, 1.0],
        0..=30 => [1.0, 0.83, 0.28, 1.0],
        31..=36 => [0.17, 0.13, 0.06, 1.0],
        _ => [0.0; 4],
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn minimap_filter_matches_only_survey_marks() {
        for kind in ["ether", "sphere", "chest", "mine"] {
            assert!(is_survey_mark(&format!("alicia_survey_{kind}_map01_lv001_1")));
        }
        assert!(!is_survey_mark("alicia_side_map01_lv001_1"));
        assert!(!is_survey_mark("minepoint_lv001_1"));
        assert!(!is_survey_mark("plantpoint_lv001_1"));
    }

    #[test]
    fn symbol_is_centered_with_transparent_padding() {
        assert_eq!(pin_pixel(0, 0)[3], 0.0);
        assert_eq!(pin_pixel(32, 13)[3], 0.0);
        assert_eq!(pin_pixel(32, 14)[3], 1.0);
        assert_eq!(pin_pixel(32, 49)[3], 1.0);
        assert_eq!(pin_pixel(32, 50)[3], 0.0);
        assert_ne!(pin_pixel(32, 37), pin_pixel(38, 37));
        for y in 0..SIZE {
            for x in 0..SIZE {
                assert_eq!(pin_pixel(x, y)[3], pin_pixel(SIZE - 1 - x, SIZE - 1 - y)[3]);
            }
        }
    }
}
