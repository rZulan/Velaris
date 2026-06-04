namespace Application.Features.CutOffs.DTOs
{
    public class CreateCutOffDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public bool? Period { get; set; }
        public int UploadWindow { get; set; }
    }
}
