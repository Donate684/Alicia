//! The English client stays unchanged; only Russian dictionary replacement is enabled/disabled.
use serde::Deserialize;

#[derive(Deserialize)]
#[serde(rename_all = "PascalCase")]
struct Config {
    mode: Option<String>,
    translation_enabled: Option<bool>,
}

fn parse(bytes: &[u8]) -> Result<bool, String> {
    let bytes = bytes.strip_prefix(&[0xef, 0xbb, 0xbf]).unwrap_or(bytes);
    let config: Config = serde_json::from_slice(bytes).map_err(|error| error.to_string())?;
    match config.mode.as_deref() {
        Some("ru") => Ok(true),
        Some("en") => Ok(false),
        Some(other) => Err(format!("Unknown translation Mode: {other}")),
        None => Ok(config.translation_enabled.unwrap_or(true)),
    }
}

pub(in crate::modules) fn configured_translation_mode() -> Result<bool, String> {
    match std::fs::read(super::translation_store::client_directory().join("alicia_language.json")) {
        Ok(bytes) => parse(&bytes),
        Err(error) if error.kind() == std::io::ErrorKind::NotFound => Ok(true),
        Err(error) => Err(error.to_string()),
    }
}

pub(super) fn translation_enabled() -> bool {
    let result = configured_translation_mode();
    let enabled = result.as_ref().copied().unwrap_or(false);
    #[cfg(feature = "diagnostics")]
    {
        let directory = super::translation_store::client_directory();
        let status = serde_json::json!({"ProcessId": std::process::id(), "Mode": if enabled { "ru" } else { "en" },
            "EngineLanguage": "Unchanged", "SourceOverride": false,
            "Error": result.err().unwrap_or_default()});
        if let Ok(bytes) = serde_json::to_vec_pretty(&status) {
            let temporary = directory.join(format!("alicia_language_status.{}.tmp", std::process::id()));
            if std::fs::write(&temporary, bytes).is_ok() {
                let _ = std::fs::rename(temporary, directory.join("alicia_language_status.json"));
            }
        }
    }
    enabled
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn file_mode_controls_only_translation_and_keeps_legacy_choices_readable() {
        assert!(parse(br#"{"Mode":"ru"}"#).unwrap());
        assert!(!parse(br#"{"Mode":"en"}"#).unwrap());
        assert!(!parse(br#"{"Mode":"en","TranslationEnabled":true}"#).unwrap());
        assert!(parse(br#"{"TextLanguage":"ChineseSimplified"}"#).unwrap());
        assert!(!parse(br#"{"TextLanguage":"English","TranslationEnabled":false}"#).unwrap());
        assert!(parse(br#"{"Mode":"unknown"}"#).is_err());
        assert!(parse(b"broken").is_err());
    }
}
