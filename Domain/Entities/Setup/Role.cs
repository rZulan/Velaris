
namespace Domain.Entities.Setup
{
    public class Role : BaseSetupEntity
    {
        public ICollection<UserRole>? UserRoles { get; set; } = [];
        public ICollection<RolePermission>? RolePermissions { get; set; } = [];
    }
}
