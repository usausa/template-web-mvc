namespace Template.WebApp.Host.Application.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

public sealed class AccountClaimsPrincipalFactory : IUserClaimsPrincipalFactory<AccountEntity>
{
    private readonly IdentityOptions options;

    public AccountClaimsPrincipalFactory(IOptions<IdentityOptions> options)
    {
        this.options = options.Value;
    }

    public Task<ClaimsPrincipal> CreateAsync(AccountEntity user)
    {
        var identity = new ClaimsIdentity(
            IdentityConstants.ApplicationScheme,
            options.ClaimsIdentity.UserNameClaimType,
            options.ClaimsIdentity.RoleClaimType);

        identity.AddClaim(new Claim(options.ClaimsIdentity.UserIdClaimType, user.Id.ToString(CultureInfo.InvariantCulture)));
        identity.AddClaim(new Claim(options.ClaimsIdentity.UserNameClaimType, user.Name));
        identity.AddClaim(new Claim(options.ClaimsIdentity.SecurityStampClaimType, user.SecurityStamp));

        identity.AddClaim(new Claim(options.ClaimsIdentity.RoleClaimType, user.Role));

        return Task.FromResult(new ClaimsPrincipal(identity));
    }
}
