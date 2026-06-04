using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using Application.Features.Records.DTOs;
using Domain.Entities;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.RecordLists.Commands
{
    public class PersonName
    {
        public string LastName { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }
    }

    public static class NameTokenizer
    {
        private static readonly HashSet<string> KnownSuffixes =
            new(StringComparer.OrdinalIgnoreCase)
            { "Jr", "Sr", "II", "III", "IV", "V" };

        public static PersonName Tokenize(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return new PersonName();

            var result = new PersonName();

            var parts = fullName.Split(',', StringSplitOptions.TrimEntries);

            if (parts.Length != 2)
                return result;

            // ===== LEFT SIDE (Last Name + Optional Suffix)
            var leftTokens = parts[0]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (leftTokens.Length > 1)
            {
                var originalSuffix = leftTokens[^1];
                var possibleSuffix = leftTokens[^1].TrimEnd('.');

                if (KnownSuffixes.Contains(possibleSuffix))
                {
                    result.Suffix = originalSuffix;
                    result.LastName = string.Join(" ", leftTokens.Take(leftTokens.Length - 1));
                }
                else
                {
                    result.LastName = parts[0];
                }
            }
            else
            {
                result.LastName = parts[0];
            }

            // ===== RIGHT SIDE (FirstName  MiddleName)
            var rightSide = parts[1];

            // Split by EXACTLY two spaces
            var nameParts = rightSide.Split("  ", StringSplitOptions.None);

            if (nameParts.Length == 2)
            {
                result.FirstName = nameParts[0].Trim();
                result.MiddleName = nameParts[1].Trim();
            }
            else
            {
                // fallback: no double space found
                result.FirstName = rightSide.Trim();
            }

            return result;
        }
    }

    public record CreateRecordListCommand(int CategoryId, int ConsolidatorId, CreateRecordListDTO CreateRecordListDTO, bool IsReupload, bool IsDummy) : IRequest<Result<object>>;
    public class CreateRecordListCommandHandler : IRequestHandler<CreateRecordListCommand, Result<object>>
    {
        private readonly IRecordListRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICutOffRepository _cutOffRepository;
        private readonly ISedarApiRepository _sedarApiRepository;
        private readonly IUserRepository _userRepository;

        public CreateRecordListCommandHandler(IRecordListRepository repository, ICategoryRepository categoryRepository, ICutOffRepository cutOffRepository, ISedarApiRepository sedarApiRepository, IUserRepository userRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _cutOffRepository = cutOffRepository;
            _sedarApiRepository = sedarApiRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<object>> Handle(CreateRecordListCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
            var consolidator = await _userRepository.GetByIdAsync(request.ConsolidatorId, false);

            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = now.Day > 15;

            if (Period == true)
            {
                Period = false;
            }
            else
            {
                Period = true;
                Month--;

                if (Month == 0)
                {
                    Month = 12;
                    Year--;
                }
            }

            var cutOff = await _cutOffRepository.GetByDateAsync(Year, Month, Period);

            if (cutOff == null)
            {
                return Result<object>.Failure($"Cut-Off for {System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Month)} - {(Period ? "Second" : "First")} Period does not exist.", HttpStatusCode.NotFound);
            }

            if (cutOff.IsExported)
            {
                return Result<object>.Failure("Upload Failed. Deductions for the current cut-off has already been exported.");
            }

            if (category == null)
            {
                return Result<object>.Failure($"Category with Id {request.CategoryId} does not exist.", HttpStatusCode.NotFound);
            }

            if (consolidator == null)
            {
                return Result<object>.Failure($"Consolidator with User Id {request.ConsolidatorId} does not exist.", HttpStatusCode.NotFound);
            }

            var latestRecordList = await _repository.GetLatestByCategoryIdAndCutOff(request.CategoryId, cutOff);

            if (latestRecordList != null && latestRecordList.Records.Any(r => r.IsActive && r.Deductions.Any(d => d.IsActive)))
            {
                return Result<object>.Failure("A file for this category has already been uploaded for the current cut-off period.");
            }

            if (latestRecordList != null && request.IsReupload == false)
            {
                return Result<object>.Failure("A pending file for this category has already been uploaded for the current cut-off period.");
            }

            if (request.IsReupload && latestRecordList == null)
            {
                return Result<object>.Failure("No existing file to re-upload for this category in the current cut-off period.");
            }

            var errorRecordList = new RecordListDTO
            {
                ValidationErrors = new RecordListValidationErrorsDTO()
            };

            foreach (var record in request.CreateRecordListDTO.Records ?? Enumerable.Empty<CreateRecordDTO>())
            {
                if (string.IsNullOrEmpty(record.Name) || string.IsNullOrEmpty(record.IDNumber) || string.IsNullOrEmpty(record.Amount))
                {
                    errorRecordList.ValidationErrors.Missing.Message = "Required fields are missing.";
                    errorRecordList.ValidationErrors.Missing.Records.Add(record);
                }

                var employeeInfo = record.IDNumber.Split('-');
                var amount = new decimal();
                var dateTime = new DateTime();
                var employeePrefix = "";
                var employeeId = "";

                if (employeeInfo.Length == 2)
                {
                    employeePrefix = employeeInfo[0];
                    employeeId = employeeInfo[1];
                }

                if (string.IsNullOrEmpty(employeePrefix) || string.IsNullOrEmpty(employeeId))
                {
                    errorRecordList.ValidationErrors.InvalidIdFormat.Message = "Employee ID format is invalid.";
                    errorRecordList.ValidationErrors.InvalidIdFormat.Records.Add(record);
                }

                if (!decimal.TryParse(record.Amount, out amount))
                {
                    errorRecordList.ValidationErrors.InvalidAmountFormat.Message = "Amount format is invalid.";
                    errorRecordList.ValidationErrors.InvalidAmountFormat.Records.Add(record);
                }

                if (!DateTime.TryParse(record.Date, out dateTime))
                {
                    errorRecordList.ValidationErrors.InvalidDateFormat.Message = "Date format is invalid.";
                    errorRecordList.ValidationErrors.InvalidDateFormat.Records.Add(record);
                }

                var parsed = NameTokenizer.Tokenize(record.Name);

                var sedarEmployeeResult = await _sedarApiRepository.GetByEmployeeIdAsync(employeePrefix, employeeId);

                if (sedarEmployeeResult == null)
                {
                    errorRecordList.ValidationErrors.EmployeeNotFound.Message = "Employee not found in Sedar.";
                    errorRecordList.ValidationErrors.EmployeeNotFound.Records.Add(record);
                }
                else
                {
                    bool firstNameMismatch = !string.Equals(
                        sedarEmployeeResult.FirstName,
                        parsed.FirstName,
                        StringComparison.OrdinalIgnoreCase);

                    bool lastNameMismatch = !string.Equals(
                        sedarEmployeeResult.LastName,
                        parsed.LastName,
                        StringComparison.OrdinalIgnoreCase);

                    bool middleNameMismatch =
                        sedarEmployeeResult.MiddleName != null &&
                        parsed.MiddleName != null &&
                        !string.Equals(
                            sedarEmployeeResult.MiddleName,
                            parsed.MiddleName,
                            StringComparison.OrdinalIgnoreCase);

                    bool suffixMismatch =
                        sedarEmployeeResult.Suffix.TrimEnd('.') != null &&
                        parsed.Suffix != null &&
                        !string.Equals(
                            sedarEmployeeResult.Suffix,
                            parsed.Suffix,
                            StringComparison.OrdinalIgnoreCase);

                    if (firstNameMismatch || lastNameMismatch || middleNameMismatch || suffixMismatch)
                    {
                        errorRecordList.ValidationErrors.InvalidName.Message =
                            "Employee's name doesn't match our records!";

                        errorRecordList.ValidationErrors.InvalidName.Records.Add(record);
                    }

                    record.PayGroup = sedarEmployeeResult.PayGroup;
                    record.Adjustment = 0;
                }

                var userEmployeeResult = await _userRepository.GetByEmployeeIdAsync(employeePrefix, employeeId, false);

                if (userEmployeeResult != null)
                {
                    record.UserId = userEmployeeResult.Id;
                }
                else
                {
                    record.UserId = null;
                }
            }

            if (errorRecordList.ValidationErrors.HasErrors)
            {
                return Result<object>.FailureX(errorRecordList.ValidationErrors, "There are some validation errors", HttpStatusCode.BadRequest);
            }

            var recordList = new RecordList
            {
                FileName = request.CreateRecordListDTO.FileName,
                DateUploaded = TimeHelper.NowGmt8,
                CategoryId = category.Id,
                Category = null!,
                CutOffId = cutOff.Id,
                CutOff = null!,
                ConsolidatorId = consolidator.Id,
                Consolidator = null!,
                IsDummy = request.IsDummy,
                Records = request.CreateRecordListDTO.Records != null
                    ? [.. request.CreateRecordListDTO.Records.Select(r => new Record
                    {
                        Name = r.Name,
                        IDNumber = r.IDNumber,
                        Date = DateTime.Parse(r.Date),
                        StoreName = r.StoreName,
                        Remarks = r.Remarks,
                        Amount = decimal.Parse(r.Amount),
                        Category = r.Category,
                        RecordList = null!,
                        PayGroup = r.PayGroup,
                        Adjustment = r.Adjustment,
                        UserId = r.UserId
                    })]
                    : []
            };

            if (request.IsReupload && latestRecordList != null)
            {
                latestRecordList.IsActive = false;
                recordList.LastUpload = latestRecordList.DateUploaded;

                await _repository.UpdateAsync(latestRecordList);
            }

            await _repository.AddAsync(recordList);

            return Result<object>.Success(recordList.Id, "File created successfully.");
        }
    }
}
