use serde::{Deserialize, Serialize};
use std::collections::HashMap;
use std::path::PathBuf;
use std::sync::atomic::{AtomicBool, AtomicUsize, Ordering};
use std::sync::{LazyLock, RwLock};
use std::time::{Duration, SystemTime};

pub(super) const SNAPSHOT_NAME: &str = "alicia_ru.json";
static STORE: LazyLock<RwLock<TranslationSnapshot>> = LazyLock::new(|| RwLock::new(TranslationSnapshot::default()));
static KEY_HOOK: AtomicBool = AtomicBool::new(false);
static GETTER_HOOK: AtomicBool = AtomicBool::new(false);
static HITS: AtomicUsize = AtomicUsize::new(0);
static ENABLED: AtomicBool = AtomicBool::new(true);

#[derive(Default, Deserialize)]
#[serde(rename_all = "PascalCase")]
pub(super) struct TranslationSnapshot {
    pub version: u32,
    pub by_id: HashMap<String, String>,
    pub by_text: HashMap<String, String>,
}

#[derive(Serialize)]
#[serde(rename_all = "PascalCase")]
struct RuntimeStatus<'a> {
    process_id: u32,
    patch_version: &'a str,
    loaded: bool,
    entries: usize,
    key_hook: bool,
    getter_hook: bool,
    hits: usize,
    error: &'a str,
    translation_enabled: bool,
}

pub(super) fn client_directory() -> PathBuf {
    std::env::current_exe().ok().and_then(|p| p.parent().map(|p| p.to_path_buf())).unwrap_or_default()
}

const RICH_TEXT_STYLES: &[(&str, &str, &str)] = &[
    ("ba.cd", "<color=#FFD800>", "</color>"),
    ("ba.chan", "<color=#FFD800>", "</color>"),
    ("ba.cryst", "<color=#21C6D0>", "</color>"),
    ("ba.fire", "<color=#FD623D>", "</color>"),
    ("ba.heal", "<color=#bed02d>", "</color>"),
    ("ba.key", "<color=#22bbff>", "</color>"),
    ("ba.pd", "<color=#aaaaaa>", "</color>"),
    ("ba.phy", "<color=#FFD800>", "</color>"),
    ("ba.poise", "<color=#E37C38>", "</color>"),
    ("ba.pulse", "<color=#FFC000>", "</color>"),
    ("ba.vdown", "<color=#ff7d7d>", "</color>"),
    ("ba.vup", "<color=#22bbff>", "</color>"),
    ("cc.vdown", "<color=#F74612>", "</color>"),
    ("cc.vup", "<color=#22BBFF>", "</color>"),
    ("fac.blue", "<color=#2f8baf>", "</color>"),
    ("fac.green", "<color=#009d82>", "</color>"),
    ("gd.key", "<color=#FFD800>", "</color>"),
    ("nar.clue", "<color=#22BBFF><b>", "</b></color>"),
    ("nar.key", "<color=#FFD800><b>", "</b></color>"),
    ("nar.mark", "<mark=#ffffff><color=#ffffff00>", "</color> </mark>"),
    ("nar.quote", "<i>", "</i>"),
    ("opt.key", "<color=#5ECDFF>", "</color>"),
    ("qu.key", "<color=#FFD800>", "</color>"),
    ("tech.get", "<color=#1e1e1e>", "</color>"),
    ("tech.key", "<color=#fff0b3>", "</color>"),
    ("toast.key", "<color=#FFD800>", "</color>"),
    ("wiki.key", "<color=#00B2FF>", "</color>"),
    ("wpn.key", "<b>", "</b>"),
    ("wpn_gem.default", "<b>", "</b>"),
    ("wpn_gem.edit", "<color=#22BBFF>", "</color>"),
];

fn resolve_rich_text(input: &str) -> String {
    if !input.contains("<@") {
        return input.to_string();
    }
    let mut out = String::with_capacity(input.len() + 16);
    let mut rest = input;
    while let Some(start) = rest.find("<@") {
        out.push_str(&rest[..start]);
        let after_at = &rest[start + 2..];
        let Some(tag_end) = after_at.find('>') else {
            out.push_str(&rest[start..]);
            return out;
        };
        let tag = &after_at[..tag_end];
        let after_tag = &after_at[tag_end + 1..];
        let Some(close) = after_tag.find("</>") else {
            out.push_str(&rest[start..]);
            return out;
        };
        let body = &after_tag[..close];
        if let Some((_, pre, post)) = RICH_TEXT_STYLES.iter().find(|(k, _, _)| *k == tag) {
            out.push_str(pre);
            out.push_str(body);
            out.push_str(post);
        } else {
            out.push_str(body);
        }
        rest = &after_tag[close + 3..];
    }
    out.push_str(rest);
    out
}

fn parse(bytes: &[u8]) -> Result<TranslationSnapshot, String> {
    let bytes = bytes.strip_prefix(&[0xef, 0xbb, 0xbf]).unwrap_or(bytes);
    let mut snapshot: TranslationSnapshot = serde_json::from_slice(bytes).map_err(|e| e.to_string())?;
    if snapshot.version != 1 {
        return Err(format!("Unsupported translation version {}", snapshot.version));
    }
    if snapshot.by_id.iter().chain(snapshot.by_text.iter()).any(|(key, value)| key.is_empty() || value.trim().is_empty()) {
        return Err("Empty translation key or value".into());
    }
    let resolved_pairs: Vec<(String, String)> = snapshot
        .by_text
        .iter()
        .filter(|(k, _)| k.contains("<@"))
        .map(|(k, v)| (resolve_rich_text(k), resolve_rich_text(v)))
        .filter(|(rk, _)| !rk.is_empty())
        .collect();
    for (rk, rv) in resolved_pairs {
        snapshot.by_text.entry(rk).or_insert(rv);
    }
    Ok(snapshot)
}

fn reload(path: &std::path::Path) -> Result<(), String> {
    let bytes = std::fs::read(path).map_err(|e| e.to_string())?;
    let next = parse(&bytes)?;
    println!("[I18n] Loaded {} translated IDs / {} exact source texts", next.by_id.len(), next.by_text.len());
    let mut store = STORE.write().map_err(|_| "Translation store lock poisoned")?;
    *store = next;
    Ok(())
}

fn fingerprint(path: &std::path::Path) -> Option<(SystemTime, u64)> {
    let info = std::fs::metadata(path).ok()?;
    Some((info.modified().ok()?, info.len()))
}

fn write_status(directory: &std::path::Path, error: &str) {
    let Ok(store) = STORE.read() else { return };
    let status = RuntimeStatus {
        process_id: std::process::id(), patch_version: "alicia-localization-v2",
        loaded: store.version == 1, entries: store.by_id.len(),
        key_hook: KEY_HOOK.load(Ordering::Relaxed), getter_hook: GETTER_HOOK.load(Ordering::Relaxed),
        hits: HITS.load(Ordering::Relaxed), error,
        translation_enabled: enabled(),
    };
    if let Ok(json) = serde_json::to_vec_pretty(&status) {
        let temporary = directory.join(format!("alicia_localization_status.{}.tmp", std::process::id()));
        if std::fs::write(&temporary, json).is_ok() {
            let _ = std::fs::rename(&temporary, directory.join("alicia_localization_status.json"));
        }
    }
}

pub(super) fn start() {
    ENABLED.store(super::mode::translation_enabled(), Ordering::Release);
    let directory = client_directory();
    let path = directory.join(SNAPSHOT_NAME);
    let previous = fingerprint(&path);
    let error = if previous.is_some() { reload(&path).err().unwrap_or_default() } else { String::new() };
    write_status(&directory, &error);
    std::thread::spawn(move || {
        let mut previous = previous;
        let mut error = error;
        let mut last_hits = HITS.load(Ordering::Relaxed);
        let mut last_error = error.clone();
        loop {
            std::thread::sleep(Duration::from_secs(2));
            let current = fingerprint(&path);
            let mut changed = false;
            if current != previous {
                previous = current;
                // An invalid/transiently missing snapshot never replaces the last valid one.
                error = reload(&path).err().unwrap_or_default();
                if !error.is_empty() { println!("[I18n] Retaining previous translations: {error}"); }
                changed = true;
            }
            let current_hits = HITS.load(Ordering::Relaxed);
            if changed || current_hits != last_hits || error != last_error {
                last_hits = current_hits;
                last_error = error.clone();
                write_status(&directory, &error);
            }
        }
    });
}

pub(super) fn set_hook_status(key: bool, getter: bool) {
    KEY_HOOK.store(key, Ordering::Relaxed);
    GETTER_HOOK.store(getter, Ordering::Relaxed);
}

pub(super) fn translate_id(id: &str) -> Option<String> {
    if !enabled() { return None; }
    let text = STORE.read().ok()?.by_id.get(id).cloned()?;
    HITS.fetch_add(1, Ordering::Relaxed);
    Some(text)
}

pub(super) fn translate_text(original: &str) -> Option<String> {
    if !enabled() { return None; }
    let text = STORE.read().ok()?.by_text.get(original).filter(|text| text.as_str() != original).cloned()?;
    HITS.fetch_add(1, Ordering::Relaxed);
    Some(text)
}

pub(super) fn enabled() -> bool { ENABLED.load(Ordering::Acquire) }

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn snapshot_preserves_ids_unicode_parameters_and_markup() {
        let snapshot = parse(r#"{"Version":1,"ById":{"ABC":"<color=red>Привет {0}</color>"},"ByText":{"Hello <@qu.key>AIC</>":"Привет <@qu.key>АИК</>"}}"#.as_bytes()).unwrap();
        assert_eq!(snapshot.by_id["ABC"], "<color=red>Привет {0}</color>");
        assert_eq!(snapshot.by_text["Hello <@qu.key>AIC</>"], "Привет <@qu.key>АИК</>");
        assert_eq!(snapshot.by_text["Hello <color=#FFD800>AIC</color>"], "Привет <color=#FFD800>АИК</color>");
    }

    #[test]
    fn invalid_snapshot_cannot_be_loaded() {
        assert!(parse(b"{broken").is_err());
        assert!(parse(br#"{"Version":2,"ById":{},"ByText":{}}"#).is_err());
        assert!(parse(br#"{"Version":1,"ById":{"id":" "},"ByText":{}}"#).is_err());
    }

    #[test]
    fn reload_retains_last_good_dictionary_and_accepts_disable() {
        let path = std::env::temp_dir().join(format!("alicia-translation-test-{}.json", std::process::id()));
        std::fs::write(&path, r#"{"Version":1,"ById":{"id":"Перевод"},"ByText":{"Source":"Перевод"}}"#).unwrap();
        reload(&path).unwrap();
        assert_eq!(translate_id("id").as_deref(), Some("Перевод"));
        std::fs::write(&path, b"{broken").unwrap();
        assert!(reload(&path).is_err());
        assert_eq!(translate_text("Source").as_deref(), Some("Перевод"));
        std::fs::write(&path, br#"{"Version":1,"ById":{},"ByText":{}}"#).unwrap();
        reload(&path).unwrap();
        assert!(translate_id("id").is_none());
        std::fs::remove_file(path).unwrap();
    }
}
