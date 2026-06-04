namespace Domain.Entities.Setup
{
    public class CutOff : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public bool? Period { get; set; } // False = 1st Period | True = 2nd Period
        public int UploadWindow { get; set; } = 3;
        public bool IsExported { get; set; } = false;

        public ICollection<RecordList>? RecordLists { get; set; } = [];
    }
}
