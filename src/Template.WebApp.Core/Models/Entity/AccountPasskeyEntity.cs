namespace Template.WebApp.Models.Entity;

public sealed class AccountPasskeyEntity
{
#pragma warning disable CA1819
    public byte[] CredentialId { get; set; } = default!;
#pragma warning restore CA1819

    public long AccountId { get; set; }

    public string Data { get; set; } = default!;
}
