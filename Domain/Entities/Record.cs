using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Record : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string IDNumber { get; set; } = string.Empty;
        public string PayGroup { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Adjustment { get; set; }
        public DateTime? Date { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;

        public int RecordListId { get; set; }
        public required RecordList RecordList { get; set; }

        public List<Deduction> Deductions { get; set; } = [];

        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
