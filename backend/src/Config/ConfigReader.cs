using System.Xml.Linq;

namespace Label00459.Config;

/// <summary>
/// 配置文件读取器
/// </summary>
public class ConfigReader
{
    private readonly string _configPath;

    public ConfigReader(string configPath = "config.xml")
    {
        _configPath = configPath;
    }

    /// <summary>
    /// 从配置文件读取数据文件路径
    /// </summary>
    /// <returns>数据文件目录路径</returns>
    /// <exception cref="FileNotFoundException">配置文件不存在</exception>
    /// <exception cref="InvalidOperationException">配置文件格式错误</exception>
    public string GetDataPath()
    {
        if (!File.Exists(_configPath))
        {
            throw new FileNotFoundException($"配置文件不存在: {_configPath}");
        }

        try
        {
            var doc = XDocument.Load(_configPath);
            var dataPath = doc.Root?.Element("DataPath")?.Value;

            if (string.IsNullOrWhiteSpace(dataPath))
            {
                throw new InvalidOperationException("配置文件中未找到有效的 DataPath 节点");
            }

            Console.WriteLine($"[配置] 读取数据路径: {dataPath}");
            return dataPath;
        }
        catch (Exception ex) when (ex is not FileNotFoundException && ex is not InvalidOperationException)
        {
            throw new InvalidOperationException($"解析配置文件失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 从配置文件读取输出Excel路径
    /// </summary>
    /// <returns>输出Excel文件路径</returns>
    public string GetOutputPath()
    {
        if (!File.Exists(_configPath))
        {
            return "output.xlsx"; // 默认输出路径
        }

        try
        {
            var doc = XDocument.Load(_configPath);
            var outputPath = doc.Root?.Element("OutputPath")?.Value;

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                outputPath = "output.xlsx";
            }

            Console.WriteLine($"[配置] 输出文件路径: {outputPath}");
            return outputPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[配置] 警告: 读取输出路径失败 - {ex.Message}，使用默认值");
            return "output.xlsx";
        }
    }
}
