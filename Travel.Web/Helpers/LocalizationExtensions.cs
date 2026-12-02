using System.Globalization;

namespace Travel.Web.Helpers
{
    public static class LocalizationExtensions
    {
        // Seçili arayüz diline göre metni döndürür
        public static string GetLocalized(this Dictionary<string, string>? field)
        {
            return field.GetLocalized(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        }

        public static string GetLocalized(this Dictionary<string, string>? field, string lang)
        {
            if (field == null || field.Count == 0) return string.Empty;

            lang = lang.ToLowerInvariant();

            // 1) İstenen dil, 2) Türkçe, 3) İngilizce, 4) ilk dolu değer
            if (field.TryGetValue(lang, out var value) && !string.IsNullOrWhiteSpace(value)) return value;
            if (field.TryGetValue("tr", out var tr) && !string.IsNullOrWhiteSpace(tr)) return tr;
            if (field.TryGetValue("en", out var en) && !string.IsNullOrWhiteSpace(en)) return en;

            return field.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;
        }
    }
}
