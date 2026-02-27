# JSON 转 Excel 转换器

一个 C# 控制台应用程序，用于从配置路径读取 JSON 文件并解析内容写入 Excel。

## 1 项目结构

```
label-00459/
├── backend/                        # 后端代码目录
│   ├── src/
│   │   ├── Program.cs              # 主程序入口
│   │   ├── Config/
│   │   │   └── ConfigReader.cs     # 配置文件读取
│   │   ├── Models/
│   │   │   └── DataModel.cs        # 数据模型
│   │   ├── Services/
│   │   │   ├── FileService.cs      # 文件读取服务
│   │   │   ├── JsonParser.cs       # JSON 解析服务
│   │   │   └── ExcelExporter.cs    # Excel 导出服务
│   │   └── Utils/
│   │       └── EPPlusLicenseUtils.cs # EPPlus 许可证配置
│   ├── data/                       # 示例数据目录
│   │   ├── 产品类型A.txt
│   │   ├── 产品类型B.txt
│   │   └── 单品数据.txt
│   ├── config.xml                  # 配置文件
│   ├── BuildAndRun.bat             # 编译运行脚本
│   ├── Dockerfile                  # Docker 构建文件
│   ├── .dockerignore               # Docker 忽略文件
│   └── label-00459.csproj          # 项目文件
├── docker-compose.yml              # Docker Compose 配置
├── init_git.bat                    # Git 初始化脚本
├── .gitignore                      # Git 忽略规则
└── README.md                       # 说明文档
```

## 2 快速开始

### 环境要求

- .NET 8.0 SDK 或更高版本（[下载地址](https://dotnet.microsoft.com/download/dotnet/8.0)）
- Windows 操作系统（用于 bat 脚本）
- Git（用于版本控制，[下载地址](https://git-scm.com/downloads)）
- Docker（可选，用于容器化运行）

### 方式一：本地编译运行（推荐）

```bash
# 进入后端目录
cd backend

# 双击运行 BuildAndRun.bat
# 或在命令行执行：
.\BuildAndRun.bat
```

脚本会自动执行以下操作：

1. 检测并验证 .NET SDK 环境
2. 还原 NuGet 依赖包
3. 编译项目
4. 发布为单文件可执行程序（`publish/JsonToExcelConverter.exe`）
5. 复制配置文件 `config.xml` 到发布目录
6. 复制示例数据文件到 `publish/data/` 目录
7. 创建输出目录 `publish/output/`

编译完成后，发布目录结构如下：

```
backend/publish/
├── JsonToExcelConverter.exe    # 可执行程序
├── config.xml                  # 配置文件
├── data/                       # 数据目录（含示例数据）
│   ├── 产品类型A.txt
│   ├── 产品类型B.txt
│   └── 单品数据.txt
└── output/                     # 输出目录
    └── result.xlsx             # 生成的 Excel 文件
```

### 方式二：手动编译

```bash
cd backend

# 还原依赖
dotnet restore

# 编译
dotnet build -c Release

# 运行（直接在当前目录运行，不生成独立exe）
dotnet run

# 或发布为独立 exe
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish

# 手动复制配置文件和数据
copy config.xml .\publish\
xcopy /E /I .\data .\publish\data
mkdir .\publish\output
```

### 方式三：Docker 运行

```bash
# 一键构建并运行
docker-compose up --build -d

# 查看日志
docker-compose logs -f backend

# 停止服务
docker-compose down
```

## 3 Git 仓库初始化

> **重要**: 首次使用项目时，请运行 Git 初始化脚本以创建版本控制仓库。

### 使用脚本初始化（推荐）

在项目根目录下双击运行 `init_git.bat`，或在命令行中执行：

```bash
.\init_git.bat
```

脚本会自动执行以下操作：

1. 检测 Git 是否已安装
2. 初始化 Git 仓库
3. 配置用户信息：
   - 用户名：`ljtao`
   - 邮箱：`15312320801@126.com`
4. 添加所有文件到暂存区
5. 创建初始提交
6. 创建 `dev` 分支
7. 创建 `publish` 分支
8. 显示仓库状态信息

### 手动初始化

如果脚本无法运行，可以手动执行以下命令：

```bash
# 初始化仓库
git init

# 配置用户信息
git config user.name "ljtao"
git config user.email "15312320801@126.com"

# 添加文件并提交
git add .
git commit -m "初始提交: JSON转Excel转换器项目"

# 创建分支
git branch dev
git branch publish

# 查看分支
git branch -a
```

### 分支说明

| 分支    | 用途                   |
| ------- | ---------------------- |
| master  | 主分支，稳定版本       |
| dev     | 开发分支，日常开发     |
| publish | 发布分支，用于发布版本 |

### 常用 Git 命令

```bash
git status              # 查看仓库状态
git log                 # 查看提交历史
git checkout dev        # 切换到 dev 分支
git checkout publish    # 切换到 publish 分支
git merge dev           # 将 dev 分支合并到当前分支
```

## 4 配置说明

编辑 `backend/config.xml` 文件设置路径：

```xml
<?xml version="1.0" encoding="utf-8"?>
<Configuration>
    <!-- 数据文件目录路径 -->
    <DataPath>./data</DataPath>

    <!-- 输出 Excel 文件路径 -->
    <OutputPath>./output/result.xlsx</OutputPath>
</Configuration>
```

| 配置项     | 说明                      | 默认值                 |
| ---------- | ------------------------- | ---------------------- |
| DataPath   | 存放 txt 文件的目录路径   | `./data`               |
| OutputPath | 生成的 Excel 文件保存路径 | `./output/result.xlsx` |

## 5 数据格式

### 输入文件格式

在 `DataPath` 目录下放置 `.txt` 文件，每个文件内容为 JSON 格式：

**支持数组格式：**

```json
[
  {
    "Code": "DX001",
    "Name": "剁型A",
    "ProMaterCode": "PM001",
    "ProCode": "PC001",
    "BomCode": "BOM001",
    "BomName": "物料A",
    "IsStop": false
  }
]
```

**支持单对象格式：**

```json
{
  "Code": "DX001",
  "Name": "剁型A",
  "ProMaterCode": "PM001",
  "ProCode": "PC001",
  "BomCode": "BOM001",
  "BomName": "物料A",
  "IsStop": false
}
```

### 字段映射

| JSON 字段    | Excel 列名       |
| ------------ | ---------------- |
| Code         | 剁型编码         |
| Name         | 剁型名称         |
| ProMaterCode | 帘线物料编码     |
| ProCode      | 投料物料编码     |
| BomCode      | 实际物料编码     |
| BomName      | 实际物料编码名称 |
| IsStop       | 是否停用         |

### Sheet 命名规则

- 每个 txt 文件对应 Excel 中的一个 Sheet 页
- Sheet 名称取自 txt 文件名（不含扩展名）
- 例如：`产品类型A.txt` → Sheet 名称为 `产品类型A`

## 6 服务地址

| 服务    | 端口 | 说明                 |
| ------- | ---- | -------------------- |
| backend | 8000 | 后端服务（预留端口） |

## 7 依赖项

| 依赖库          | 版本   | 用途         |
| --------------- | ------ | ------------ |
| EPPlus          | 7.0.0  | Excel 操作库 |
| Newtonsoft.Json | 13.0.3 | JSON 解析库  |

## 8 题目内容

用C#实现一个从配置路径中读取文件内容，并解析内容写到Excel中 1. 创建config.xml文件，并从这个配置中读取文件路径 2. 配置文件路径下有一系列txt文件，txt中是json 3. 解析出json中的Code，Name、ProMaterCode、ProCode、BomCode、BomName、IsStop按txt的名字做sheet页，把它保存到Excel中； 对应的列名是：Code，Name、ProMaterCode、ProCode、BomCode、BomName、IsStop转换为中文内容， 分别是"剁型编码","剁型名称","帘线物料编码","投料物料编码","实际物料编码","实际物料编码名称","是否停用", 4. Excel的License问题直接调用EPPlusLicenseUtils.cs文件中的函数ConfigureEPPlusLicense() 5. 调用BuildAndRun.bat文件，把整个工程编译成一个独立的exe文件，修改BuildAndRun.bat中内容为适合本工程的内容 5. 创建git库，用户名ljtao, 邮箱15312320801@126.com,创建publish,dev分支 6. 要求代码结构清晰，不同内容放到不同文件中，不要将所有代码都写到一个文件中

## 9 许可证

本项目使用 EPPlus 非商业许可证，仅供学习和非商业用途使用。
