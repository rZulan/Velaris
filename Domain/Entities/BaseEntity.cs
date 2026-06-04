using Domain.Helpers;

namespace Domain.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime DateCreated { get; set; } = TimeHelper.NowGmt8;
        public DateTime? DateModified { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? DateArchived { get; set; }
    }
}
