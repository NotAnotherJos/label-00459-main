@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo ========================================
echo   Git 仓库初始化脚本
echo   JSON 转 Excel 转换器
echo ========================================
echo.
echo 本脚本将执行以下操作:
echo   1. 初始化 Git 仓库
echo   2. 配置用户信息 (ljtao / 15312320801@126.com)
echo   3. 创建初始提交
echo   4. 创建 dev 和 publish 分支
echo.
echo 项目结构:
echo   label-00459/
echo   ├── backend/          (后端代码)
echo   ├── docker-compose.yml
echo   └── README.md
echo.

:: 检查 Git 是否安装
git --version >nul 2>&1
if errorlevel 1 (
    echo [错误] 未检测到 Git，请先安装 Git
    echo 下载地址: https://git-scm.com/downloads
    echo.
    pause
    exit /b 1
)

echo [信息] 检测到 Git 版本:
git --version
echo.

:: 检查父目录是否有 .git，如果有则提示
if exist "..\.git" (
    echo [警告] 检测到父目录存在 .git 文件夹
    echo [信息] 这可能导致当前目录无法正确初始化为独立仓库
    set /p CLEAN_PARENT="是否删除父目录的 .git 文件夹? (Y/N): "
    if /i "%CLEAN_PARENT%"=="Y" (
        rmdir /s /q "..\.git" 2>nul
        echo [完成] 已清理父目录的 .git 文件夹
    )
    echo.
)

:: 检查当前目录是否已有 .git
if exist ".git" (
    echo [警告] 当前目录已存在 Git 仓库
    echo.
    echo 请选择操作:
    echo   1. 查看当前仓库状态 (不重新初始化)
    echo   2. 删除并重新初始化
    echo   3. 退出脚本
    echo.
    set /p CHOICE="请输入选项 (1/2/3): "
    if "%CHOICE%"=="1" goto :SHOW_STATUS
    if "%CHOICE%"=="2" (
        echo [信息] 正在删除现有 .git 文件夹...
        rmdir /s /q ".git" 2>nul
        echo [完成] 已删除
        echo.
    )
    if "%CHOICE%"=="3" (
        echo [信息] 已退出
        pause
        exit /b 0
    )
)

echo ----------------------------------------
echo   开始初始化 Git 仓库
echo ----------------------------------------
echo.

echo [步骤 1/6] 初始化 Git 仓库...
git init
if errorlevel 1 (
    echo [错误] Git 初始化失败，请检查 Git 是否正确安装
    pause
    exit /b 1
)
echo [完成] Git 仓库已初始化
echo.

echo [步骤 2/6] 配置用户信息...
git config user.name "ljtao"
git config user.email "15312320801@126.com"
echo   用户名: ljtao
echo   邮箱: 15312320801@126.com
echo [完成] 用户信息已配置
echo.

echo [步骤 3/6] 添加所有文件到暂存区...
git add .
if errorlevel 1 (
    echo [错误] 添加文件失败
    pause
    exit /b 1
)
echo [完成] 文件已添加到暂存区
echo.

echo [步骤 4/6] 创建初始提交...
git commit -m "初始提交: JSON转Excel转换器项目"
if errorlevel 1 (
    echo [警告] 提交失败，可能没有需要提交的更改
    echo [信息] 如果这是首次运行，请确保项目目录中有文件
) else (
    echo [完成] 初始提交已创建
)
echo.

echo [步骤 5/6] 创建 dev 分支...
git branch dev 2>nul
if errorlevel 1 (
    echo [警告] dev 分支可能已存在或创建失败
) else (
    echo [完成] dev 分支已创建
)
echo.

echo [步骤 6/6] 创建 publish 分支...
git branch publish 2>nul
if errorlevel 1 (
    echo [警告] publish 分支可能已存在或创建失败
) else (
    echo [完成] publish 分支已创建
)
echo.

:SHOW_STATUS
echo ========================================
echo   Git 仓库状态
echo ========================================
echo.
echo [分支列表]
git branch -a
echo.
echo [最近提交记录]
git log --oneline -5 2>nul
if errorlevel 1 (
    echo   (暂无提交记录)
)
echo.
echo [仓库配置]
echo   用户名: 
git config user.name
echo   邮箱: 
git config user.email
echo.
echo ========================================
echo   操作完成！
echo ========================================
echo.
echo 常用 Git 命令:
echo   git status          - 查看仓库状态
echo   git log             - 查看提交历史
echo   git checkout dev    - 切换到 dev 分支
echo   git checkout publish- 切换到 publish 分支
echo.
echo 下一步:
echo   1. 进入 backend 目录
echo   2. 运行 BuildAndRun.bat 编译程序
echo.
pause
