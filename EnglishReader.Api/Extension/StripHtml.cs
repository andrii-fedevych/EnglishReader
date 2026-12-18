using System.Net;
using System.Text.RegularExpressions;

namespace EnglishReader.Api.Extension;

public static partial class StripHtmlExtension
{
    [GeneratedRegex("<.*?>")]
    private static partial Regex HtmlTag();
    
    public static string StripHtml(this string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var text = WebUtility.HtmlDecode(HtmlTag().Replace(input, " "));
        return Regex.Replace(text, @"\s+", " ").Trim();
    }
}
