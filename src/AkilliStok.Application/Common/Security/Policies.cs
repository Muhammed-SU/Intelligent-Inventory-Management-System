namespace AkilliStok.Application.Common.Security;

public static class Policies
{
    public const string CanManageMasterData = nameof(CanManageMasterData);
    public const string CanManageStock = nameof(CanManageStock);
    public const string CanAdjustStock = nameof(CanAdjustStock);
    public const string CanManageUsers = nameof(CanManageUsers);
}