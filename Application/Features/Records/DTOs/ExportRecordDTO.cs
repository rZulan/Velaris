namespace Application.Features.Records.DTOs
{
    public class ExportRecordDTO
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string PayElementCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Adjustment { get; set; }
        public string Remarks { get; set; } = string.Empty;
        // NO NEED v v v
        public string PayoutNo { get; set; } = string.Empty;
        public string LoanNumber { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string ConstantValue { get; set; } = string.Empty;
        public string RateType { get; set; } = string.Empty;
        public string PostingPayElementCode { get; set; } = string.Empty;
        public string PostingPayMonth { get; set; } = string.Empty;
        public string PostingPayYear { get; set; } = string.Empty;
        public string PostingPayRollPeriodId { get; set; } = string.Empty;
        public string DateOfLeave { get; set; } = string.Empty;
        public string LeaveQty { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
    }
}
