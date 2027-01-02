#pragma warning disable CA1716
namespace Template.WebApp.Host.Areas.Default.Models;
#pragma warning restore CA1716

using Template.WebApp.Host.Application.Identity;

public sealed class AccountLoginForm
{
    [Required]
    public string Name { get; set; } = default!;

    public string? Password { get; set; }

    public bool RememberMe { get; set; }

    public PasskeyInputModel? Passkey { get; set; }
}
