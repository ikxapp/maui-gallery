<div align="center">

# .NET MAUI Gallery

[English](README.md) · **简体中文**

一个 iOS 应用里集中展示 53 个 .NET MAUI 示例：全部内置布局、控件、集合视图、图形和页面类型，Blazor Hybrid 与 WebView，以及设备 API（传感器、触感反馈、文字转语音、分享面板、剪贴板、偏好设置、定位）。<br/>
用 C# 和 XAML 编写，基于 .NET 11。在 Windows 上用 [KXBuild](https://github.com/kxbuild/kxbuild) 即可编译、调试并热重载到 iPhone 上运行。

<img src="docs/screenshots/home.png" width="280" alt=".NET MAUI Gallery 运行在 iPhone 上" />

</div>

## 包含内容

| 分类 | 示例 |
|---|---|
| **布局 Layouts** | AbsoluteLayout、Border、ContentView、FlexLayout、Grid、HorizontalStackLayout、RelativeLayout、ScrollView、StackLayout、VerticalStackLayout |
| **输入 Input** | Button、CheckBox、DatePicker、Editor、Entry、ImageButton、Picker、RadioButton、SearchBar、Slider、Stepper、Switch、TimePicker |
| **展示 Display** | ActivityIndicator、BoxView、Image、Label、ProgressBar |
| **集合 Collections** | CarouselView、CollectionView、IndicatorView、RefreshView、SwipeView |
| **图形 Shapes & graphics** | Ellipse、GraphicsView（用 `IDrawable` 绘制的指针时钟）、Line、Path、Polygon、Polyline、Rectangle |
| **页面 Pages** | ContentPage、FlyoutPage、NavigationPage、TabbedPage |
| **Web** | BlazorWebView（在应用里运行 Razor 组件）、WebView |
| **设备 Device** | Device & App Info（`DeviceInfo`、`AppInfo`、`DeviceDisplay`、`Battery`、`Connectivity`）、Sensors（加速度计小球、陀螺仪、指南针）、Haptics（`HapticFeedback`、`Vibration`）、Text to Speech（语音、音调、音量）、Share & Clipboard（分享文字和文件、`Clipboard`、`Browser`）、Preferences（`Preferences` 和 `AppDataDirectory` 里的文件，重启后仍在）、Geolocation（`Permissions`、`Geolocation`、`Geocoding`） |

首页支持搜索和按分类筛选，所有页面跟随系统浅色 / 深色模式。

<img src="docs/screenshots/demos.png" alt="示例截图" />

基于 .NET 11 和 .NET MAUI 11.0.10，最低支持 iOS 15。

## 在 iPhone 上运行

在 Windows 上准备好以下几项。

1. 安装 KXBuild（[安装说明](https://github.com/kxbuild/kxbuild/blob/main/README_zh.md)），并配置好[签名](https://github.com/kxbuild/kxbuild/blob/main/README_zh.md)。
2. 安装 [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) 和 MAUI iOS 工作负载：`dotnet workload install maui-ios`。
3. 装好或升级 .NET SDK 后执行一次 `kxbuild doctor`，它会让 .NET 的 iOS 工作负载改用 KXBuild 编译和签名。

然后用 USB 连上 iPhone：

```shell
git clone https://github.com/kxbuild/maui-gallery.git
cd maui-gallery/MauiGallery

# 列出已连接的 iPhone 及其 UDID
dotnet run --list-devices

# 编译，安装到 iPhone 并启动
dotnet run --device <UDID>
```

第一次编译要下载 MAUI 的 NuGet 包，比之后的编译慢一些。

Bundle ID 是 `com.kxbuild.mauigallery`。如果你的描述文件不包含它，修改 [MauiGallery.csproj](MauiGallery/MauiGallery.csproj) 里的 `ApplicationId`，或者每条命令都加上 `-p:ApplicationId=com.yourcompany.mauigallery`。

### 热重载

```shell
dotnet watch --device <UDID>
```

应用在 iPhone 上启动后，保存对 `.cs` 文件的修改，改动会直接应用到正在运行的应用，不用重启。

### 启动后直接打开某个示例

启动参数传入 `-demo` 加示例名（去掉空格），例如 `-demo sensors`、`-demo collectionview`。全部示例名见 [ControlCatalog.cs](MauiGallery/Models/ControlCatalog.cs)。

### App Store 安装包

```shell
dotnet publish -c Release
```

签好名的 `.ipa` 生成在 `MauiGallery/bin/Release/net11.0-ios/ios-arm64/publish/` 下。

### 在 VS Code 里开发

安装 KXBuild 扩展，打开本目录，在 KXBuild 视图里选中 iPhone 后按 F5，即可编译、安装并断点调试。**KXBuild: Hot Reload (.NET)** 命令会替你启动 `dotnet watch`。

## 目录结构

```
MauiGallery/
  MauiGallery.csproj        只面向 iOS 的 MAUI 工程（net11.0-ios、ios-arm64）
  MauiProgram.cs            字体、Blazor WebView 和服务注册
  App.xaml                  主题资源
  Models/ControlCatalog.cs  示例列表及其分类
  Views/XAML/               每个示例一个页面（XAML + 代码）
  Pages/、Shared/、wwwroot/ Blazor Hybrid 示例
  Resources/                样式、颜色、字体、图片、应用图标、启动画面
  Platforms/iOS/            AppDelegate、Info.plist
```

新增示例：在 `Views/XAML` 下加一个页面，再在 `ControlCatalog.Controls` 里加一项。

## 相关仓库

- [**KXBuild**](https://github.com/kxbuild/kxbuild)：在 Windows、Linux、macOS 上编译、运行、发布 iOS App 的命令行工具和 VS Code 插件
- [SwiftUI Gallery](https://github.com/kxbuild/swift-gallery)：15 个面向 iOS 17 的 SwiftUI 示例
- [UIKit Gallery（Objective-C）](https://github.com/kxbuild/objc-gallery)：14 个 Objective-C 编写的 UIKit 示例，所有视图都在代码里创建
- [Flutter Gallery](https://github.com/kxbuild/flutter-gallery)：Material 与 Cupertino 组件，外加四个完整示例应用
- [React Native Gallery](https://github.com/kxbuild/react-native-gallery)：16 个 React Native 内置组件与 API 示例
- [Expo Gallery](https://github.com/kxbuild/expo-gallery)：22 个 Expo SDK 模块：相机、传感器、定位、SQLite 等
- [Kotlin Multiplatform Gallery](https://github.com/kxbuild/kotlin-multiplatform-gallery)：21 个 Compose Multiplatform 示例，界面为共享的 Kotlin 代码
- [Godot Gallery](https://github.com/kxbuild/godot-gallery)：10 个 Godot 4 示例，导出为 iOS 工程
- [Unity Gallery](https://github.com/kxbuild/unity-gallery)：10 个 Unity 6 示例，导出为 iOS 工程
- [KXBuild 应用模板](https://github.com/kxbuild/kxbuild-app-templates)：`kxbuild project create` 和 `add-target` 使用的项目与 target 模板，欢迎贡献

## 来源与许可证

布局、控件、页面和 Web 示例来自 Microsoft 的 [.NET MAUI Control Gallery 示例](https://github.com/dotnet/maui-samples/tree/main/11.0/UserInterface/ControlGallery)。本仓库把它改成只面向 iOS 的应用，并新增了设备类示例和 `-demo` 启动参数。

MIT，见 [LICENSE](LICENSE)。内置的字体和图片沿用各自的许可证：Inter（SIL OFL）、Material Icons（Apache 2.0）、Fluent Emoji（MIT），许可证文件在 `MauiGallery/Resources` 下，并随应用一起打包。.NET MAUI 是 Microsoft Corporation 的商标。iOS 是 Apple Inc. 的商标。
