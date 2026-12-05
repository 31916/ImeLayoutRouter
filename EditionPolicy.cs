static class EditionPolicy
{
#if SIMPLE_EDITION
    public static bool IsSimple => true;
    public const string Label = "V1 日本語簡易版";
    public const string SettingsFile = "settings-v1.json";
    public static bool SupportsSource(ushort languageId) => languageId == 0x0411;
#else
    public static bool IsSimple => false;
    public const string ProductName = "IME Layout Router V1";
    public const string Label = "V1 Full edition";
    // Continue reading settings from earlier installations of the full edition.
    public const string SettingsFile = "settings-v2.json";
    public static bool SupportsSource(ushort languageId) => ImeLanguage.IsSupported(languageId);
#endif
}
