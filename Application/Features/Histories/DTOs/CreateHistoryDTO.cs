namespace Application.Features.Histories.DTOs
{
    public class CreateHistoryDTO
    {
        public DateTime TimeStamp { get; set; }
        public required string Action { get; set; }
        public required string UserFullName { get; set; }
    }
}
