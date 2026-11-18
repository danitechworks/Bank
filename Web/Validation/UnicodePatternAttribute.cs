using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Web.Validation;

public sealed class UnicodePatternAttribute(string pattern) : ValidationAttribute, IClientModelValidator
{
    public override bool IsValid(object? value) =>
        value is null || value is string text &&
        (text.Length == 0 || Regex.IsMatch(text, pattern));

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-unicodepattern",
            FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        context.Attributes.TryAdd("data-val-unicodepattern-pattern", pattern);
    }
}
