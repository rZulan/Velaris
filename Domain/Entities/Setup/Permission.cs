namespace Domain.Entities.Setup
{
    public class Permission : BaseSetupEntity
    {
        public string Module { get; set; } = string.Empty;
        public ICollection<RolePermission>? RolePermissions { get; set; } = [];
    }
}
