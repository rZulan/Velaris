namespace Application.Features.Employee.DTOs
{
    public class EmployeesMonitoringDTO
    {
        public List<EmployeeMonitoringDTO> Employees { get; set; } = [];
        public int TotalCount { get; set; }
        public int TotalFilteredCount { get; set; }
    }

    public class EmployeeMonitoringDTO
    {
        public required string EmployeeIdNumber { get; set; }
        public required string EmployeeName { get; set; }
        public decimal TotalAdvances { get; set; }
        public decimal TotalDeducted { get; set; }
        public decimal TotalPending { get; set; }
        public List<EmployeeMonitoringRecordsDTO> Records { get; set; } = [];
    }

    public class EmployeeMonitoringRecordsDTO
    {
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ProgressDeducted { get; set; }
        public int ProgressTotal { get; set; }
        public List<string> CutOffNames { get; set; } = [];
    }
}
