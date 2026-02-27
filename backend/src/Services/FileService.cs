namespace Label00459.Services;

/// <summary>
/// 文件服务 - 处理文件读取操作
/// </summary>
public class FileService
{
    /// <summary>
    /// 获取指定目录下所有txt文件
    /// </summary>
    /// <param name="directoryPath">目录路径</param>
    /// <returns>txt文件信息列表</returns>
    public List<FileInfo> GetTxtFiles(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"数据目录不存在: {directoryPath}");
        }

        var txtFiles = Directory.GetFiles(directoryPath, "*.txt")
            .Select(f => new FileInfo(f))
            .OrderBy(f => f.Name)
            .ToList();

        Console.WriteLine($"[文件] 在目录 {directoryPath} 中找到 {txtFiles.Count} 个txt文件");
        
        foreach (var file in txtFiles)
        {
            Console.WriteLine($"  - {file.Name}");
        }

        return txtFiles;
    }

    /// <summary>
    /// 读取文件内容
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>文件内容</returns>
    public string ReadFileContent(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"文件不存在: {filePath}");
        }

        // 使用 UTF-8 编码读取文件，确保正确处理中文内容
        var content = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
        Console.WriteLine($"[文件] 读取文件: {Path.GetFileName(filePath)} ({content.Length} 字符)");
        
        return content;
    }

    /// <summary>
    /// 获取不带扩展名的文件名（用作Sheet名称）
    /// </summary>
    /// <param name="fileInfo">文件信息</param>
    /// <returns>不带扩展名的文件名</returns>
    public string GetSheetName(FileInfo fileInfo)
    {
        var sheetName = Path.GetFileNameWithoutExtension(fileInfo.Name);
        
        // Excel Sheet名称限制：最多31个字符
        if (sheetName.Length > 31)
        {
            sheetName = sheetName.Substring(0, 31);
        }

        // 移除Sheet名称中的非法字符
        var invalidChars = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        foreach (var c in invalidChars)
        {
            sheetName = sheetName.Replace(c.ToString(), "_");
        }

        return sheetName;
    }
}
