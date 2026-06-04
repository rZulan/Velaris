using Application.Features.Records.DTOs;

namespace Application.Features.RecordLists.DTOs
{
    public class RecordListDTO
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int CutOffId { get; set; }
        public string CutOffName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime DateUploaded { get; set; }
        public bool IsUploaded { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
        public DateTime? LastUpload { get; set; }

        public bool IsActive { get; set; }
        public IEnumerable<RecordDTO> Records { get; set; } = [];

        public RecordListValidationErrorsDTO? ValidationErrors { get; set; }
    }
}
