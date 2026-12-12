using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Email;

internal sealed class ResendOptions
{
    public const string SectionName = "Resend";

    [Required]
    public string ApiToken { get; init; } = string.Empty;

    [Required]
    public string From { get; init; } = string.Empty;
}
