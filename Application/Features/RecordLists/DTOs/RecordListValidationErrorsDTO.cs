using Application.Features.Records.DTOs;

public class RecordListValidationErrorsDTO
{
    public ValidationErrorGroup Missing { get; set; } = new();
    public ValidationErrorGroup InvalidIdFormat { get; set; } = new();
    public ValidationErrorGroup InvalidAmountFormat { get; set; } = new();
    public ValidationErrorGroup InvalidDateFormat { get; set; } = new();
    public ValidationErrorGroup EmployeeNotFound { get; set; } = new();
    public ValidationErrorGroup InvalidName { get; set; } = new();

    public bool HasErrors =>
        Missing.Records.Count != 0 ||
        InvalidIdFormat.Records.Count != 0 ||
        InvalidAmountFormat.Records.Count != 0 ||
        InvalidDateFormat.Records.Count != 0 ||
        EmployeeNotFound.Records.Count != 0 ||
        InvalidName.Records.Count != 0;
}

public class ValidationErrorGroup
{
    public string? Message { get; set; }
    public List<CreateRecordDTO> Records { get; set; } = [];
}
