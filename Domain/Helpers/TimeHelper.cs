namespace Domain.Helpers
{
    public static class TimeHelper
    {
        //public static DateTime NowGmt8 => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time"));
        public static DateTime NowGmt8 => DateTime.Now;
    }
}
