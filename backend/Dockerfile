# ========================================
# JSON 转 Excel 转换器 - Dockerfile
# 多阶段构建，支持 ARM & X86 跨平台
# ========================================

# 阶段1: 构建阶段
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG TARGETARCH
WORKDIR /src

# 复制项目文件并还原依赖
COPY label-00459.csproj ./
RUN dotnet restore -a $TARGETARCH

# 复制源代码
COPY src/ ./src/

# 发布应用（根据目标架构）
RUN dotnet publish -c Release -a $TARGETARCH -o /app/publish --no-restore

# ========================================
# 阶段2: 运行阶段
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# 创建数据和输出目录
RUN mkdir -p /app/data /app/output

# 从构建阶段复制发布文件
COPY --from=build /app/publish .

# 复制配置文件
COPY config.xml ./

# 设置环境变量
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV LC_ALL=zh_CN.UTF-8
ENV LANG=zh_CN.UTF-8

# 数据目录和输出目录挂载点
VOLUME ["/app/data", "/app/output"]

# 启动命令
ENTRYPOINT ["dotnet", "JsonToExcelConverter.dll"]
