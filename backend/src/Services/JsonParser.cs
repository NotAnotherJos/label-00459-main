using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Label00459.Models;

namespace Label00459.Services;

/// <summary>
/// JSON 解析服务
/// </summary>
public class JsonParser
{
    /// <summary>
    /// 解析 JSON 内容为数据模型列表
    /// </summary>
    /// <param name="jsonContent">JSON 字符串</param>
    /// <returns>数据模型列表</returns>
    public List<DataModel> Parse(string jsonContent)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
        {
            Console.WriteLine("[解析] 警告: JSON内容为空");
            return new List<DataModel>();
        }

        try
        {
            // 尝试解析为数组
            var token = JToken.Parse(jsonContent);
            
            List<DataModel> result;
            
            if (token is JArray)
            {
                // JSON 是数组格式
                result = JsonConvert.DeserializeObject<List<DataModel>>(jsonContent) ?? new List<DataModel>();
            }
            else if (token is JObject)
            {
                // JSON 是单个对象格式
                var singleItem = JsonConvert.DeserializeObject<DataModel>(jsonContent);
                result = singleItem != null ? new List<DataModel> { singleItem } : new List<DataModel>();
            }
            else
            {
                Console.WriteLine("[解析] 警告: 无法识别的JSON格式");
                return new List<DataModel>();
            }

            Console.WriteLine($"[解析] 成功解析 {result.Count} 条数据记录");
            return result;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"[解析] 错误: JSON解析失败 - {ex.Message}");
            return new List<DataModel>();
        }
    }

    /// <summary>
    /// 验证数据完整性
    /// </summary>
    /// <param name="dataList">数据列表</param>
    /// <returns>验证结果信息</returns>
    public string ValidateData(List<DataModel> dataList)
    {
        if (dataList.Count == 0)
        {
            return "无数据";
        }

        var emptyCodeCount = dataList.Count(d => string.IsNullOrEmpty(d.Code));
        var emptyNameCount = dataList.Count(d => string.IsNullOrEmpty(d.Name));

        if (emptyCodeCount > 0 || emptyNameCount > 0)
        {
            return $"警告: {emptyCodeCount}条记录缺少编码, {emptyNameCount}条记录缺少名称";
        }

        return "数据完整";
    }
}
