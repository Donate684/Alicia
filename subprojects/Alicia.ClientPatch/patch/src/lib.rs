#![allow(dead_code, unused_unsafe)]

use std::sync::{LazyLock, RwLock};
use std::time::{Duration, Instant};

use windows::core::s;
#[cfg(feature = "diagnostics")]
use windows::Win32::System::Console::AllocConsole;
use windows::Win32::{
    Foundation::HINSTANCE,
    System::{
        LibraryLoader::{GetModuleHandleA, GetProcAddress},
        SystemServices::DLL_PROCESS_ATTACH,
    },
};

// The patch's println! call sites are diagnostic output. In a player build
// keep the format checks without evaluating or emitting the logging code.
#[cfg(not(feature = "diagnostics"))]
macro_rules! println {
    ($($arg:tt)*) => {
        if false {
            ::std::println!($($arg)*);
        }
    };
}

mod il2cpp;
#[cfg(feature = "diagnostics")]
mod alicia_diagnostics;
mod interceptor;
mod modules;

use modules::{CcpBlocker, FactionNpcs, HgContext, Http, I18n, ItemSources, ModuleManager, QuestTracking, RiftTravel};
use modules::RiftRestart;

static MODULE_MANAGER: LazyLock<RwLock<ModuleManager>> =
    LazyLock::new(|| RwLock::new(ModuleManager::new()));

#[macro_export]
macro_rules! wait {
    ($($module:literal),+) => {
        loop {
            if unsafe { true $( && ::windows::Win32::System::LibraryLoader::GetModuleHandleA(s!($module)).is_ok() )+ } {
                break;
            }
            ::std::thread::sleep(::std::time::Duration::from_secs(2));
        }
    };
}

macro_rules! load_module {
    ($module:ty) => {
        unsafe { MODULE_MANAGER.write().unwrap_unchecked().enable(HgContext::<$module>::new()) };
    };
    ($($module:ty),+) => { $(load_module!($module);)+ }
}

unsafe fn on_attach() {
    let mut exe_buf = [0u16; 512];
    let len = windows::Win32::System::LibraryLoader::GetModuleFileNameW(None, &mut exe_buf) as usize;
    if len > 0 {
        let exe_str = String::from_utf16_lossy(&exe_buf[..len]).to_lowercase();
        if exe_str.contains("crashhandler") || !exe_str.contains("endfield") {
            return;
        }
    }

    #[cfg(feature = "diagnostics")]
    let _ = unsafe { AllocConsole() };
    let started = Instant::now();

    // Passively wait for FairGuard unpack + Unity Gfx/Wwise init without touching GameAssembly early
    wait_for_engine_ready(started);

    load_module!(CcpBlocker);
    println!("Endfield patch injected (t={}ms)", started.elapsed().as_millis());

    il2cpp::init().expect("Failed to init IL2CPP");
    while unsafe { il2cpp::domain_get() }.is_null() {
        std::thread::sleep(Duration::from_millis(25));
    }

    load_module!(RiftTravel);
    // Passive collector: reads only explicit targets; never invokes gameplay.
    #[cfg(feature = "diagnostics")]
    alicia_diagnostics::start();

    println!("Initializing modules (t={}ms)...", started.elapsed().as_millis());
    load_module!(Http, I18n, ItemSources, QuestTracking, FactionNpcs, RiftRestart);
    println!("Done (t={}ms).", started.elapsed().as_millis());
}

unsafe fn wait_for_engine_ready(started: Instant) {
    // On-disk FairGuard-encrypted prologue bytes of il2cpp_domain_get
    const ENCRYPTED_PROLOGUE: [u8; 4] = [0x88, 0xA9, 0xAE, 0x01];
    let mut d3d_seen_at: Option<Instant> = None;

    loop {
        let ga_ok = unsafe { GetModuleHandleA(s!("GameAssembly.dll")) }.ok();
        let d3d_ok = unsafe { GetModuleHandleA(s!("d3d11.dll")) }.is_ok();
        let wwise_ok = unsafe { GetModuleHandleA(s!("AkSoundEngine.dll")) }.is_ok();

        if d3d_ok && d3d_seen_at.is_none() {
            d3d_seen_at = Some(Instant::now());
        }

        let unpacked = if let Some(ga) = ga_ok {
            if let Some(proc) = unsafe { GetProcAddress(ga, s!("il2cpp_domain_get")) } {
                let head = unsafe { (proc as *const [u8; 4]).read_volatile() };
                head != ENCRYPTED_PROLOGUE
            } else {
                false
            }
        } else {
            false
        };

        let fallback_elapsed = d3d_seen_at
            .map(|t| t.elapsed() >= Duration::from_secs(1))
            .unwrap_or(false);

        if unpacked && d3d_ok && (wwise_ok || fallback_elapsed) {
            println!(
                "[Init] Engine ready in {} ms (wwise={wwise_ok})",
                started.elapsed().as_millis()
            );
            break;
        }
        std::thread::sleep(Duration::from_millis(25));
    }
}

#[unsafe(no_mangle)]
#[allow(non_snake_case)]
unsafe extern "system" fn DllMain(_: HINSTANCE, call_reason: u32, _: *mut ()) -> bool {
    if call_reason == DLL_PROCESS_ATTACH {
        std::thread::spawn(|| unsafe { on_attach() });
    }
    true
}
