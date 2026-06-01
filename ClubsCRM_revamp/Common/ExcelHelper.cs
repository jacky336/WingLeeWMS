using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Common
{
    public class ExcelHelper
    {
        public FileResult ExportToExcel()
        {
         
            // Create a new workbook and worksheet
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            // Add data to the worksheet
            // Example: Adding a simple table with two columns
            var data = new[]
            {
            new { Name = "John Doe", Age = 30 },
            new { Name = "Jane Smith", Age = 25 }
        };

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Name");
            headerRow.CreateCell(1).SetCellValue("Age");

            foreach (var item in data)
            {
                IRow dataRow = worksheet.CreateRow(rowIndex++);
                dataRow.CreateCell(0).SetCellValue(item.Name);
                dataRow.CreateCell(1).SetCellValue(item.Age.ToString());
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            stream.Position = 0;

            return new FileStreamResult(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "export.xlsx"
            };
        }
    }
}