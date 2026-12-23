namespace Template.WebApp.Accessors;

[DataAccessor]
public sealed partial class AccountAccessor
{
    [ExecuteScalar]
    public partial ValueTask<int> CountAsync();

    [QueryFirstOrDefault]
    public partial ValueTask<AccountEntity?> QueryByIdAsync(long id);

    [QueryFirstOrDefault]
    public partial ValueTask<AccountEntity?> QueryByNormalizedNameAsync(string normalizedName);

    [ExecuteScalar]
    public partial ValueTask<long> InsertAsync(string name, string normalizedName, byte[] password, string role, string securityStamp, DateTime createdAt);

    [Execute]
    public partial ValueTask<int> UpdateAsync(long id, string name, string normalizedName, byte[] password, string role, string securityStamp, int accessFailedCount, DateTime? lockoutEnd);

    [Execute]
    public partial ValueTask<int> DeleteAsync(long id);
}
