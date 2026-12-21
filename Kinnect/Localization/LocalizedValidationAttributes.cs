using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Localize;

namespace Kinnect.Localization;

/// <summary>A required rule whose message comes from the string catalog.</summary>
public sealed class LocalizedRequiredAttribute : RequiredAttribute
{
    /// <summary>Creates the rule. <paramref name="errorKey"/> uses {0} for the field name.</summary>
    /// <param name="errorKey">The catalog key.</param>
    public LocalizedRequiredAttribute(string errorKey) => ErrorKey = errorKey;

    /// <summary>The catalog key for the message.</summary>
    public string ErrorKey { get; }

    /// <inheritdoc />
    public override string FormatErrorMessage(string name)
    {
        string template = LocalizeRuntime.GetString(ErrorKey);
        return string.Equals(template, ErrorKey, StringComparison.Ordinal)
            ? template
            : string.Format(CultureInfo.CurrentUICulture, template, name);
    }
}

/// <summary>An email rule whose message comes from the string catalog.</summary>
public sealed class LocalizedEmailAddressAttribute : ValidationAttribute
{
    /// <summary>Creates the rule. <paramref name="errorKey"/> uses {0} for the field name.</summary>
    /// <param name="errorKey">The catalog key.</param>
    public LocalizedEmailAddressAttribute(string errorKey) => ErrorKey = errorKey;

    /// <summary>The catalog key for the message.</summary>
    public string ErrorKey { get; }

    /// <inheritdoc />
    public override bool IsValid(object? value) =>
        value is null || (value is string text && (text.Length == 0 || new EmailAddressAttribute().IsValid(text)));

    /// <inheritdoc />
    public override string FormatErrorMessage(string name)
    {
        string template = LocalizeRuntime.GetString(ErrorKey);
        return string.Equals(template, ErrorKey, StringComparison.Ordinal)
            ? template
            : string.Format(CultureInfo.CurrentUICulture, template, name);
    }
}

/// <summary>A string-length rule whose message comes from the string catalog.</summary>
public sealed class LocalizedStringLengthAttribute : StringLengthAttribute
{
    /// <summary>Creates the rule. <paramref name="errorKey"/> uses {0} for the field, {1} for the maximum, and {2} for the minimum.</summary>
    /// <param name="maximumLength">The longest allowed value.</param>
    /// <param name="errorKey">The catalog key.</param>
    public LocalizedStringLengthAttribute(int maximumLength, string errorKey)
        : base(maximumLength)
    {
        ErrorKey = errorKey;
    }

    /// <summary>The catalog key for the message.</summary>
    public string ErrorKey { get; }

    /// <inheritdoc />
    public override string FormatErrorMessage(string name)
    {
        string template = LocalizeRuntime.GetString(ErrorKey);
        if (string.Equals(template, ErrorKey, StringComparison.Ordinal))
        {
            return template;
        }

        return string.Format(CultureInfo.CurrentUICulture, template, name, MaximumLength, MinimumLength);
    }
}

/// <summary>A compare rule whose message comes from the string catalog.</summary>
public sealed class LocalizedCompareAttribute : CompareAttribute
{
    /// <summary>Creates the rule.</summary>
    /// <param name="otherProperty">The property that must match.</param>
    /// <param name="errorKey">The catalog key.</param>
    public LocalizedCompareAttribute(string otherProperty, string errorKey)
        : base(otherProperty)
    {
        ErrorKey = errorKey;
    }

    /// <summary>The catalog key for the message.</summary>
    public string ErrorKey { get; }

    /// <inheritdoc />
    public override string FormatErrorMessage(string name) => LocalizeRuntime.GetString(ErrorKey);
}
