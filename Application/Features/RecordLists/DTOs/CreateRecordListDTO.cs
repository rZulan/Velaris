using Application.Features.Records.DTOs;

namespace Application.Features.RecordLists.DTOs
{
    public class CreateRecordListDTO
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public ICollection<CreateRecordDTO>? Records { get; set; } = [];
    }
}
