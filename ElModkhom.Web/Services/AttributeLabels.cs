namespace ElModkhom.Web.Services;

/// <summary>French and Arabic labels for the attribute tables (Materials, Colors, Styles, Uses), which store one English name only.</summary>
public static class AttributeLabels
{
    private static readonly Dictionary<string, (string Fr, string Ar)> Labels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Terracotta"] = ("Terre cuite", "الطين المشوي"),
        ["Glazed earthenware"] = ("Faïence émaillée", "الفخار المطلي"),
        ["Stoneware"] = ("Grès", "الحجر الخزفي"),
        ["Cobalt blue"] = ("Bleu cobalt", "أزرق كوبالتي"),
        ["Sand"] = ("Sable", "رملي"),
        ["Ivory"] = ("Ivoire", "عاجي"),
        ["Olive green"] = ("Vert olive", "أخضر زيتوني"),
        ["Traditional"] = ("Traditionnel", "تقليدي"),
        ["Contemporary"] = ("Contemporain", "عصري"),
        ["Mediterranean"] = ("Méditerranéen", "متوسطي"),
        ["Serving"] = ("Service", "التقديم"),
        ["Drinks"] = ("Boissons", "المشروبات"),
        ["Decoration"] = ("Décoration", "الديكور"),
        ["Storage"] = ("Rangement", "التخزين")
    };

    public static string Translate(string name, string lang) =>
        lang != "en" && Labels.TryGetValue(name, out var l) ? (lang == "fr" ? l.Fr : l.Ar) : name;
}
