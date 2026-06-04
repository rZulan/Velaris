namespace Application.Features.Users.DTOs
{
    public class ChangeUserPasswordDTO
    {
        public int Id { get; set; }
        public string Old_Password { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
