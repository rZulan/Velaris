namespace Domain.Entities.Setup
{
    public class BaseSetupEntity : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
