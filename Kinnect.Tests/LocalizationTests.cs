using System.Reflection;
using Localize;

namespace Kinnect.Tests;

/// <summary>Every shipped language pack covers the same keys, placeholders, and a real regional difference.</summary>
public class LocalizationTests
{
    private static readonly string[] Cultures =
    [
        "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
        "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
    ];

    public static IEnumerable<object[]> Assemblies() =>
    [
        [typeof(Kinnect.Localization.KinnectCoreStrings).Assembly],
        [typeof(Kinnect.Models.Localization.KinnectModelStrings).Assembly],
        [typeof(Kinnect.Services.Localization.KinnectServicesStrings).Assembly],
        [typeof(Kinnect.Localization.KinnectStrings).Assembly],
    ];

    [Theory]
    [MemberData(nameof(Assemblies))]
    public void Culture_packs_match_the_invariant_pack(Assembly assembly)
    {
        var packs = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(ILanguagePack).IsAssignableFrom(type))
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        var invariant = packs.Single(pack => pack.CultureCode is null);
        var cultures = packs.Where(pack => pack.CultureCode is not null).Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal);
        Assert.Equal(Cultures.OrderBy(culture => culture, StringComparer.Ordinal), cultures);

        foreach (string key in CatalogKeys(assembly))
        {
            Assert.True(invariant.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }

        foreach (var pack in packs.Where(pack => pack.CultureCode is not null))
        {
            Assert.Equal(invariant.LocalizedStrings.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant.LocalizedStrings)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{2}", StringComparison.Ordinal), value.Contains("{2}", StringComparison.Ordinal));
            }
        }

        Assert.NotEqual(Text(packs, "de-DE"), Text(packs, "de-AT"));
        Assert.NotEqual(Text(packs, "fr-FR"), Text(packs, "fr-CA"));
        Assert.NotEqual(Text(packs, "es-ES"), Text(packs, "es-MX"));
        Assert.NotEqual(Text(packs, "pt-BR"), Text(packs, "pt-PT"));
        Assert.NotEqual(Text(packs, "zh-Hans"), Text(packs, "zh-Hant"));
    }

    private static string Text(ILanguagePack[] packs, string culture) =>
        string.Join("\n", packs.Single(pack => pack.CultureCode == culture).LocalizedStrings.OrderBy(pair => pair.Key).Select(pair => pair.Value));

    private static IEnumerable<string> CatalogKeys(Assembly assembly) =>
        assembly.GetTypes()
            .Where(type => type.Name.Contains("Strings", StringComparison.Ordinal) || type.Name.Contains("LocalizableStrings", StringComparison.Ordinal))
            .SelectMany(CatalogFields);

    private static IEnumerable<string> CatalogFields(Type type)
    {
        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.IsLiteral && field.FieldType == typeof(string) && field.GetRawConstantValue() is string key && key.Contains('/') && !key.EndsWith('/'))
            {
                yield return key;
            }
        }

        foreach (var nested in type.GetNestedTypes(BindingFlags.Public))
        {
            foreach (string key in CatalogFields(nested))
            {
                yield return key;
            }
        }
    }
}
