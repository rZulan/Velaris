namespace Domain.Entities.Setup
{
    public class Category : BaseSetupEntity
    {
        public ICollection<RecordList>? RecordLists { get; set; } = [];
    }
}
