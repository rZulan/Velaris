namespace Application.Common.Validations
{
    public class ResultResponse
    {
        public bool IsSuccess { get; init; }
        public string? Error { get; init; }
        public string? Message { get; init; }
        public object? Data { get; init; }
    }
}
