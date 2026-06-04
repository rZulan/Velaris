namespace Application.Features.Records.DTOs
{
    public class RecordDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string IDNumber { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public int RecordListId { get; set; }
        public int? UserId { get; set; }
        public bool IsActive { get; set; }
        public string PayGroup { get; set; } = string.Empty;
        public decimal Adjustment { get; set; } = 0;
    }
}
