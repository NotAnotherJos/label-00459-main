using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using Label00459.Models;

namespace Label00459.Services;

/// <summary>
/// Excel 导出服务
/// </summary>
public class ExcelExporter : IDisposable
{
    private readonly ExcelPackage _package;

    public ExcelExporter()
    {
        _package = new ExcelPackage();
    }

    /// <summary>
    /// 添加一个工作表并写入数据
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="dataList">数据列表</param>
    public void AddSheet(string sheetName, List<DataModel> dataList)
    {
        Console.WriteLine($"[Excel] 创建工作表: {sheetName}");

        // 创建工作表
        var worksheet = _package.Workbook.Worksheets.Add(sheetName);

        // 写入表头
        WriteHeaders(worksheet);

        // 写入数据
        WriteData(worksheet, dataList);

        // 设置样式
        ApplyStyles(worksheet, dataList.Count);

        // 自动调整列宽
        worksheet.Cells.AutoFitColumns();

        Console.WriteLine($"[Excel] 工作表 {sheetName} 写入完成，共 {dataList.Count} 行数据");
    }

    /// <summary>
    /// 写入表头
    /// </summary>
    private void WriteHeaders(ExcelWorksheet worksheet)
    {
        var headers = ColumnMapping.Headers.Values.ToList();
        
        for (int i = 0; i < headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
        }
    }

    /// <summary>
    /// 写入数据
    /// </summary>
    private void WriteData(ExcelWorksheet worksheet, List<DataModel> dataList)
    {
        for (int row = 0; row < dataList.Count; row++)
        {
            var data = dataList[row];
            var excelRow = row + 2; // Excel 行号从1开始，第1行是表头

            worksheet.Cells[excelRow, 1].Value = data.Code ?? "";
            worksheet.Cells[excelRow, 2].Value = data.Name ?? "";
            worksheet.Cells[excelRow, 3].Value = data.ProMaterCode ?? "";
            worksheet.Cells[excelRow, 4].Value = data.ProCode ?? "";
            worksheet.Cells[excelRow, 5].Value = data.BomCode ?? "";
            worksheet.Cells[excelRow, 6].Value = data.BomName ?? "";
            worksheet.Cells[excelRow, 7].Value = data.IsStopDisplay;
        }
    }

    /// <summary>
    /// 应用样式
    /// </summary>
    private void ApplyStyles(ExcelWorksheet worksheet, int dataCount)
    {
        var headerRange = worksheet.Cells[1, 1, 1, 7];
        
        // 表头样式
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.Size = 12;
        headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
        headerRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189)); // 蓝色背景
        headerRange.Style.Font.Color.SetColor(Color.White);
        headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        
        // 设置表头行高
        worksheet.Row(1).Height = 25;

        // 数据区域样式
        if (dataCount > 0)
        {
            var dataRange = worksheet.Cells[2, 1, dataCount + 1, 7];
            dataRange.Style.Font.Size = 11;
            dataRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            // 添加边框
            var allRange = worksheet.Cells[1, 1, dataCount + 1, 7];
            allRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            allRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            allRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            allRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            // 隔行变色
            for (int row = 2; row <= dataCount + 1; row++)
            {
                if (row % 2 == 0)
                {
                    var rowRange = worksheet.Cells[row, 1, row, 7];
                    rowRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rowRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 230, 241)); // 浅蓝色
                }
            }
        }
    }

    /// <summary>
    /// 保存Excel文件
    /// </summary>
    /// <param name="outputPath">输出路径</param>
    public void Save(string outputPath)
    {
        // 确保输出目录存在
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // 如果文件已存在，先删除
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
            Console.WriteLine($"[Excel] 已删除旧文件: {outputPath}");
        }

        // 保存文件
        var fileInfo = new FileInfo(outputPath);
        _package.SaveAs(fileInfo);
        
        Console.WriteLine($"[Excel] 文件已保存: {outputPath}");
    }

    /// <summary>
    /// 获取工作表数量
    /// </summary>
    public int SheetCount => _package.Workbook.Worksheets.Count;

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        _package?.Dispose();
    }
}
