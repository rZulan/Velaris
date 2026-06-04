namespace Application.Features.Categories.DTOs
{
    public class ATOEMonitoringDTO
    {
        public List<CategoriesATOEMonitoringDTO> Categories { get; set; } = [];
    }

    public class CategoriesATOEMonitoringDTO
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public List<ConsolidatorStatusDTO> Consolidators { get; set; } = [];
    }

    public class ConsolidatorStatusDTO
    {
        public required string ConsolidatorName { get; set; }
        public List<MonthlyStatusDTO> MonthlyStatus { get; set; } = [];
    }

    public class MonthlyStatusDTO
    {
        public int Month { get; set; }
        public bool Period { get; set; }
        public bool? Status { get; set; }
        public bool? IsDummy { get; set; }
    }
}
