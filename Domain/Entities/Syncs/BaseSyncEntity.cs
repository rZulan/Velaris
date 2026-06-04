using Domain.Helpers;

namespace Domain.Entities.Syncs
{
    public class BaseSyncEntity
    {
        public int Id { get; set; }
        public DateTime SyncedAt { get; set; } = TimeHelper.NowGmt8;
    }
}
