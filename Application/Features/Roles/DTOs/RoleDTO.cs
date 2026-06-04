using Application.Features.Permissions.DTOs;

namespace Application.Features.Roles.DTOs
{
    public class RoleDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public IEnumerable<PermissionDTO>? Permissions { get; set; }
    }
}
