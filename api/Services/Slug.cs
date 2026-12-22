namespace api.Services;

using System.Text.RegularExpressions;

public static partial class Slug
{
    // Slugs become URL segments and image file names, so only letters, digits and dashes survive.
    public static string From(string value) =>
        Separators().Replace(value.ToLowerInvariant().Replace("&", "and").Replace("'", ""), "-").Trim('-');

    [GeneratedRegex(@"[^\p{L}\p{Nd}]+")]
    private static partial Regex Separators();
}
