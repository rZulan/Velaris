using System.Text.Json.Serialization;

namespace Application.Features.SedarSync.DTOs
{
    public class SedarDTO
    {
        public string Message { get; set; } = string.Empty;
        public List<EmployeeResult>? Result { get; set; }
    }

    public class EmployeeResult
    {
        public int Id { get; set; }

        [JsonPropertyName("general_information")]
        public GeneralInformation? GeneralInformation { get; set; }

        public Position? Position { get; set; }
    }

    public class GeneralInformation
    {
        [JsonPropertyName("prefix")]
        public string Prefix { get; set; } = string.Empty;

        [JsonPropertyName("id_number")]
        public string IdNumber { get; set; } = string.Empty;

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("middle_name")]
        public string MiddleName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;

        [JsonPropertyName("suffix")]
        public string Suffix { get; set; } = string.Empty;
    }

    public class Position
    {
        [JsonPropertyName("position_title")]
        public string PositionTitle { get; set; } = string.Empty;

        [JsonPropertyName("job_band")]
        public string JobBand { get; set; } = string.Empty;

        [JsonPropertyName("charging")]
        public Charging? Charging { get; set; }
    }

    public class Charging
    {
        [JsonPropertyName("department_name")]
        public string DepartmentName { get; set; } = string.Empty;

        [JsonPropertyName("company_name")]
        public string CompanyName { get; set; } = string.Empty;
    }

    public class EmployeeFlattenDTO
    {
        public string EmployeePrefix { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string PayGroup { get; set; } = string.Empty;
    }
}
