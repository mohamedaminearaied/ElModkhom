namespace ElModkhom.Web.Services;

/// <summary>Single place that decides the UI language: en, fr or ar (right-to-left).</summary>
public static class LanguageHelper
{
    public static string Current(HttpRequest request) => request.Cookies["culture"] switch
    {
        "fr" => "fr",
        "ar" => "ar",
        _ => "en"
    };

    public static bool IsRtl(string lang) => lang == "ar";
}
