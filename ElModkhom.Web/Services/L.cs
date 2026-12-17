using System.Globalization;

namespace ElModkhom.Web.Services;

/// <summary>
/// Translation helper. English text is the key: French is passed next to it, Arabic comes from
/// ArabicDictionary (falls back to English when a text has no Arabic yet).
/// </summary>
public static class L
{
    public static string T(string lang, string en, string fr) => lang switch
    {
        "fr" => fr == en && FrenchFallback.Map.TryGetValue(en, out var f) ? f : fr,
        "ar" => ArabicDictionary.Map.TryGetValue(en, out var ar) ? ar : en,
        _ => en
    };

    /// <summary>Same as T with {0}, {1}... placeholders.</summary>
    public static string F(string lang, string en, string fr, params object[] args) =>
        string.Format(CultureInfo.InvariantCulture, T(lang, en, fr), args);

    /// <summary>Picks the best translation row (language, then English, then any).</summary>
    public static string Pick(IEnumerable<(string Lang, string Text)> rows, string lang, string fallback = "")
    {
        var list = rows.ToList();
        return list.FirstOrDefault(r => r.Lang == lang).Text
               ?? list.FirstOrDefault(r => r.Lang == "en").Text
               ?? list.FirstOrDefault().Text
               ?? fallback;
    }
}
