namespace Domain.Entities
{
    public class History : BaseEntity
    {
        public DateTime Timestamp { get; set; }
        public required string Action { get; set; }
        public required string EmployeeIdNumber { get; set; }
        public required string EmployeeName { get; set; }
        public required string UserFullName { get; set; }
        public required string Status { get; set; }

        public int? DeductionId { get; set; }
        public Deduction? Deduction { get; set; }

        public int RecordId { get; set; }
        public required Record Record { get; set; }
    }
}
