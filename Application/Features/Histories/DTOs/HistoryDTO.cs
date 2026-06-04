namespace Application.Features.Histories.DTOs
{
    public class HistoryDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public required string Action { get; set; }
        public required string EmployeeIdNumber { get; set; }
        public required string EmployeeName { get; set; }
        public required string UserFullName { get; set; }
        public required string Status { get; set; }
        public int RecordId { get; set; }
        public int? DeductionId { get; set; }
    }
}
