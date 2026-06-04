using Domain.Entities.Setup;
using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Deduction : BaseEntity
    {
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DeductionStatus DeductionStatus { get; set; }
        public int CutOffId { get; set; }
        public required CutOff CutOff { get; set; }
        public int RecordId { get; set; }
        public required Record Record { get; set; }
        public string PendingReason { get; set; } = string.Empty;
        public string PendingRemarks { get; set; } = string.Empty;
    }
}
