using Label00459.Config;
using Label00459.Services;
using Label00459.Utils;

namespace Label00459;

/// <summary>
/// 主程序入口
/// JSON 转 Excel 转换器
/// 从配置文件读取路径，解析 txt 文件中的 JSON，导出到 Excel
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("  JSON 转 Excel 转换器");
        Console.WriteLine("  版本: 1.0.0");
        Console.WriteLine("========================================");
        Console.WriteLine();

        try
        {
            // 1. 配置 EPPlus 许可证
            EPPlusLicenseUtils.ConfigureEPPlusLicense();
            Console.WriteLine();

            // 2. 读取配置文件
            var configReader = new ConfigReader();
            var dataPath = configReader.GetDataPath();
            var outputPath = configReader.GetOutputPath();
            Console.WriteLine();

            // 3. 获取所有 txt 文件
            var fileService = new FileService();
            var txtFiles = fileService.GetTxtFiles(dataPath);
            
            if (txtFiles.Count == 0)
            {
                Console.WriteLine("[警告] 未找到任何 txt 文件，程序退出");
                WaitForExit();
                return;
            }
            Console.WriteLine();

            // 4. 创建 JSON 解析器和 Excel 导出器
            var jsonParser = new JsonParser();
            var excelExporter = new ExcelExporter();

            // 5. 处理每个 txt 文件
            int successCount = 0;
            int failCount = 0;

            foreach (var txtFile in txtFiles)
            {
                try
                {
                    Console.WriteLine($"[处理] 开始处理文件: {txtFile.Name}");
                    
                    // 读取文件内容
                    var content = fileService.ReadFileContent(txtFile.FullName);
                    
                    // 解析 JSON
                    var dataList = jsonParser.Parse(content);
                    
                    // 验证数据
                    var validationResult = jsonParser.ValidateData(dataList);
                    Console.WriteLine($"[验证] {validationResult}");
                    
                    // 获取 Sheet 名称
                    var sheetName = fileService.GetSheetName(txtFile);
                    
                    // 添加到 Excel
                    excelExporter.AddSheet(sheetName, dataList);
                    
                    successCount++;
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[错误] 处理文件 {txtFile.Name} 失败: {ex.Message}");
                    failCount++;
                    Console.WriteLine();
                }
            }

            // 6. 保存 Excel 文件
            if (excelExporter.SheetCount > 0)
            {
                excelExporter.Save(outputPath);
            }
            else
            {
                Console.WriteLine("[警告] 没有成功处理任何文件，不生成 Excel");
            }

            // 7. 输出统计信息
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("  处理完成");
            Console.WriteLine($"  成功: {successCount} 个文件");
            Console.WriteLine($"  失败: {failCount} 个文件");
            Console.WriteLine($"  生成工作表: {excelExporter.SheetCount} 个");
            if (excelExporter.SheetCount > 0)
            {
                Console.WriteLine($"  输出文件: {Path.GetFullPath(outputPath)}");
            }
            Console.WriteLine("========================================");

            // 释放资源
            excelExporter.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine($"[致命错误] {ex.Message}");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("详细信息:");
            Console.WriteLine(ex.ToString());
        }

        WaitForExit();
    }

    /// <summary>
    /// 等待用户按键退出（仅在交互式终端中）
    /// </summary>
    static void WaitForExit()
    {
        // 检测是否在交互式终端中运行（Docker 容器中通常不是）
        if (Environment.UserInteractive && !Console.IsInputRedirected)
        {
            Console.WriteLine();
            Console.WriteLine("按任意键退出...");
            try
            {
                Console.ReadKey();
            }
            catch
            {
                // 忽略在非交互式环境中的错误
            }
        }
    }
}
