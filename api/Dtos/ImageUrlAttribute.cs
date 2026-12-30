namespace api.Dtos;

using System.ComponentModel.DataAnnotations;

// An http(s) address or a file under /images/.
public class ImageUrlAttribute : ValidationAttribute
{
    public ImageUrlAttribute() : base("Image URL must be http(s) or a path under /images/.") { }

    public override bool IsValid(object? value) => value switch
    {
        null => true,
        string s when s.StartsWith("/images/", StringComparison.Ordinal) => !s.Contains("..", StringComparison.Ordinal) && !s.Contains('\\'),
        string s => Uri.TryCreate(s, UriKind.Absolute, out var uri) && (uri.Scheme == "http" || uri.Scheme == "https"),
        _ => false
    };
}
