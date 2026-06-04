namespace Application.Features.Records.DTOs
{
    public class CreateRecordDTO
    {
        public string Name { get; set; } = string.Empty;
        public string IDNumber { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public string PayGroup { get; set; } = string.Empty;
        public decimal Adjustment { get; set; } = 0;

        public int? UserId { get; set; }
    }
}
