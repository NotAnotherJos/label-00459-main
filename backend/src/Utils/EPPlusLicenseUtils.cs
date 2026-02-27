using OfficeOpenXml;

namespace Label00459.Utils;

/// <summary>
/// EPPlus 许可证配置工具类
/// </summary>
public static class EPPlusLicenseUtils
{
    /// <summary>
    /// 配置 EPPlus 许可证
    /// EPPlus 5.0+ 版本需要设置许可证类型
    /// 使用非商业许可证（NonCommercial）用于个人、学习或非商业用途
    /// </summary>
    public static void ConfigureEPPlusLicense()
    {
        // 设置 EPPlus 许可证上下文为非商业使用
        // 如果是商业用途，需要购买商业许可证并设置为 LicenseContext.Commercial
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        
        Console.WriteLine("[许可证] EPPlus 许可证已配置为非商业使用模式");
    }
}
