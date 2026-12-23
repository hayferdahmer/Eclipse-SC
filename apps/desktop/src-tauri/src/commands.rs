use serde::Serialize;

#[derive(Debug, Serialize)]
#[serde(rename_all = "camelCase")]
pub struct AppInfo {
    product_name: &'static str,
    version: &'static str,
}

#[tauri::command]
pub fn get_app_info() -> AppInfo {
    AppInfo {
        product_name: "Eclipse SC",
        version: env!("CARGO_PKG_VERSION"),
    }
}

#[cfg(test)]
mod tests {
    use super::get_app_info;

    #[test]
    fn app_info_contains_product_name_and_version() {
        let info = get_app_info();

        assert_eq!(info.product_name, "Eclipse SC");
        assert!(!info.version.is_empty());
    }
}
