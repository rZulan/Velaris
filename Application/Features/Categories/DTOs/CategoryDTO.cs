using Application.Features.RecordLists.DTOs;

namespace Application.Features.Categories.DTOs
{
    public class CategoryDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public IEnumerable<RecordListDTO> RecordList { get; set; } = [];
    }
}
