use std::collections::HashSet;
use anyhow::Result;

use ilhook::x64::Registers;
use crate::il2cpp;
use super::{HgContext, HgModule};
mod helpers;
mod login;
mod font_api;
mod font;
mod text;
mod fit;
mod runtime;
mod mode;
mod translation_store;
pub(super) use mode::configured_translation_mode;
use helpers::*;
use login::init_mock_login_skip;
use font_api::init_font_api;
use text::*;
pub struct I18n;

impl HgModule for HgContext<I18n> {
    unsafe fn init(&mut self) -> Result<()> {
        unsafe {
            let domain = il2cpp::domain_get();
            if domain.is_null() {
                println!("[I18n] domain is null");
                return Ok(());
            }

            init_font_api(domain, self);
            fit::initialize(domain);
            runtime::initialize(domain, self);
            init_mock_login_skip(domain, self);

            let mut hooked_addrs = HashSet::new();
            let tmp_targets = [
                ("Unity.TextMeshPro.dll", "TMPro", "TMP_Text", "set_text", 1),
                ("Unity.TextMeshPro.dll", "TMPro", "TMP_Text", "SetText", 1),
                ("UI.Beyond.dll", "Beyond.UI", "UIText", "set_text", 1),
                ("UI.Beyond.dll", "Beyond.UI", "UIText", "SetText", 1),
            ];

            for (asm_name, ns, cls_name, method_name, argc) in tmp_targets {
                if let Some(addr) = find_method_addr(domain, asm_name, ns, cls_name, method_name, argc)
                {
                    if hooked_addrs.insert(addr) {
                        match self.interceptor.attach(addr, on_tmp_set_text_rdx) {
                            Ok(()) => println!(
                                "[I18n] Hooked {ns}.{cls_name}::{method_name}({argc}) @ {addr:#x}"
                            ),
                            Err(e) => println!(
                                "[I18n] Failed to hook {ns}.{cls_name}::{method_name} @ {addr:#x}: {e}"
                            ),
                        }
                    }
                }
            }

            install_text_overloads(domain, self, &mut hooked_addrs);

            if let Some(addr) = find_method_addr(
                domain,
                "UnityEngine.UI.dll",
                "UnityEngine.UI",
                "Text",
                "set_text",
                1,
            ) {
                if hooked_addrs.insert(addr) {
                    let _ = self.interceptor.attach(addr, on_legacy_set_text_rdx);
                    println!("[I18n] Hooked UnityEngine.UI.Text::set_text(1) @ {addr:#x}");
                }
            }

            let gui_content_cls = find_class(
                domain,
                "UnityEngine.IMGUIModule.dll",
                "UnityEngine",
                "GUIContent",
            );
            let gui_temp = find_method_exact(gui_content_cls, "Temp", &["System.String"]);
            if !gui_temp.is_null() && (*gui_temp).address != 0 && hooked_addrs.insert((*gui_temp).address) {
                let _ = self.interceptor.attach((*gui_temp).address, on_static_set_text_rcx);
                println!("[I18n] Hooked UnityEngine.GUIContent::Temp(string) @ {:#x}", (*gui_temp).address);
            }
            let gui_ctor = find_method_exact(gui_content_cls, ".ctor", &["System.String"]);
            if !gui_ctor.is_null() && (*gui_ctor).address != 0 && hooked_addrs.insert((*gui_ctor).address) {
                let _ = self.interceptor.attach((*gui_ctor).address, on_legacy_set_text_rdx);
                println!("[I18n] Hooked UnityEngine.GUIContent::.ctor(string) @ {:#x}", (*gui_ctor).address);
            }

            // Initialize get_text / set_text APIs for prefab-baked OnEnable/Awake translation
            let tmp_cls = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TMP_Text");
            let tmp_ugui_cls = find_class(domain, "Unity.TextMeshPro.dll", "TMPro", "TextMeshProUGUI");
            let ui_text_cls = find_class(domain, "UnityEngine.UI.dll", "UnityEngine.UI", "Text");
            let ui_beyond_cls = find_class(domain, "UI.Beyond.dll", "Beyond.UI", "UIText");

            let tmp_get_text = find_method_exact(tmp_cls, "get_text", &[]);
            let tmp_set_text = find_method_exact(tmp_cls, "set_text", &["System.String"]);
            let ui_get_text = find_method_exact(ui_text_cls, "get_text", &[]);
            let ui_set_text = find_method_exact(ui_text_cls, "set_text", &["System.String"]);

            if let Ok(mut g) = TEXT_API.lock() {
                *g = Some(TextApi {
                    tmp_get_text,
                    tmp_set_text,
                    ui_get_text,
                    ui_set_text,
                });
            }

            for (cls, label, cb) in [
                (tmp_ugui_cls, "TMPro.TextMeshProUGUI::OnEnable", on_tmp_enable as unsafe extern "win64" fn(*mut Registers, usize)),
                (ui_beyond_cls, "Beyond.UI.UIText::Awake", on_tmp_enable as unsafe extern "win64" fn(*mut Registers, usize)),
                (ui_text_cls, "UnityEngine.UI.Text::OnEnable", on_ui_text_enable as unsafe extern "win64" fn(*mut Registers, usize)),
            ] {
                if !cls.is_null() {
                    for m_name in ["OnEnable", "Awake"] {
                        if label.ends_with(m_name) {
                            let m = (*cls).get_method(m_name, 0);
                            if !m.is_null() && (*m).address != 0 && hooked_addrs.insert((*m).address) {
                                let _ = self.interceptor.attach((*m).address, cb);
                                println!("[I18n] Hooked {label}(0) @ {:#x}", (*m).address);
                            }
                        }
                    }
                }
            }
        }
        Ok(())
    }
}
