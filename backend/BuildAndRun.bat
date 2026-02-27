@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo ========================================
echo   JSON 转 Excel 转换器 - 编译脚本
echo ========================================
echo.

:: 设置项目名称
set PROJECT_NAME=label-00459
set OUTPUT_EXE=JsonToExcelConverter.exe

:: 检查 dotnet 是否安装
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo [错误] 未检测到 .NET SDK，请先安装 .NET 8.0 SDK
    echo 下载地址: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo [信息] 检测到 .NET SDK 版本:
dotnet --version
echo.

:: 还原 NuGet 包
echo [步骤 1/4] 还原 NuGet 依赖包...
dotnet restore
if errorlevel 1 (
    echo [错误] 还原依赖包失败
    pause
    exit /b 1
)
echo [完成] 依赖包还原成功
echo.

:: 编译项目
echo [步骤 2/4] 编译项目...
dotnet build -c Release
if errorlevel 1 (
    echo [错误] 编译失败
    pause
    exit /b 1
)
echo [完成] 编译成功
echo.

:: 发布为单文件可执行程序
echo [步骤 3/4] 发布为独立可执行文件...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
if errorlevel 1 (
    echo [错误] 发布失败
    pause
    exit /b 1
)
echo [完成] 发布成功
echo.

:: 步骤 4: 复制必要文件到发布目录
echo [步骤 4/4] 复制配置文件和示例数据...

:: 复制配置文件到发布目录
echo [信息] 复制配置文件 config.xml...
copy /Y config.xml .\publish\ >nul
if errorlevel 1 (
    echo [警告] 配置文件复制失败
) else (
    echo [完成] 配置文件已复制
)

:: 创建并复制数据目录
if not exist ".\publish\data" (
    mkdir .\publish\data
    echo [信息] 已创建 data 目录
)

:: 复制示例数据文件
if exist ".\data\*.txt" (
    echo [信息] 复制示例数据文件...
    copy /Y .\data\*.txt .\publish\data\ >nul
    if errorlevel 1 (
        echo [警告] 示例数据复制失败
    ) else (
        echo [完成] 示例数据已复制到 publish\data 目录
        echo [信息] 复制的文件:
        for %%f in (.\data\*.txt) do echo        - %%~nxf
    )
) else (
    echo [信息] 未找到示例数据文件，跳过复制
)

:: 创建输出目录
if not exist ".\publish\output" (
    mkdir .\publish\output
    echo [信息] 已创建 output 目录
)

echo.
echo ========================================
echo   编译完成！
echo ========================================
echo.
echo 可执行文件位置: .\publish\%OUTPUT_EXE%
echo.
echo 目录结构:
echo   publish/
echo   ├── %OUTPUT_EXE%    (可执行程序)
echo   ├── config.xml              (配置文件)
echo   ├── data/                   (数据目录)

:: 列出data目录中的文件
if exist ".\publish\data\*.txt" (
    echo   │   └── (包含示例txt文件)
) else (
    echo   │   └── (空目录，请放入txt文件)
)
echo   └── output/                 (输出目录)
echo.
echo 使用说明:
echo   1. 确保 .\publish\data 目录中有 txt 文件（内含 JSON）
echo   2. 运行 .\publish\%OUTPUT_EXE%
echo   3. 输出 Excel 文件将保存到 .\publish\output\result.xlsx
echo.

:: 询问是否立即运行
set /p RUN_NOW="是否立即运行程序? (Y/N): "
if /i "%RUN_NOW%"=="Y" (
    echo.
    echo [信息] 正在运行程序...
    echo.
    cd publish
    %OUTPUT_EXE%
    cd ..
)

echo.
pause
