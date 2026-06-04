using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using ClosedXML.Excel;

namespace Infrastructure.Exports
{
    public class RecordExporter : IRecordExporter<ExportRecordDTO>
    {
        public byte[] Export(List<ExportRecordDTO> records)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Records");

            var header = worksheet.Range("A1:R1");
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#c5d9f1");
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            header.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            header.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            header.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            header.Style.Border.RightBorder = XLBorderStyleValues.Thin;

            // Headers
            worksheet.Cell(1, 1).Value = "Employee Code";
            worksheet.Cell(1, 2).Value = "Employee Name";
            worksheet.Cell(1, 3).Value = "Pay Element Code";
            worksheet.Cell(1, 4).Value = "Amount";
            worksheet.Cell(1, 5).Value = "Adjustment";
            worksheet.Cell(1, 6).Value = "Remarks";
            worksheet.Cell(1, 7).Value = "Payout No";
            worksheet.Cell(1, 8).Value = "Loan Number";
            worksheet.Cell(1, 9).Value = "Quantity";
            worksheet.Cell(1, 10).Value = "Constant Value";
            worksheet.Cell(1, 11).Value = "Rate Type";
            worksheet.Cell(1, 12).Value = "Posting Pay Element Code";
            worksheet.Cell(1, 13).Value = "Posting Pay Month";
            worksheet.Cell(1, 14).Value = "Posting Pay Year";
            worksheet.Cell(1, 15).Value = "Posting Pay Roll Period Id";
            worksheet.Cell(1, 16).Value = "Date Of Leave";
            worksheet.Cell(1, 17).Value = "Leave Qty";
            worksheet.Cell(1, 18).Value = "Leave Type";

            // Data
            for (int i = 0; i < records.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = records[i].EmployeeCode;
                worksheet.Cell(i + 2, 2).Value = records[i].EmployeeName;
                worksheet.Cell(i + 2, 3).Value = records[i].PayElementCode;
                worksheet.Cell(i + 2, 4).Value = records[i].Amount;
                worksheet.Cell(i + 2, 5).Value = records[i].Adjustment;
                worksheet.Cell(i + 2, 6).Value = records[i].Remarks;
                worksheet.Cell(i + 2, 7).Value = records[i].PayoutNo;
                worksheet.Cell(i + 2, 8).Value = records[i].LoanNumber;
                worksheet.Cell(i + 2, 9).Value = records[i].Quantity;
                worksheet.Cell(i + 2, 10).Value = records[i].ConstantValue;
                worksheet.Cell(i + 2, 11).Value = records[i].RateType;
                worksheet.Cell(i + 2, 12).Value = records[i].PostingPayElementCode;
                worksheet.Cell(i + 2, 13).Value = records[i].PostingPayMonth;
                worksheet.Cell(i + 2, 14).Value = records[i].PostingPayYear;
                worksheet.Cell(i + 2, 15).Value = records[i].PostingPayRollPeriodId;
                worksheet.Cell(i + 2, 16).Value = records[i].DateOfLeave;
                worksheet.Cell(i + 2, 17).Value = records[i].LeaveQty;
                worksheet.Cell(i + 2, 18).Value = records[i].LeaveType;
            }

            var lastRow = records.Count + 1; // +1 for header

            for (int row = 2; row <= lastRow; row++)
            {
                var rowRange = worksheet.Range($"A{row}:R{row}");

                if (row % 2 == 0)
                {
                    // Colored rows
                    rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F2F2F2");
                }
                else
                {
                    // Skipped rows → force white
                    rowRange.Style.Fill.BackgroundColor = XLColor.White;
                }
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
