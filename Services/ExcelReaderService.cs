using IdCardGenerator.Models;
using OfficeOpenXml;

public class ExcelReaderService
{
    public List<IdCardModel> ReadExcel(IFormFile file)
    {
        var list = new List<IdCardModel>();

        using var stream = new MemoryStream();
        file.CopyTo(stream);

        using var package = new ExcelPackage(stream);
        var worksheet = package.Workbook.Worksheets[0];

        for (int row = 2; row <= worksheet.Dimension.Rows; row++)
        {
            list.Add(new IdCardModel
            {
                Name = worksheet.Cells[row, 1].Text,
                EmployeeId = worksheet.Cells[row, 2].Text,
                Department = worksheet.Cells[row, 3].Text,
                PhotoUrl = worksheet.Cells[row, 4].Text
            });
        }

        return list;
    }
}
