namespace Application.Features.PendingAccounts.DTOs
{
    public class CreatePendingAccountDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Id_Prefix { get; set; } = string.Empty;
        public string Id_No { get; set; } = string.Empty;
        public string First_Name { get; set; } = string.Empty;
        public string? Middle_Name { get; set; } = string.Empty;
        public string Last_Name { get; set; } = string.Empty;
        public string? Suffix { get; set; } = string.Empty;
    }
}
