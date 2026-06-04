using Application.Features.Roles.DTOs;

namespace Application.Features.Users.DTOs
{
    public class LoginUserResponseDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string EmployeePrefix { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Suffix { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public IEnumerable<RoleDTO>? Roles { get; set; }
        public string AccessToken { get; set; } = string.Empty;
    }
}
