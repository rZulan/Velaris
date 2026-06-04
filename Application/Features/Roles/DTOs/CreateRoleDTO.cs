namespace Application.Features.Roles.DTOs
{
    public class CreateRoleDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public ICollection<int> PermissionIds { get; set; } = [];
    }
}
