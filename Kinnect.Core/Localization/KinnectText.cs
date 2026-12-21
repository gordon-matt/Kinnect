using Localize;
using Microsoft.Extensions.Localization;

namespace Kinnect.Localization;

/// <summary>
/// Looks up catalog text for static labels, service messages, and jobs that cannot take a scoped localizer.
/// A missing key is returned unchanged.
/// </summary>
public static class KinnectText
{
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>Localizes a catalog key for the current UI culture.</summary>
    public static string Text(string key) => Packs[key];

    /// <summary>Localizes a catalog key and fills its placeholders.</summary>
    public static string Format(string key, params object[] arguments) => Packs[key, arguments];
}
