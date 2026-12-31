using ClosedXML.Excel;
using DataQualityEngine.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace DataQualityEngine.Controllers
{
    public class ExportController : Controller
    {
        private readonly DataQualityDbContext _context;

        public ExportController(DataQualityDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Csv(int id)
        {
            var batch = await _context.QualityBatches
                .AsNoTracking()
                .Include(b => b.Results)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
                return NotFound();

            StringBuilder csv = new StringBuilder();

            csv.AppendLine(
                "Batch ID,Row,Supplier Code,Invoice Number,Status,Validation Errors");

            foreach (var result in batch.Results.OrderBy(r => r.RowNumber))
            {
                string status = result.IsValid ? "Passed" : "Failed";

                string[] values =
                {
                    batch.Id.ToString(),
                    result.RowNumber.ToString(),
                    result.SupplierCode ?? "",
                    result.InvoiceNumber ?? "",
                    status,
                    result.ErrorsJson ?? ""
                };

                csv.AppendLine(string.Join(",", values.Select(EscapeCsv)));
            }

            byte[] bytes = new UTF8Encoding(true).GetBytes(csv.ToString());

            return File(
                bytes,
                "text/csv",
                $"ValidationBatch_{id}.csv");
        }

        [HttpGet]
        public async Task<IActionResult> Excel(int id)
        {
            var batch = await _context.QualityBatches
                .AsNoTracking()
                .Include(b => b.Results)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
                return NotFound();

            using XLWorkbook workbook = new XLWorkbook();

            IXLWorksheet sheet = workbook.Worksheets.Add("Validation Results");

            string[] headings =
            {
                "Batch ID",
                "Row",
                "Supplier Code",
                "Invoice Number",
                "Status",
                "Validation Errors"
            };

            for (int column = 0; column < headings.Length; column++)
            {
                sheet.Cell(1, column + 1).Value = headings[column];
            }

            int row = 2;

            foreach (var result in batch.Results.OrderBy(r => r.RowNumber))
            {
                sheet.Cell(row, 1).Value = batch.Id;
                sheet.Cell(row, 2).Value = result.RowNumber;
                sheet.Cell(row, 3).Value = result.SupplierCode ?? "";
                sheet.Cell(row, 4).Value = result.InvoiceNumber ?? "";
                sheet.Cell(row, 5).Value =
                    result.IsValid ? "Passed" : "Failed";
                sheet.Cell(row, 6).Value = result.ErrorsJson ?? "";

                sheet.Cell(row, 5).Style.Font.FontColor =
                    result.IsValid ? XLColor.Green : XLColor.Red;

                row++;
            }

            IXLRange header = sheet.Range(1, 1, 1, headings.Length);

            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F172A");
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Font.Bold = true;

            sheet.Columns().AdjustToContents();
            sheet.Column(6).Width = 65;
            sheet.Column(6).Style.Alignment.WrapText = true;
            sheet.SheetView.FreezeRows(1);

            using MemoryStream stream = new MemoryStream();

            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"ValidationBatch_{id}.xlsx");
        }

        private static string EscapeCsv(string value)
        {
            // Prevent spreadsheet applications interpreting values as formulas.
            if (value.Length > 0 &&
                (value[0] == '=' || value[0] == '+' ||
                 value[0] == '-' || value[0] == '@' ||
                 value[0] == '\t' || value[0] == '\r'))
            {
                value = "'" + value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}