namespace Application.Common.MiscModels
{
    public class PaginationParams
    {
        public bool UsePagination { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
