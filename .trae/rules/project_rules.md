# ClassIsland 鹿山中学定制版 项目开发规范

## 📋 目录

- [项目概述](#项目概述)
- [项目结构](#项目结构)
- [组件开发指南](#组件开发指南) ⭐新增
- [数据模型参考](#数据模型参考) ⭐新增
- [XAML开发规范](#xaml开发规范) ⭐新增
- [Git分支策略](#git分支策略)
- [UI定制开发指南](#ui定制开发指南) ⭐新增
- [调试运行说明](#调试运行说明)
- [代码规范](#代码规范)
- [依赖管理](#依赖管理)
- [常见问题排查](#常见问题排查) ⭐新增

---

## 项目概述

ClassIsland（鹿山中学定制版）是一款功能强大、可定制、跨平台的大屏课表显示工具，适用于班级多媒体屏幕，可以在 Windows PC、Mac 及 Linux 设备上显示各种信息。灵感源于 iOS 灵动岛（Dynamic Island）功能。

**技术栈：**
- 框架：Avalonia UI 11.x（跨平台 .NET UI 框架）
- 语言：C# (.NET 8.0)
- MVVM：CommunityToolkit.Mvvm
- 控件库：FluentAvaloniaUI
- 构建系统：Nuke + MSBuild
- 许可证：GPLv3 / LGPLv3（部分组件）

---

## 项目结构

### 双仓库结构

本项目采用**双仓库并行开发模式**：

```
ClassIsland鹿山中学定制版/
│
├── ClassIsland/                          # 【定制开发仓库】（本地独立仓库，无远程）
│   │   └── 鹿山中学定制版本的开发代码
│   │   └── 分支：develop
│   │   └── 用途：进行本地定制开发
│
└── ClassIsland_Running/                   # 【官方运行仓库】（连接到GitHub官方仓库）
    └── 官方ClassIsland代码
    └── 远程：https://github.com/ClassIsland/ClassIsland.git
    └── 分支：master (当前版本: 2.0.3.2)
    └── 用途：参考官方最新代码、同步定制
```

**开发流程建议：**
1. 在 `ClassIsland/` 的 `develop` 分支进行定制开发
2. 参考 `ClassIsland_Running/` 的官方代码来同步官方更新
3. 定期将官方的重要更新合并到定制开发分支

### ClassIsland/ 目录结构（定制开发仓库）

```
ClassIsland/
├── ClassIsland/                          # 主应用程序
│   ├── Controls/
│   │   ├── Components/                   # 【组件目录】⭐重点
│   │   │   ├── WeatherComponent.axaml[.cs]           # 组件视图
│   │   │   └── WeatherComponentSettingsControl.axaml # 组件设置界面
│   │   ├── MiniInfoProvider/             # 迷你信息提供者
│   │   ├── NotificationProviders/        # 通知提供者
│   │   └── RuleSettingsControls/         # 规则设置控件
│   ├── Models/
│   │   ├── ComponentSettings/            # 【组件设置模型】⭐重点
│   │   │   └── WeatherComponentSettings.cs
│   │   └── [其他模型].cs
│   ├── Services/                         # 核心服务
│   ├── ViewModels/                      # 视图模型
│   └── Views/                           # 视图（窗口、页面）
│
├── ClassIsland.Core/                     # 核心共享库
│   ├── Models/
│   │   └── Weather/                      # 【天气数据模型】⭐重点
│   │       ├── WeatherInfo.cs
│   │       ├── ForecastDaily.cs
│   │       └── RangedValue.cs
│   └── ...
│
└── ClassIsland.Desktop/                  # 桌面入口
```

---

## 组件开发指南 ⭐

### 组件架构概览

ClassIsland 使用 **组件化设计**，每个组件包含以下文件：

| 文件 | 位置 | 说明 |
|------|------|------|
| `组件.axaml` | `Controls/Components/` | 组件视图（UI布局） |
| `组件.axaml.cs` | `Controls/Components/` | 组件逻辑（代码后置） |
| `组件SettingsControl.axaml` | `Controls/Components/` | 组件设置界面 |
| `组件Settings.cs` | `Models/ComponentSettings/` | 组件设置数据模型 |

### 标准开发流程：添加组件设置项

以"天气简报"组件添加"简报日期"选项为例：

#### Step 1: 在设置模型中添加属性

**文件**: `Models/ComponentSettings/WeatherComponentSettings.cs`

```csharp
public class WeatherComponentSettings : ObservableRecipient
{
    private int _forecastDateOffset = 0;  // 默认显示今天

    /// <summary>
    /// 天气预报日期偏移量<br/>
    /// 0 - 今天<br/>
    /// 1 - 明天<br/>
    /// 2 - 后天<br/>
    /// </summary>
    public int ForecastDateOffset
    {
        get => _forecastDateOffset;
        set
        {
            if (value == _forecastDateOffset) return;
            _forecastDateOffset = value;
            OnPropertyChanged();
        }
    }
}
```

#### Step 2: 在设置界面中添加设置项

**文件**: `Controls/Components/WeatherComponentSettingsControl.axaml`

```xml
<controls1:SettingsExpanderItem Content="简报日期"
                                IconSource="{ci:FluentIconSource &#xE787;}"
                                Description="控制显示的天气预报日期。">
    <controls1:SettingsExpanderItem.Footer>
        <ComboBox SelectedIndex="{Binding Settings.ForecastDateOffset}" MinWidth="100">
            <ComboBoxItem>今天</ComboBoxItem>
            <ComboBoxItem>明天</ComboBoxItem>
            <ComboBoxItem>后天</ComboBoxItem>
        </ComboBox>
    </controls1:SettingsExpanderItem.Footer>
</controls1:SettingsExpanderItem>
```

#### Step 3: 在组件代码中添加数据处理逻辑

**文件**: `Controls/Components/WeatherComponent.axaml.cs`

```csharp
public partial class WeatherComponent : ComponentBase<WeatherComponentSettings>
{
    private string _forecastWeather = "";
    public static readonly DirectProperty<WeatherComponent, string> ForecastWeatherProperty =
        AvaloniaProperty.RegisterDirect<WeatherComponent, string>(
            nameof(ForecastWeather), o => o.ForecastWeather, (o, v) => o.ForecastWeather = v);

    public string ForecastWeather
    {
        get => _forecastWeather;
        set => SetAndRaise(ForecastWeatherProperty, ref _forecastWeather, value);
    }

    private IDisposable? _observer;
    private IDisposable? _settingsObserver;

    private void UpdateForecastInfo()
    {
        var offset = Settings.ForecastDateOffset;
        var forecastDaily = SettingsService.Settings.LastWeatherInfo.ForecastDaily;

        if (offset == 0)  // 今天
        {
            ForecastWeather = SettingsService.Settings.LastWeatherInfo.Current.Weather;
        }
        else  // 明天/后天
        {
            var index = Math.Min(offset, forecastDaily.Weather.Value?.Count - 1 ?? 0);
            if (index >= 0 && forecastDaily.Weather.Value != null && forecastDaily.Weather.Value.Count > index)
            {
                ForecastWeather = forecastDaily.Weather.Value[index].To;
            }
        }
    }

    private void Control_OnAttachedToVisualTree(...)
    {
        // 监听全局天气数据变化
        _observer?.Dispose();
        _observer = SettingsService.Settings.ObservableForProperty(x => x.LastWeatherInfo)
            .Subscribe(_ => UpdateForecastInfo());

        // 监听组件设置变化
        _settingsObserver?.Dispose();
        _settingsObserver = Settings.ObservableForProperty(x => x.ForecastDateOffset)
            .Subscribe(_ => UpdateForecastInfo());

        UpdateForecastInfo();
    }
}
```

#### Step 4: 在组件视图中使用新属性

**文件**: `Controls/Components/WeatherComponent.axaml`

```xml
<controls1:WeatherPackIconControl
    Code="{Binding ForecastWeather}"
    Height="22" VerticalAlignment="Center" />
```

### 组件基类说明

所有组件继承自 `ComponentBase<T>`，它继承自 Avalonia 的 `UserControl`。

**关键属性**：
- `Settings` - 组件的设置对象（类型为 `T`）
- `SettingsService` - 全局设置服务
- `WeatherService` - 天气服务

**关键方法**：
- `Settings.ObservableForProperty(x => x.PropertyName)` - 订阅**组件设置**属性变化
- `SettingsService.Settings.ObservableForProperty(x => x.PropertyName)` - 订阅**全局设置**属性变化

### 设置控件辅助属性的放置位置 ⚠️

**重要原则**：辅助属性应放在**设置模型**中，而不是控件代码后置中。

**原因**：
- `ComponentBase<T>` 继承自 `UserControl`（Avalonia 控件），不是 `ObservableRecipient`
- 设置模型（如 `WeatherComponentSettings`）继承自 `ObservableRecipient`，可以使用 `OnPropertyChanged()`
- 控件代码后置如果需要通知属性变化，应放在设置模型中

**正确做法**：
```csharp
// ✅ 设置模型中（正确）
public class WeatherComponentSettings : ObservableRecipient
{
    private bool _showToday = true;

    public bool ShowToday
    {
        get => _showToday;
        set
        {
            if (value == _showToday) return;
            _showToday = value;
            OnPropertyChanged();  // ObservableRecipient 提供
        }
    }
}

// ✅ 控件代码后置中（简单场景）
public partial class WeatherComponentSettingsControl : ComponentBase<WeatherComponentSettings>
{
    // 只做初始化，不需要额外属性
    public WeatherComponentSettingsControl()
    {
        InitializeComponent();
    }
}
```

### 多选模式：位掩码 + 布尔属性

当需要存储多选状态时（如选择显示哪些天），使用位掩码存储 + 布尔属性暴露：

```csharp
private int _forecastDateOffset = 7;  // bit0=今天, bit1=明天, bit2=后天，默认全显示

public bool ShowToday
{
    get => (_forecastDateOffset & 1) != 0;
    set
    {
        if (value == ShowToday) return;
        _forecastDateOffset = value ? (_forecastDateOffset | 1) : (_forecastDateOffset & ~1);
        OnPropertyChanged();
        OnPropertyChanged(nameof(ForecastDateOffset));
    }
}

public bool ShowTomorrow { /* 同上 */ }
public bool ShowDayAfterTomorrow { /* 同上 */ }
```

### 组件注册

组件通过 `[ComponentInfo]` 特性注册：

```csharp
[ComponentInfo("GUID", "组件名称", "图标Glyph", "描述")]
public partial class MyComponent : ComponentBase<MyComponentSettings>
```

---

## 数据模型参考 ⭐

### 天气数据模型

**WeatherInfo** - 完整天气信息
```csharp
public class WeatherInfo
{
    public CurrentWeather Current { get; set; }      // 当前天气
    public List<WeatherAlert> Alerts { get; set; }    // 预警信息
    public ForecastDaily ForecastDaily { get; set; }  // 每日预报
    public ForecastHourly ForecastHourly { get; set; } // 每小时预报
    public Minutely Minutely { get; set; }            // 分钟级降水
    public AqiInfo Aqi { get; set; }                  // 空气质量
}
```

**ForecastDaily** - 每日预报
```csharp
public class ForecastDaily
{
    public StatusValueBase<List<RangedValue>> Weather { get; set; }      // 天气预报
    public StatusValueBase<List<RangedValue>> Temperature { get; set; }  // 温度
    public StatusValueBase<List<RangedValue>> SunRiseSet { get; set; }   // 日出日落
}
```

**RangedValue** - 范围值（用于天气预报和温度）
```csharp
public class RangedValue
{
    public string From { get; set; }  // 开始值（如：最低温度）
    public string To { get; set; }    // 结束值（如：最高温度）
}
```

**CurrentWeather** - 当前天气
```csharp
public class CurrentWeather
{
    public string Weather { get; set; }           // 天气代码
    public StatusValueBase<int> Temperature { get; set; }  // 温度
    public StatusValueBase<int> Humidity { get; set; }     // 湿度
    public WindInfo Wind { get; set; }             // 风力信息
    public StatusValueBase<int> Pressure { get; set; }     // 气压
    public StatusValueBase<int> FeelsLike { get; set; }    // 体感温度
}
```

### 索引说明

天气预报数据使用**列表索引**对应日期：
- `Value[0]` - 今天
- `Value[1]` - 明天
- `Value[2]` - 后天
- 以此类推...

```csharp
// 获取明天天气代码
var tomorrowWeather = Settings.LastWeatherInfo.ForecastDaily.Weather.Value[1].To;
```

### 组件设置模型

所有组件设置模型都继承自 `ObservableRecipient`（CommunityToolkit.Mvvm），使用以下模式：

```csharp
public class MyComponentSettings : ObservableRecipient
{
    private bool _myProperty = true;

    public bool MyProperty
    {
        get => _myProperty;
        set
        {
            if (value == _myProperty) return;
            _myProperty = value;
            OnPropertyChanged();
        }
    }
}
```

---

## XAML开发规范 ⭐

### 命名空间

```xml
xmlns:controls="clr-namespace:ClassIsland.Core.Abstractions.Controls;assembly=ClassIsland.Core"
xmlns:componentSettings="clr-namespace:ClassIsland.Models.ComponentSettings"
xmlns:controls1="clr-namespace:FluentAvalonia.UI.Controls;assembly=FluentAvalonia"
xmlns:ci="http://classisland.tech/schemas/xaml/core"
xmlns:converters="clr-namespace:ClassIsland.Converters"
```

### 常用控件

#### SettingsExpander - 设置项容器
```xml
<controls1:SettingsExpander Header="标题"
                           Description="描述"
                           IconSource="{ci:FluentIconSource &#xEFD7;}">
    <controls1:SettingsExpander.Footer>
        <!-- 右侧控件 -->
        <ToggleSwitch IsChecked="{Binding Settings.MyBool}"/>
    </controls1:SettingsExpander.Footer>
</controls1:SettingsExpander>
```

#### SettingsExpanderItem - 设置子项
```xml
<controls1:SettingsExpanderItem Content="子项标题"
                                IconSource="{ci:FluentIconSource &#xF431;}"
                                Description="子项描述">
    <controls1:SettingsExpanderItem.Footer>
        <ComboBox SelectedIndex="{Binding Settings.MyInt}">
            <ComboBoxItem>选项1</ComboBoxItem>
            <ComboBoxItem>选项2</ComboBoxItem>
        </ComboBox>
    </controls1:SettingsExpanderItem.Footer>
</controls1:SettingsExpanderItem>
```

### 数据绑定

#### 基本绑定
```xml
<TextBlock Text="{Binding MyProperty}"/>
<TextBlock Text="{Binding SettingsService.Settings.LastWeatherInfo.Current.Temperature.Value}"/>
```

#### 条件可见性
```xml
<!-- 方法1：使用 MultiBinding -->
<Border.IsVisible>
    <MultiBinding Converter="{x:Static BoolConverters.And}">
        <Binding Path="Settings.ShowAlerts"/>
        <Binding Path="!!SettingsService.Settings.LastWeatherInfo.Alerts.Count"/>
    </MultiBinding>
</Border.IsVisible>

<!-- 方法2：使用 ObjectConverters.Equal -->
<Border.IsVisible>
    <Binding Path="Settings.MainWeatherInfoKind" Converter="{x:Static ObjectConverters.Equal}">
        <Binding.ConverterParameter>
            <x:Int32>0</x:Int32>
        </Binding.ConverterParameter>
    </Binding>
</Border.IsVisible>
```

#### 组件内属性绑定
```xml
<!-- 在 DataTemplate 中绑定父组件的属性 -->
<Binding Path="$parent[local:MyComponent].Settings.MyProperty"/>
```

### 常用图标Glyph

使用 `ci:FluentIconSource` 或 `ci:LucideIcon`：

```xml
<!-- Fluent Icons -->
<ci:FluentIcon Glyph="&#xEFD7;"/>  <!-- 天气 -->
<ci:FluentIcon Glyph="&#xF431;"/>  <!-- 警告 -->
<ci:FluentIcon Glyph="&#xF43B;"/>  <!-- 风力 -->
<ci:FluentIcon Glyph="&#xF453;"/>  <!-- 降水 -->
<ci:FluentIcon Glyph="&#xE787;"/>  <!-- 日历 -->

<!-- Lucide Icons -->
<ci:LucideIcon Glyph="&#xE092;"/>  <!-- 雨滴 -->
```

### 样式与资源

```xml
<!-- 使用动态资源（主题颜色） -->
<Border Background="{DynamicResource ControlFillColorDefaultBrush}"/>

<!-- 圆角转换器 -->
<ci:SizeDoubleToCornerRadiusConverter x:Key="SizeDoubleToCornerRadiusConverter" />
CornerRadius="{Binding Bounds.Height, RelativeSource={RelativeSource Self}, Converter={StaticResource SizeDoubleToCornerRadiusConverter}}"
```

### 图片资源管理

#### 资源存放位置

静态图片资源推荐存放在以下目录：

| 路径 | 用途 |
|------|------|
| `ClassIsland/Assets/` | 通用图片资源 |
| `ClassIsland/Assets/HoYoStickers/` | 表情包贴纸 |
| `ClassIsland/Assets/TutorialImages/` | 教程图片 |

#### 在UI中使用图片

**静态资源引用（编译时确定）：**

```xml
<Image Source="/Assets/LeftIslandDecor.png"
       Stretch="Uniform"
       Height="28"
       VerticalAlignment="Center"
       Margin="0 0 8 0"/>
```

资源路径格式：`avares://ClassIsland/Assets/xxx.png`

**图片显示技巧：**
- `Stretch="None"` - 不拉伸，按原始尺寸显示
- `Stretch="Uniform"` - 保持比例缩放（推荐）
- `Height` / `Width` - 固定高度/宽度，配合 `Uniform` 使用
- `VerticalAlignment="Center"` - 垂直居中对齐

#### 添加装饰性图片到主界面

如果需要在主界面（岛）上添加装饰性图片（如Logo），应该放在 `MainWindowLine` 的内容内部：

**文件**: `MainWindow.axaml`

```xml
<controls:MainWindowLine Grid.Column="1" ...>
    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="Auto"/>
            <ColumnDefinition Width="*"/>
        </Grid.ColumnDefinitions>
        <!-- 装饰图片，放在最左端 -->
        <Image Grid.Column="0"
               Source="/Assets/LeftIslandDecor.png"
               Stretch="Uniform"
               Height="28"
               VerticalAlignment="Center"
               Margin="0 0 8 0"/>
        <!-- 原有组件列表 -->
        <editMode:EditableComponentsListBox Grid.Column="1" ...>
            ...
        </editMode:EditableComponentsListBox>
    </Grid>
</controls:MainWindowLine>
```

**注意事项：**
- ❌ 不要把图片放在窗口最外层（会被渲染到整个屏幕）
- ✅ 把图片放在 `MainWindowLine.Content` 内部
- ✅ 使用 `Grid` + `ColumnDefinitions` 实现左右布局
- ✅ 设置合适的 `Height` 避免图片撑满整个岛
```
---

## Git分支策略

### 官方仓库分支（ClassIsland_Running/）

| 分支 | 说明 | 状态 |
|------|------|------|
| `master` | 主开发分支，当前开发版本 2.1 (Liliya) | 活跃开发 |
| `2.0` | 维护分支，版本 2.0 (Khaslana) | 维护中 |
| `1.7` | 维护分支，版本 1.7 (RyouYamada) | 维护中 |

### 定制开发仓库分支（ClassIsland/）

| 分支 | 说明 | 状态 |
|------|------|------|
| `develop` | 鹿山中学定制版开发分支 | 活跃开发 |

### 分支选择指南

**以维护分支为基础（修复Bug或小幅优化）：**
- 修复稳定版中的Bug
- 对稳定版功能小幅优化

**以 master 为基础（新功能或重构）：**
- 添加新功能
- 代码重构
- 较大改动的贡献

---

## UI定制开发指南

### 图片资源管理

#### 资源存放位置

静态图片资源推荐存放在以下目录：

| 路径 | 用途 |
|------|------|
| `ClassIsland/Assets/` | 通用图片资源 |
| `ClassIsland/Assets/HoYoStickers/` | 表情包贴纸 |
| `ClassIsland/Assets/TutorialImages/` | 教程图片 |

#### 在UI中使用图片

**静态资源引用（编译时确定）：**

```xml
<Image Source="/Assets/LeftIslandDecor.png"
       Stretch="Uniform"
       Height="28"
       VerticalAlignment="Center"
       Margin="0 0 8 0"/>
```

资源路径格式：`avares://ClassIsland/Assets/xxx.png`

**图片显示技巧：**
- `Stretch="None"` - 不拉伸，按原始尺寸显示
- `Stretch="Uniform"` - 保持比例缩放（推荐）
- `Height` / `Width` - 固定高度/宽度，配合 `Uniform` 使用
- `VerticalAlignment="Center"` - 垂直居中对齐

#### 添加装饰性图片到主界面

如果需要在主界面（岛）上添加装饰性图片（如Logo），应该放在 `MainWindowLine` 的内容内部：

**文件**: `MainWindow.axaml`

```xml
<controls:MainWindowLine Grid.Column="1" ...>
    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="Auto"/>
            <ColumnDefinition Width="*"/>
        </Grid.ColumnDefinitions>
        <!-- 装饰图片，放在最左端 -->
        <Image Grid.Column="0"
               Source="/Assets/LeftIslandDecor.png"
               Stretch="Uniform"
               Height="28"
               VerticalAlignment="Center"
               Margin="0 0 8 0"/>
        <!-- 原有组件列表 -->
        <editMode:EditableComponentsListBox Grid.Column="1" ...>
            ...
        </editMode:EditableComponentsListBox>
    </Grid>
</controls:MainWindowLine>
```

**注意事项：**
- ❌ 不要把图片放在窗口最外层（会被渲染到整个屏幕）
- ✅ 把图片放在 `MainWindowLine.Content` 内部
- ✅ 使用 `Grid` + `ColumnDefinitions` 实现左右布局
- ✅ 设置合适的 `Height` 避免图片撑满整个岛

---

## 调试运行说明

### 环境要求

- **.NET SDK 8.0**（必须）
- **IDE**：支持.NET的编辑器（VS Code + C#扩展、Visual Studio、Rider）
- **平台**：Windows 10+, macOS 11+, Linux (X11)

### 本地编译命令

在 ClassIsland 目录下运行：

```powershell
dotnet build ClassIsland.Desktop/ClassIsland.Desktop.csproj -c Debug -p:Platforms_Windows=true -p:Platforms_Linux=false -p:Platforms_MacOs=false
```

编译产物会按编译序号命名输出文件夹：
```
ClassIsland\ClassIsland.Desktop\bin\Debug\build_001\
ClassIsland\ClassIsland.Desktop\bin\Debug\build_002\
...
```

### 热重载开发

```powershell
dotnet watch --project ClassIsland.Desktop/ClassIsland.Desktop.csproj
```

### 启动参数

| 参数 | 说明 |
|------|------|
| `-q`, `--quiet` | 静默启动 |
| `-s`, `--safe` | 安全模式 |
| `-d`, `--diagnostic` | 诊断模式 |
| `-v`, `--verbose` | 启用详细输出 |

---

## 代码规范

### 提交规范

遵循[约定式提交](https://www.conventionalcommits.org/zh-hans/v1.0.0/)：

```
feat: 新功能
fix: Bug修复
docs: 文档更改
style: 代码格式
refactor: 重构
perf: 性能优化
chore: 构建/工具相关
```

### 代码风格

- 使用 `.editorconfig` 规定的风格
- 启用 nullable 引用类型
- 使用异步/等待模式处理异步操作
- 所有注释使用**中文**

### 注释规范

组件和公共类必须添加 XML 文档注释：

```csharp
/// <summary>
/// 组件设置数据模型
/// </summary>
public class MyComponentSettings : ObservableRecipient
{
    /// <summary>
    /// 属性说明<br/>
    /// 0 - 选项1<br/>
    /// 1 - 选项2<br/>
    /// </summary>
    public int MyProperty { get; set; }
}
```

---

## 依赖管理

### 关键依赖

- **Avalonia UI 11.x** - 跨平台UI框架
- **CommunityToolkit.Mvvm** - MVVM工具包
- **FluentAvaloniaUI** - Fluent Design风格控件
- **Grpc.Tools** - RPC通信
- **Sentry** - 错误监控

### NuGet源

项目使用多个NuGet源（使用清华源加速）：
- nuget.org（官方）
- GitHub Package Registry（ClassIsland私有包）

---

## 相关链接

- [ClassIsland官网](https://classisland.tech/)
- [开发文档](https://docs.classisland.tech/dev)
- [GitHub仓库](https://github.com/ClassIsland/ClassIsland)

---

## 常见问题排查 ⭐

### 编译错误

#### 1. `AssemblyInfo.cs` 版本字符串为空错误

**错误信息**：
```
error CS7034: 指定版本字符串 '' 不符合所需格式 - major[.minor[.build[.revision]]]
```

**原因**：根目录的 `AssemblyInfo.cs` 使用了 `GitInfo.Tag` 获取版本号，但仓库没有远程仓库，导致返回空字符串。

**解决方案**：
修改 `Global.props` 文件，移除 `ClassIsland.SimpleGitInfoGenerator` 对根目录 `AssemblyInfo.cs` 的引用，或直接在根目录创建 `AssemblyInfo.cs`：

```xml
<ItemGroup>
    <Compile Include="$(MSBuildThisFileDirectory)AssemblyInfo.cs">
        <LinkBase>Properties</LinkBase>
    </Compile>
</ItemGroup>
```

#### 2. 文件被锁定错误

**错误信息**：
```
error CS2012: 无法打开"ClassIsland.dll"进行写入 - The process cannot access the file because it is being used by another process.
```

**原因**：ClassIsland 程序正在运行，锁定了编译输出文件。

**解决方案**：
1. 关闭正在运行的 ClassIsland 程序
2. 在任务管理器中结束 `ClassIsland.Desktop.exe` 进程
3. 重新编译

#### 3. 组件设置属性变化监听方式错误

**错误表现**：
修改组件设置后，界面没有响应更新。

**原因**：
混淆了 `Settings`（组件自身设置）和 `SettingsService.Settings`（全局设置）的 `ObservableForProperty` 方法。

**解决方案**：
- 监听**组件设置**变化：`Settings.ObservableForProperty(x => x.MyProperty)`
- 监听**全局设置**变化：`SettingsService.Settings.ObservableForProperty(x => x.LastWeatherInfo)`

```csharp
// ✅ 正确：监听组件设置（自定义的设置属性）
_settingsObserver = Settings.ObservableForProperty(x => x.ForecastDateOffset)
    .Subscribe(_ => UpdateForecastInfo());

// ✅ 正确：监听全局设置（天气数据等全局状态）
_observer = SettingsService.Settings.ObservableForProperty(x => x.LastWeatherInfo)
    .Subscribe(_ => UpdateForecastInfo());

// ❌ 错误：混淆了设置来源
_settingsObserver = SettingsService.Settings.ObservableForProperty(x => x.ForecastDateOffset) // 组件设置不在这里！
    .Subscribe(_ => UpdateForecastInfo());
```

#### 4. `Grpc.Tools` / `protoc.exe` 编译错误

**错误信息**：
```
error MSB6006: "protoc.exe"已退出，代码为 268435459
```

**原因**：Protocol Buffers 编译器出错，可能是 NuGet 包损坏或版本问题。

**解决方案**：
```powershell
# 清除 NuGet 缓存并重新还原
dotnet nuget locals all --clear
cd ClassIsland
dotnet restore
dotnet build ClassIsland.Desktop/ClassIsland.Desktop.csproj -c Debug
```

### 开发环境注意事项

#### 1. 本地编译必须在本地终端执行

- **不要**在沙箱环境中编译
- 沙箱环境中的编译输出经常被截断，难以看到完整的错误信息
- 直接在本地 PowerShell 终端中运行编译命令

#### 2. 编译前确保程序已关闭

- 编译前必须关闭正在运行的 ClassIsland 程序
- 确认任务管理器中没有 `ClassIsland.Desktop.exe` 进程

#### 3. 清理后重新编译

遇到奇怪的编译问题时，先清理再重新编译：
```powershell
dotnet clean
dotnet build ClassIsland.Desktop/ClassIsland.Desktop.csproj -c Debug
```

---

## 终端命令执行状态判断规则 ⚠️

**重要规则**：在执行终端命令时，必须根据以下规则判断命令是否执行完成：

### 判断标准

**命令执行完成**的标志：终端最后一行显示类似以下格式的提示符
```
(TraeAI-7) C:\Users\Lenovo.LAPTOP-N9F3B7O8
```
或者
```
定制版\ClassIsland [0:0] $
```

**命令未执行完**：终端最后一行**不显示**上述提示符，例如：
- 显示下载进度条（如 `███ 1024 KB / 14.0 MB`）
- 显示正在运行的日志输出
- 没有任何新输出

### 正确做法

- ❌ **不要**看到命令一启动就认为执行完了
- ❌ **不要**看到输出就认为执行完了
- ✅ **必须**等待终端出现正常的命令提示符后才算执行完成
- ✅ 如果命令还没执行完，使用 `CheckCommandStatus` 工具继续等待检查

### 示例

当执行 `winget install` 安装软件时：
```
正在下载 https://github.com/cli/cli/releases/download/v2.91.0/gh_2.91.0_windows_amd64.msi
  ██▏                             1024 KB / 14.0 MB
```
这种情况下命令**还在执行中**，需要继续等待，不能认为命令已经完成。
