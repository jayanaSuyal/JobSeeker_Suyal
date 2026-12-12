using System.Collections.Concurrent;
using Microsoft.AspNetCore.Html;

namespace JobSeeker_Suyal.Helpers;

/// <summary>
/// Inline SVG icon set. Using one helper keeps the markup consistent and avoids
/// shipping an icon font or a third-party JavaScript dependency.
/// </summary>
public static class SvgIcons
{
    private static readonly ConcurrentDictionary<string, HtmlString> Cache = new();

    private static readonly Dictionary<string, string> Paths = new(StringComparer.OrdinalIgnoreCase)
    {
        ["briefcase"] = "<rect x='3' y='7' width='18' height='13' rx='2.5'/><path d='M8 7V5.5A2.5 2.5 0 0 1 10.5 3h3A2.5 2.5 0 0 1 16 5.5V7M3 12h18M10 12v2h4v-2'/>",
        ["search"] = "<circle cx='11' cy='11' r='7'/><path d='m20 20-3.6-3.6'/>",
        ["pin"] = "<path d='M12 21s7-5.4 7-11a7 7 0 1 0-14 0c0 5.6 7 11 7 11Z'/><circle cx='12' cy='10' r='2.5'/>",
        ["clock"] = "<circle cx='12' cy='12' r='9'/><path d='M12 7v5l3.5 2'/>",
        ["arrow-right"] = "<path d='M4 12h15M13 6l6 6-6 6'/>",
        ["arrow-left"] = "<path d='M20 12H5M11 18l-6-6 6-6'/>",
        ["building"] = "<path d='M4 21V6a2 2 0 0 1 2-2h7a2 2 0 0 1 2 2v15M15 10h3a2 2 0 0 1 2 2v9M2 21h20M8 8h3M8 12h3M8 16h3'/>",
        ["users"] = "<path d='M16 20v-1.8a4 4 0 0 0-4-4H7a4 4 0 0 0-4 4V20'/><circle cx='9.5' cy='7' r='3.5'/><path d='M17 4.3a3.5 3.5 0 0 1 0 6.4M21 20v-1.8a4 4 0 0 0-3-3.8'/>",
        ["check"] = "<path d='m4.5 12.5 5 5 10-11'/>",
        ["close"] = "<path d='M6 6l12 12M18 6 6 18'/>",
        ["plus"] = "<path d='M12 5v14M5 12h14'/>",
        ["edit"] = "<path d='M4 20h4L19 9a2.8 2.8 0 0 0-4-4L4 16v4Z'/><path d='m14 6 4 4'/>",
        ["trash"] = "<path d='M4 7h16M9 7V4.5h6V7M6.5 7l1 13h9l1-13M10 11v5M14 11v5'/>",
        ["eye"] = "<path d='M2.5 12S6 5.5 12 5.5 21.5 12 21.5 12 18 18.5 12 18.5 2.5 12 2.5 12Z'/><circle cx='12' cy='12' r='3'/>",
        ["download"] = "<path d='M12 3v12M7 10l5 5 5-5M4 20h16'/>",
        ["logout"] = "<path d='M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9'/>",
        ["login"] = "<path d='M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4M10 17l5-5-5-5M15 12H3'/>",
        ["grid"] = "<rect x='3' y='3' width='7' height='7' rx='1.5'/><rect x='14' y='3' width='7' height='7' rx='1.5'/><rect x='3' y='14' width='7' height='7' rx='1.5'/><rect x='14' y='14' width='7' height='7' rx='1.5'/>",
        ["dashboard"] = "<path d='M3 13h8V3H3v10ZM13 21h8V3h-8v18ZM3 21h8v-5H3v5Z'/>",
        ["home"] = "<path d='m3 10.5 9-7 9 7V20a1.5 1.5 0 0 1-1.5 1.5H15V14H9v7.5H4.5A1.5 1.5 0 0 1 3 20v-9.5Z'/>",
        ["mail"] = "<rect x='3' y='5' width='18' height='14' rx='2'/><path d='m3.5 6.5 8.5 6 8.5-6'/>",
        ["phone"] = "<path d='M5 3h3l1.5 4.5L7.5 9a12 12 0 0 0 6 6l1.5-2 4.5 1.5v3a2 2 0 0 1-2.2 2A17 17 0 0 1 3 5.2 2 2 0 0 1 5 3Z'/>",
        ["shield"] = "<path d='M12 3 4.5 6v6c0 4.7 3.2 8 7.5 9 4.3-1 7.5-4.3 7.5-9V6L12 3Z'/><path d='m9 12 2 2 4-4'/>",
        ["chart"] = "<path d='M4 20V4M4 20h17M8 16v-4M12.5 16V7M17 16v-6'/>",
        ["code"] = "<path d='m8 7-5 5 5 5M16 7l5 5-5 5M13.5 4l-3 16'/>",
        ["design"] = "<path d='M12 3a9 9 0 1 0 0 18h1.5a2.5 2.5 0 0 0 0-5H12a2 2 0 0 1 0-4h4a5 5 0 0 0 5-5 4 4 0 0 0-4-4h-5Z'/><circle cx='7.5' cy='11.5' r='1'/><circle cx='9.5' cy='7.5' r='1'/><circle cx='14' cy='8.5' r='1'/>",
        ["megaphone"] = "<path d='M3 11v3a1 1 0 0 0 1 1h2l3 4h2v-5M6 11l12-5v12L6 14M18 9.5a3.5 3.5 0 0 1 0 5'/>",
        ["support"] = "<path d='M4 13a8 8 0 0 1 16 0'/><rect x='3' y='13' width='4' height='6' rx='1.5'/><rect x='17' y='13' width='4' height='6' rx='1.5'/><path d='M20 19a4 4 0 0 1-4 3h-2'/>",
        ["hotel"] = "<path d='M4 21V4h16v17M2 21h20M8 8h2M14 8h2M8 12h2M14 12h2M8 16h2M14 16h2'/>",
        ["gear"] = "<circle cx='12' cy='12' r='3.2'/><path d='M19.4 15a1.7 1.7 0 0 0 .34 1.87l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.7 1.7 0 0 0-1.87-.34 1.7 1.7 0 0 0-1 1.56V21a2 2 0 1 1-4 0v-.09A1.7 1.7 0 0 0 9 19.4a1.7 1.7 0 0 0-1.87.34l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06A1.7 1.7 0 0 0 4.6 15a1.7 1.7 0 0 0-1.56-1H3a2 2 0 1 1 0-4h.09A1.7 1.7 0 0 0 4.6 9a1.7 1.7 0 0 0-.34-1.87l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06A1.7 1.7 0 0 0 9 4.6a1.7 1.7 0 0 0 1-1.56V3a2 2 0 1 1 4 0v.09a1.7 1.7 0 0 0 1 1.56 1.7 1.7 0 0 0 1.87-.34l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06A1.7 1.7 0 0 0 19.4 9c.18.5.63.86 1.16 1H21a2 2 0 1 1 0 4h-.09a1.7 1.7 0 0 0-1.51 1Z'/>",
        ["health"] = "<path d='M12 21s-8-4.6-8-10.4A4.6 4.6 0 0 1 12 7a4.6 4.6 0 0 1 8 3.6C20 16.4 12 21 12 21Z'/>",
        ["book"] = "<path d='M4 5.5A2.5 2.5 0 0 1 6.5 3H20v15H6.5A2.5 2.5 0 0 0 4 20.5v-15Z'/><path d='M4 20.5A2.5 2.5 0 0 1 6.5 18H20v3H6.5A2.5 2.5 0 0 1 4 20.5ZM8 7h7M8 10h5'/>",
        ["star"] = "<path d='m12 3 2.8 5.7 6.2.9-4.5 4.4 1.1 6.2L12 17.3l-5.6 2.9 1.1-6.2L3 9.6l6.2-.9L12 3Z'/>",
        ["spark"] = "<path d='M12 3v4M12 17v4M3 12h4M17 12h4M5.6 5.6l2.8 2.8M15.6 15.6l2.8 2.8M18.4 5.6l-2.8 2.8M8.4 15.6l-2.8 2.8'/>",
        ["menu"] = "<path d='M4 7h16M4 12h16M4 17h16'/>",
        ["calendar"] = "<rect x='3' y='5' width='18' height='16' rx='2'/><path d='M8 3v4M16 3v4M3 10h18'/>",
        ["money"] = "<rect x='2.5' y='6' width='19' height='12' rx='2'/><circle cx='12' cy='12' r='2.6'/><path d='M6 9.5h.01M18 14.5h.01'/>",
        ["external"] = "<path d='M14 4h6v6M20 4l-9 9M18 14v5a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h5'/>",
        ["user"] = "<circle cx='12' cy='8' r='4'/><path d='M4 21v-1a6 6 0 0 1 6-6h4a6 6 0 0 1 6 6v1'/>",
        ["lock"] = "<rect x='4' y='10' width='16' height='11' rx='2'/><path d='M8 10V7a4 4 0 0 1 8 0v3M12 14v3'/>",
        ["alert"] = "<path d='M12 3 2.5 20h19L12 3Z'/><path d='M12 9v5M12 17.5h.01'/>",
        ["info"] = "<circle cx='12' cy='12' r='9'/><path d='M12 11v5M12 7.5h.01'/>",
        ["check-circle"] = "<circle cx='12' cy='12' r='9'/><path d='m8 12 3 3 5-6'/>",
        ["chevron-down"] = "<path d='m6 9 6 6 6-6'/>",
        ["filter"] = "<path d='M3 5h18l-7 8v5l-4 2v-7L3 5Z'/>",
        ["document"] = "<path d='M6 2.5h7l5 5v14H6v-19Z'/><path d='M13 2.5v5h5M9 12h6M9 15.5h6'/>",
        ["heart"] = "<path d='M12 21s-8-4.6-8-10.4A4.6 4.6 0 0 1 12 7a4.6 4.6 0 0 1 8 3.6C20 16.4 12 21 12 21Z'/>",
        ["trend"] = "<path d='M3 17.5 9 11l4 4 8-8.5M15 6.5h6v6'/>",
        ["globe"] = "<circle cx='12' cy='12' r='9'/><path d='M3 12h18M12 3a15 15 0 0 1 0 18 15 15 0 0 1 0-18Z'/>",
        ["refresh"] = "<path d='M20 11a8 8 0 0 0-14-4L3 10M3 5v5h5M4 13a8 8 0 0 0 14 4l3-3M21 19v-5h-5'/>"
    };

    public static IHtmlContent Icon(string name, string? cssClass = null)
    {
        var key = $"{name}|{cssClass}";
        return Cache.GetOrAdd(key, _ =>
        {
            var path = Paths.TryGetValue(name, out var value)
                ? value
                : Paths["briefcase"];

            var className = string.IsNullOrWhiteSpace(cssClass) ? "icon" : $"icon {cssClass}";
            return new HtmlString(
                $"<svg class='{className}' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='1.6' " +
                $"stroke-linecap='round' stroke-linejoin='round' aria-hidden='true' focusable='false'>{path}</svg>");
        });
    }

    /// <summary>Maps a category's IconKey stored in the database to an icon name.</summary>
    public static IHtmlContent CategoryIcon(string? iconKey, string? cssClass = null)
    {
        var name = iconKey switch
        {
            "code" => "code",
            "design" => "design",
            "megaphone" => "megaphone",
            "support" => "support",
            "hotel" => "hotel",
            "chart" => "chart",
            "gear" => "gear",
            "health" => "health",
            "book" => "book",
            "briefcase" => "briefcase",
            _ => "briefcase"
        };

        return Icon(name, cssClass);
    }
}
