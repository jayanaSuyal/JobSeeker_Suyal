using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;

namespace JobSeeker_Suyal.Helpers;

/// <summary>
/// Renders plain-text job descriptions safely. Blank lines become paragraphs and
/// lines beginning with a dash become a bullet list, without ever trusting raw HTML.
/// </summary>
public static class TextContent
{
    private static readonly HtmlEncoder Encoder = HtmlEncoder.Default;

    public static IHtmlContent RichText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return HtmlString.Empty;
        }

        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var builder = new StringBuilder();
        var inList = false;

        void CloseList()
        {
            if (inList)
            {
                builder.Append("</ul>");
                inList = false;
            }
        }

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();

            if (line.Length == 0)
            {
                CloseList();
                continue;
            }

            var isBullet = line.StartsWith("- ", StringComparison.Ordinal) ||
                           line.StartsWith("• ", StringComparison.Ordinal) ||
                           line.StartsWith("* ", StringComparison.Ordinal);

            if (isBullet)
            {
                if (!inList)
                {
                    builder.Append("<ul>");
                    inList = true;
                }

                builder.Append("<li>").Append(Encoder.Encode(line[2..].Trim())).Append("</li>");
            }
            else
            {
                CloseList();
                builder.Append("<p>").Append(Encoder.Encode(line)).Append("</p>");
            }
        }

        CloseList();
        return new HtmlString(builder.ToString());
    }
}
