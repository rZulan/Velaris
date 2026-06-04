using Domain.Enums;

namespace Application.Features.Deductions.DTOs
{
    public class DeductionDTO
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DeductionStatus DeductionStatus { get; set; }
        public int CutOffId { get; set; }
        public string PendingReason { get; set; } = string.Empty;
        public string PendingRemarks { get; set; } = string.Empty;
        public string RecordEmployeeName { get; set; } = string.Empty;
        public string RecordEmployeeInfo { get; set; } = string.Empty;
        public string RecordPayGroup { get; set; } = string.Empty;
        public string RecordPayElementCode { get; set; } = string.Empty;
        public decimal RecordAdjustment { get; set; } = 0;
        public string RecordRemarks { get; set; } = string.Empty;
        public string RecordCutOffOrigin { get; set; } = string.Empty;
        public bool IsExported { get; set; }
        public bool IsActive { get; set; }
    }
}
