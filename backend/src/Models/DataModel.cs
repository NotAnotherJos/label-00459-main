using Newtonsoft.Json;

namespace Label00459.Models;

/// <summary>
/// 数据模型 - 对应 JSON 中的字段
/// </summary>
public class DataModel
{
    /// <summary>
    /// 剁型编码
    /// </summary>
    [JsonProperty("Code")]
    public string? Code { get; set; }

    /// <summary>
    /// 剁型名称
    /// </summary>
    [JsonProperty("Name")]
    public string? Name { get; set; }

    /// <summary>
    /// 帘线物料编码
    /// </summary>
    [JsonProperty("ProMaterCode")]
    public string? ProMaterCode { get; set; }

    /// <summary>
    /// 投料物料编码
    /// </summary>
    [JsonProperty("ProCode")]
    public string? ProCode { get; set; }

    /// <summary>
    /// 实际物料编码
    /// </summary>
    [JsonProperty("BomCode")]
    public string? BomCode { get; set; }

    /// <summary>
    /// 实际物料编码名称
    /// </summary>
    [JsonProperty("BomName")]
    public string? BomName { get; set; }

    /// <summary>
    /// 是否停用
    /// </summary>
    [JsonProperty("IsStop")]
    public object? IsStop { get; set; }

    /// <summary>
    /// 获取是否停用的显示文本
    /// </summary>
    public string IsStopDisplay
    {
        get
        {
            if (IsStop == null) return "";
            
            // 处理布尔值
            if (IsStop is bool boolValue)
                return boolValue ? "是" : "否";
            
            // 处理字符串
            var strValue = IsStop.ToString()?.ToLower();
            if (strValue == "true" || strValue == "1" || strValue == "是")
                return "是";
            if (strValue == "false" || strValue == "0" || strValue == "否")
                return "否";
            
            return IsStop.ToString() ?? "";
        }
    }
}

/// <summary>
/// 列名映射配置
/// </summary>
public static class ColumnMapping
{
    /// <summary>
    /// 获取列名中英文映射
    /// </summary>
    public static readonly Dictionary<string, string> Headers = new()
    {
        { "Code", "剁型编码" },
        { "Name", "剁型名称" },
        { "ProMaterCode", "帘线物料编码" },
        { "ProCode", "投料物料编码" },
        { "BomCode", "实际物料编码" },
        { "BomName", "实际物料编码名称" },
        { "IsStop", "是否停用" }
    };
}
