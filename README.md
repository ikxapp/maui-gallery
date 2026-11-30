<div align="center">

# .NET MAUI Gallery

**English** · [简体中文](README_zh.md)

53 .NET MAUI demos in one iOS app: every built-in layout, control, collection, shape and page type, Blazor Hybrid and WebView, plus device APIs (sensors, haptics, text to speech, share sheet, clipboard, preferences, geolocation).<br/>
Written in C# and XAML on .NET 11. Build, debug and hot reload it on iPhone from Windows with [KXBuild](https://github.com/kxbuild/kxbuild).

<img src="docs/screenshots/home.png" width="280" alt=".NET MAUI Gallery on iPhone" />

</div>

## What's inside

| Section | Demos |
|---|---|
| **Layouts** | AbsoluteLayout, Border, ContentView, FlexLayout, Grid, HorizontalStackLayout, RelativeLayout, ScrollView, StackLayout, VerticalStackLayout |
| **Input** | Button, CheckBox, DatePicker, Editor, Entry, ImageButton, Picker, RadioButton, SearchBar, Slider, Stepper, Switch, TimePicker |
| **Display** | ActivityIndicator, BoxView, Image, Label, ProgressBar |
| **Collections** | CarouselView, CollectionView, IndicatorView, RefreshView, SwipeView |
| **Shapes & graphics** | Ellipse, GraphicsView (an analog clock drawn with `IDrawable`), Line, Path, Polygon, Polyline, Rectangle |
| **Pages** | ContentPage, FlyoutPage, NavigationPage, TabbedPage |
| **Web** | BlazorWebView (Razor components inside the app), WebView |
| **Device** | Device & App Info (`DeviceInfo`, `AppInfo`, `DeviceDisplay`, `Battery`, `Connectivity`), Sensors (accelerometer ball, gyroscope, compass), Haptics (`HapticFeedback`, `Vibration`), Text to Speech (voices, pitch, volume), Share & Clipboard (share text and files, `Clipboard`, `Browser`), Preferences (`Preferences` and a file in `AppDataDirectory`, kept across launches), Geolocation (`Permissions`, `Geolocation`, `Geocoding`) |

The home screen has search and category filters, and every page follows the system light / dark mode.

<img src="docs/screenshots/demos.png" alt="Demo screens" />

Built with .NET 11 and .NET MAUI 11.0.10. Targets iOS 15 and later.

## Run it on an iPhone

You need on Windows:

1. KXBuild installed ([install guide](https://github.com/kxbuild/kxbuild#-install)) and [signing](https://github.com/kxbuild/kxbuild#-signing) set up.
2. The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and the MAUI iOS workload: `dotnet workload install maui-ios`.
3. `kxbuild doctor` run once after installing or updating the .NET SDK. It sets the .NET iOS workload up to build and sign with KXBuild.

Then, with the iPhone connected over USB:

```shell
git clone https://github.com/kxbuild/maui-gallery.git
cd maui-gallery/MauiGallery

# The connected iPhones and their UDIDs
dotnet run --list-devices

# Build, install on the iPhone and launch it
dotnet run --device <UDID>
```

The first build downloads the MAUI NuGet packages and takes longer than the ones after it.

The bundle identifier is `com.kxbuild.mauigallery`. If your provisioning profile does not cover it, change `ApplicationId` in [MauiGallery.csproj](MauiGallery/MauiGallery.csproj), or pass your own on each command: `-p:ApplicationId=com.yourcompany.mauigallery`.

### Hot reload

```shell
dotnet watch --device <UDID>
```

The app starts on the iPhone; save a change to a `.cs` file and it is applied to the running app without a restart.

### Open one demo right away

Pass `-demo` and the demo's name without spaces as launch arguments, for example `-demo sensors` or `-demo collectionview`. The names are listed in [ControlCatalog.cs](MauiGallery/Models/ControlCatalog.cs).

### App Store build

```shell
dotnet publish -c Release
```

The signed `.ipa` is written to `MauiGallery/bin/Release/net11.0-ios/ios-arm64/publish/`.

### In VS Code

Install the KXBuild extension and open this folder. Pick the iPhone in the KXBuild view and press F5 to build, install and debug with breakpoints. **KXBuild: Hot Reload (.NET)** starts `dotnet watch` for you.

## Project layout

```
MauiGallery/
  MauiGallery.csproj        iOS-only MAUI project (net11.0-ios, ios-arm64)
  MauiProgram.cs            fonts, Blazor WebView and services
  App.xaml                  theme resources
  Models/ControlCatalog.cs  the list of demos and their categories
  Views/XAML/               one page per demo (XAML + code-behind)
  Pages/, Shared/, wwwroot/ the Blazor Hybrid sample
  Resources/                styles, colors, fonts, images, app icon, splash screen
  Platforms/iOS/            AppDelegate, Info.plist
```

To add a demo, add a page under `Views/XAML` and an entry to `ControlCatalog.Controls`.

## Related repositories

- [**KXBuild**](https://github.com/kxbuild/kxbuild): build, run and publish iOS apps from Windows, Linux or macOS, on the command line or in VS Code
- [SwiftUI Gallery](https://github.com/kxbuild/swift-gallery): 15 SwiftUI demos for iOS 17
- [UIKit Gallery (Objective-C)](https://github.com/kxbuild/objc-gallery): 14 UIKit demos in Objective-C, every view built in code
- [Flutter Gallery](https://github.com/kxbuild/flutter-gallery): Material and Cupertino widgets plus four complete sample apps
- [React Native Gallery](https://github.com/kxbuild/react-native-gallery): 16 demos of React Native's built-in components and APIs
- [Expo Gallery](https://github.com/kxbuild/expo-gallery): 22 Expo SDK modules: camera, sensors, location, SQLite and more
- [Kotlin Multiplatform Gallery](https://github.com/kxbuild/kotlin-multiplatform-gallery): 21 Compose Multiplatform demos with shared Kotlin UI
- [Godot Gallery](https://github.com/kxbuild/godot-gallery): 10 Godot 4 demos exported to iOS
- [Unity Gallery](https://github.com/kxbuild/unity-gallery): 10 Unity 6 demos exported to iOS
- [KXBuild App Templates](https://github.com/kxbuild/kxbuild-app-templates): Project and target templates for `kxbuild project create` and `add-target`

## Credits and license

The layout, control, page and web demos come from the [.NET MAUI Control Gallery sample](https://github.com/dotnet/maui-samples/tree/main/11.0/UserInterface/ControlGallery) by Microsoft. This repository makes it an iOS-only app and adds the Device demos and the `-demo` launch argument.

MIT. See [LICENSE](LICENSE). The bundled fonts and images keep their own licenses: Inter (SIL OFL), Material Icons (Apache 2.0), Fluent Emoji (MIT); the license files are in `MauiGallery/Resources` and ship inside the app. .NET MAUI is a trademark of Microsoft Corporation. iOS is a trademark of Apple Inc.
