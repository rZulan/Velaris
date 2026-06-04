using Domain.Entities.Setup;

namespace Domain.Entities
{
    public class RecordList : BaseEntity
    {
        public string FileName { get; set; } = string.Empty;
        public DateTime DateUploaded { get; set; }
        public int CategoryId { get; set; }
        public required Category Category { get; set; }
        public int CutOffId { get; set; }
        public required CutOff CutOff { get; set; }
        public DateTime? LastUpload { get; set; }
        public bool IsDummy { get; set; }

        public int ConsolidatorId { get; set; }
        public required User Consolidator { get; set; }

        public ICollection<Record> Records { get; set; } = [];
    }
}
