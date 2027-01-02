namespace Template.WebApp.Host.Areas.Default.Models;

using Smart.ComponentModel.DataAnnotations;

[AnyRequired(nameof(Phone), nameof(Mail))]
public sealed class ValidationSampleForm
{
    [Ms932MaxLength(20)]
    [FullWidth]
    public string? Name { get; set; }

    [RegularExpression("[A-Z0-9]*", ErrorMessage = "UpperAlphanumeric_Error")]
    public string? Code { get; set; }

    [RegularExpression("[0-9-]*", ErrorMessage = "NumericHyphen_Error")]
    public string? Phone { get; set; }

    [EmailAddress]
    public string? Mail { get; set; }

    public bool UsePeriod { get; set; }

    [RequiredWhen(nameof(UsePeriod))]
    public DateOnly? From { get; set; }

    [RequiredWhen(nameof(UsePeriod))]
    [CompareTo(CompareToOperation.GreaterThanOrEqual, nameof(From))]
    public DateOnly? To { get; set; }
}
