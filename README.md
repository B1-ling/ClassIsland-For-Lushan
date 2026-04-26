# ClassIsland 鹿山中学定制版

![ClassIsland Logo](ClassIsland/ClassIsland/Assets/AppLogo.png)

**灵动课表 · 智慧校园**

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey.svg)](https://github.com/ClassIsland/ClassIsland)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/UI-Avalonia-orange.svg)](https://avaloniaui.net/)

## 📖 项目简介

ClassIsland 鹿山中学定制版是基于开源项目 [ClassIsland](https://github.com/ClassIsland/ClassIsland) 开发的跨平台灵动课表应用，专为鹿山中学师生量身定制。本版本在原版基础上增加了学校预设配置，开箱即用，帮助师生快速管理课程安排，提升教学效率。

### ✨ 核心特性

- **📅 智能课表管理** - 支持周课表、时间线视图、表格编辑等多种课表编辑方式
- **🎨 现代化界面** - 基于 Avalonia UI 构建的 Fluent Design 风格界面，支持明暗主题
- **🔔 智能提醒系统** - 上下课提醒、倒计时、自动化规则，不错过任何重要时刻
- **🌤️ 天气集成** - 实时天气信息显示，支持位置自动定位
- **🔌 插件扩展** - 强大的插件系统，支持社区插件安装与自定义开发
- **💾 档案备份** - 自动备份机制，数据安全有保障
- **🖥️ 跨平台支持** - 完美运行于 Windows、Linux、macOS 三大平台
- **🏫 鹿山中学预设** - 内置学校专属配置，一键应用最佳设置

### 🏫 鹿山中学定制内容

本定制版为鹿山中学师生预设了以下配置：

| 配置项 | 预设值 |
|--------|--------|
| 学期开始时间 | 下半年9月1日，上半年正月十六 |
| 匿名使用情况分析 | 关闭 |
| 颜色主题 | 黑暗模式 |
| 界面缩放 | 140% |
| 背景不透明度 | 50% |
| 圆角半径 | 8.0 |
| 开机自启 | 启用 |
| 桌面快捷方式 | 创建 |
| 开始菜单快捷方式 | 创建 |
| URL 协议注册 | 启用 |

首次启动时，您可以选择直接应用预设配置，或进入自定义设置向导。

## 🚀 快速开始

### 系统要求

- **.NET 8.0 SDK** 或更高版本
- **Windows 10+** / **Ubuntu 20.04+** / **macOS 12+**
- 推荐分辨率：1920×1080 或更高

### 安装方式

#### Windows 用户

1. 从 Releases 页面下载最新安装包
2. 运行安装程序，按照提示完成安装
3. 首次启动时选择应用鹿山中学预设或自定义配置

#### Linux 用户

```bash
# 下载 .deb 安装包
sudo dpkg -i ClassIsland_*.deb
sudo apt-get install -f  # 修复依赖

# 或直接运行便携版
./ClassIsland
```

#### macOS 用户

下载 `.pkg` 安装包并双击安装即可。

### 从源码构建

```bash
# 克隆仓库
git clone --recursive https://github.com/your-org/ClassIsland-Lushan.git
cd ClassIsland-Lushan/ClassIsland

# 还原依赖
dotnet restore

# 构建项目
dotnet build ClassIsland.sln

# 运行应用
dotnet run --project ClassIsland.Desktop
```

> 💡 **提示**: 下载 NuGet 包时推荐使用清华源，可在 `nuget.config` 中配置：
> ```xml
> <add key="Tuna" value="https://api.nuget.org/v3/index.json" />
> ```

## 📚 使用指南

### 首次设置

1. **欢迎界面** - 启动应用后进入欢迎设置向导
2. **鹿山预设** - 选择"同意"快速应用学校预设，或选择"自定义"手动配置
3. **外观设置** - 调整主题颜色、界面缩放、背景透明度等
4. **系统集成** - 配置开机自启、快捷方式等系统功能
5. **完成设置** - 点击完成即可开始使用

### 课表编辑

- **列表视图** - 以列表形式查看和编辑课表
- **时间线视图** - 直观显示每日课程时间线
- **表格视图** - 以周为单位，表格形式快速录入课表

### 插件管理

1. 打开 **设置** → **插件**
2. 浏览插件市场或安装本地插件
3. 启用/禁用已安装的插件

> ⚠️ **安全提示**: 插件可以访问系统资源，请勿安装来路不明的插件。

## 🛠️ 开发指南

### 项目结构

```
ClassIsland鹿山中学定制版/
├── ClassIsland/
│   ├── ClassIsland/              # 主应用项目
│   ├── ClassIsland.Core/         # 核心库
│   ├── ClassIsland.Desktop/      # 桌面入口
│   ├── ClassIsland.PluginSdk/    # 插件 SDK
│   ├── ClassIsland.Shared/       # 共享接口
│   ├── ClassIsland.Launcher/     # 启动器
│   ├── platforms/                # 平台特定实现
│   │   ├── ClassIsland.Platforms.Windows/
│   │   ├── ClassIsland.Platforms.Linux/
│   │   └── ClassIsland.Platforms.MacOs/
│   ├── vendors/                  # 第三方依赖
│   └── build/                    # 构建脚本
└── README.md
```

### 贡献代码

我们欢迎任何形式的贡献！在提交代码前，请阅读 [贡献指南](ClassIsland/CONTRIBUTING.md)。

#### 提交 Bug

请在 [Issues](https://github.com/ClassIsland/ClassIsland/issues) 中提交 Bug 报告，务必按照模板要求填写。

#### 功能请求

欢迎提交新功能建议，请确保功能符合"灵动课表"的定位。

### 构建命令

```bash
# 调试构建
dotnet build -c Debug

# 发布构建
dotnet publish -c Release

# 运行测试
dotnet test
```

## 📄 许可协议

本项目基于 **MIT 许可证** 开源。

- ClassIsland 原版由 [HelloWRC.Dev](https://github.com/HelloWRC) 及社区贡献者开发
- 鹿山中学定制版在原版基础上进行定制开发

详细许可信息请参阅 [原版许可证](ClassIsland/ClassIsland/Assets/LICENSE.txt)。

## 🔒 隐私政策

我们重视您的隐私。本应用仅收集必要的匿名使用数据用于改进产品，所有数据存储在中国境内服务器。

详细隐私政策请参阅 [隐私政策](ClassIsland/ClassIsland/Assets/Documents/Privacy_.md)。

## 🤝 联系我们

- **原项目**: [ClassIsland GitHub](https://github.com/ClassIsland/ClassIsland)
- **原项目文档**: [docs.classisland.tech](https://docs.classisland.tech/)
- **原项目QQ交流群**: [点击加入](https://qm.qq.com/q/4NsDQKiAuQ)
- **邮箱**: mchwrc_sharper@outlook.com

## 🙏 致谢

感谢所有为 ClassIsland 项目做出贡献的开发者和用户！

- [Avalonia UI](https://avaloniaui.net/) - 跨平台 UI 框架
- [FluentAvalonia](https://github.com/amwx/FluentAvalonia) - Fluent Design 控件库
- [Sentry](https://sentry.io/) - 错误监控服务
- 以及所有[开源贡献者](https://github.com/ClassIsland/ClassIsland/graphs/contributors)

---

**ClassIsland 鹿山中学定制版** · 让课表管理更智能

Made with ❤️ for 鹿山中学