using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Html;

namespace ElModkhom.Web.Services;

/// <summary>Server-side SVG charts (no JavaScript, works with the strict CSP). Colours come from CSS classes.</summary>
public static class SvgCharts
{
    private static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static IHtmlContent Bars(IReadOnlyList<(string Label, decimal Value)> data, string title)
    {
        const int w = 480, h = 240, left = 8, bottom = 34, top = 26;
        var sb = new StringBuilder();
        sb.Append($"<svg class=\"chart\" viewBox=\"0 0 {w} {h}\" role=\"img\" aria-label=\"{WebUtility.HtmlEncode(title)}\">");
        var max = data.Count == 0 ? 0m : data.Max(d => d.Value);
        if (max <= 0) max = 1;
        var slot = (w - left * 2) / (double)Math.Max(1, data.Count);
        var barW = slot * 0.62;
        sb.Append($"<line class=\"axis\" x1=\"{left}\" y1=\"{h - bottom}\" x2=\"{w - left}\" y2=\"{h - bottom}\" />");
        for (var i = 0; i < data.Count; i++)
        {
            var (label, value) = data[i];
            var bh = (double)(value / max) * (h - bottom - top);
            var x = left + i * slot + (slot - barW) / 2;
            var y = h - bottom - bh;
            sb.Append($"<rect class=\"bar\" x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(barW)}\" height=\"{N(Math.Max(bh, value > 0 ? 2 : 0))}\" rx=\"2\"><title>{WebUtility.HtmlEncode(label)}: {value.ToString("0.##", CultureInfo.InvariantCulture)}</title></rect>");
            if (value > 0)
                sb.Append($"<text class=\"val\" x=\"{N(x + barW / 2)}\" y=\"{N(y - 5)}\" text-anchor=\"middle\">{value.ToString("0.#", CultureInfo.InvariantCulture)}</text>");
            if (data.Count <= 8 || i % 2 == 0)
                sb.Append($"<text class=\"lbl\" x=\"{N(x + barW / 2)}\" y=\"{h - 12}\" text-anchor=\"middle\">{WebUtility.HtmlEncode(label)}</text>");
        }
        sb.Append("</svg>");
        return new HtmlString(sb.ToString());
    }

    public static IHtmlContent Donut(IReadOnlyList<(string Label, int Value)> data, string centerText, string title)
    {
        const double r = 70, c = 2 * Math.PI * r;
        var total = data.Sum(d => d.Value);
        var sb = new StringBuilder();
        sb.Append($"<svg class=\"chart donut\" viewBox=\"0 0 200 200\" role=\"img\" aria-label=\"{WebUtility.HtmlEncode(title)}\">");
        sb.Append($"<circle class=\"ring-bg\" cx=\"100\" cy=\"100\" r=\"{N(r)}\" fill=\"none\" stroke-width=\"26\" />");
        if (total > 0)
        {
            double offset = 0;
            for (var i = 0; i < data.Count; i++)
            {
                if (data[i].Value == 0) continue;
                var len = data[i].Value / (double)total * c;
                sb.Append($"<circle class=\"seg c{i % 7}\" cx=\"100\" cy=\"100\" r=\"{N(r)}\" fill=\"none\" stroke-width=\"26\" stroke-dasharray=\"{N(len)} {N(c - len)}\" stroke-dashoffset=\"{N(-offset)}\" transform=\"rotate(-90 100 100)\"><title>{WebUtility.HtmlEncode(data[i].Label)}: {data[i].Value}</title></circle>");
                offset += len;
            }
        }
        sb.Append($"<text class=\"center\" x=\"100\" y=\"108\" text-anchor=\"middle\">{WebUtility.HtmlEncode(centerText)}</text></svg>");
        return new HtmlString(sb.ToString());
    }
}
