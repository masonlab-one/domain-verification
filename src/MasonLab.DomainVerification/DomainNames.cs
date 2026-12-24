using System.Globalization;

namespace MasonLab.DomainVerification;

/// <summary>Domain name checks for claims typed by customers.</summary>
public static class DomainNames
{
    private const int MaxLength = 253;
    private const int MaxLabelLength = 63;

    // RFC 2606 and RFC 6761: names reserved for examples, documentation and tests, which nobody can own.
    private static readonly string[] Reserved = ["example.com", "example.net", "example.org", "example", "test", "invalid", "localhost"];

    private static readonly IdnMapping Idn = new() { AllowUnassigned = false, UseStd3AsciiRules = true };

    /// <summary>
    /// Turns typed input into the form to store and compare: trimmed, without a trailing dot, international names in
    /// their ASCII (punycode) form, lower case. False for anything that isn't a host name with at least two labels,
    /// such as an IP address, a URL or a name with spaces.
    /// </summary>
    public static bool TryNormalize(string? input, out string? domain)
    {
        domain = null;
        var name = (input ?? string.Empty).Trim().TrimEnd('.');
        if (name.Length == 0 || name.Length > MaxLength || name.Contains("..", StringComparison.Ordinal))
        {
            return false;
        }

        string ascii;
        try
        {
            ascii = Idn.GetAscii(name).ToLowerInvariant();
        }
        catch (ArgumentException)
        {
            return false;
        }

        var labels = ascii.Split('.');
        if (labels.Length < 2 || ascii.Length > MaxLength || labels.Any(label => !IsLabel(label)) || labels[^1].All(char.IsAsciiDigit))
        {
            return false;
        }

        domain = ascii;
        return true;
    }

    /// <summary>
    /// True for the names reserved for examples and tests (<c>example.com</c>, <c>example.net</c>,
    /// <c>example.org</c>, and anything under <c>.example</c>, <c>.test</c>, <c>.invalid</c> or <c>.localhost</c>),
    /// and their subdomains.
    /// </summary>
    public static bool IsReserved(string? domain)
    {
        var name = (domain ?? string.Empty).Trim().TrimEnd('.').ToLowerInvariant();
        return name.Length > 0 && Reserved.Any(suffix => name == suffix || name.EndsWith("." + suffix, StringComparison.Ordinal));
    }

    private static bool IsLabel(string label) =>
        label.Length is > 0 and <= MaxLabelLength
        && label[0] != '-'
        && label[^1] != '-'
        && label.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');
}
