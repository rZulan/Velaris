namespace Application.Features.RecordLists.DTOs
{
    public class RecordListHistoryDTO
    {
        public required string CategoryName { get; set; }
        public required int RecordsCount { get; set; }
        public required DateTime? DateUploaded { get; set; }
        public required int? RecordListId { get; set; }
        public required bool? IsDummy { get; set; }
    }
}
