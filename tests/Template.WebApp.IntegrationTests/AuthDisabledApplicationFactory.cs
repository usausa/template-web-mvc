namespace Template.WebApp;

public sealed class AuthDisabledApplicationFactory : TestApplicationFactory
{
    protected override bool AuthEnabled => false;
}
