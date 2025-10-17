# Shaunebu.MAUI.ThemeManager 📘


**A lightweight, singleton-based theme manager for .NET MAUI applications**.  

It allows you to switch between **Light, Dark, System, and custom themes** using `ResourceDictionaries`, supports **dynamic resource updates**, and persists the selected theme using `Preferences`.

![NuGet Version](https://img.shields.io/nuget/v/Shaunebu.MAUI.ThemeManager?color=blue&label=NuGet)

![NET Support](https://img.shields.io/badge/.NET%20-%3E%3D8.0-blueviolet) ![NET Support](https://img.shields.io/badge/.NET%20CORE-%3E%3D3.1-blueviolet) ![NET Support](https://img.shields.io/badge/.NET%20MAUI-%3E%3D%208.0-blueviolet) [![Support](https://img.shields.io/badge/support-buy%20me%20a%20coffee-FFDD00)](https://buymeacoffee.com/jcz65te)


---

## Features

- Switch **Light / Dark / System** themes dynamically.
- Register and apply **custom themes** with `ResourceDictionary`.
- Automatically **removes previous theme dictionaries** when a new one is applied.
- Persists theme selection across app sessions using **Preferences**.
- Exposes `ThemeChanged` event for reacting to theme changes.
- Automatically handles **system theme changes**.
- Fully compatible with **DynamicResource** for live UI updates.

---

## Installation

1. Copy the `ThemeManager` folder into your MAUI project.  
2. Add namespace references:

```csharp
using Shaunebu.MAUI.ThemeManager;
```
3. Include your theme ResourceDictionaries in the project.

## Initialization
Load your ResourceDictionaries and register them:

```csharp
var light = Extensions.LoadResourceDictionary<Themes.LightTheme>();
var dark = Extensions.LoadResourceDictionary<Themes.DarkTheme>();
var custom = Extensions.LoadResourceDictionary<Themes.SampleCustomTheme>();

ThemeManager.Current.RegisterTheme("Light", light);
ThemeManager.Current.RegisterTheme("Dark", dark);
ThemeManager.Current.RegisterTheme("MyCustom", custom);

// Merge initial theme (Light by default)
Application.Current.Resources.MergedDictionaries.Add(light);

// Initialize ThemeManager
ThemeManager.Current.Initialize(AppTheme.Unspecified);
```

## Applying Themes
Light / Dark / System
```csharp
ThemeManager.Current.SetTheme(AppTheme.Light);
ThemeManager.Current.SetTheme(AppTheme.Dark);
ThemeManager.Current.SetTheme(AppTheme.Unspecified); // follows system theme
```

Custom Themes
```csharp
ThemeManager.Current.ApplyCustomTheme("MyCustom");
```

Toggle Light / Dark Quickly
```csharp
ThemeManager.Current.ToggleLightDark();
```

## XAML Usage
Define your resources in ResourceDictionary files:

```xml
<ResourceDictionary
    x:Class="Shaunebu.MAUI.ThemeManager.Themes.DarkTheme"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">

    <Color x:Key="PrimaryColor">Yellow</Color>
    <Color x:Key="BackgroundColor">Red</Color>
    <Color x:Key="TextColor">Gray</Color>

    <SolidColorBrush x:Key="PrimaryBrush" Color="{StaticResource PrimaryColor}" />
    <SolidColorBrush x:Key="BackgroundBrush" Color="{StaticResource BackgroundColor}" />
    <SolidColorBrush x:Key="TextBrush" Color="{StaticResource TextColor}" />
</ResourceDictionary>
```

Bind dynamically in XAML:

```xml
<VerticalStackLayout Padding="30,0" Spacing="25">
    <Label Text="Hello" TextColor="{DynamicResource TextColor}" BackgroundColor="{DynamicResource BackgroundColor}" />
    <Button Background="{DynamicResource PrimaryBrush}" Text="Click" />
</VerticalStackLayout>
```

## API Reference
-------------

### Class: `ThemeManager`

#### Properties

| Name | Type | Description |
| --- | --- | --- |
| `Current` | `ThemeManager` | Singleton instance of the ThemeManager. |
| `CurrentTheme` | `AppTheme` | Currently applied system theme (Light, Dark, Unspecified). |
| `CurrentAppliedThemeName` | `string?` | Name of the currently applied dictionary (Light, Dark, or Custom). |

#### Events

| Name | Type | Description |
| --- | --- | --- |
| `ThemeChanged` | `EventHandler<AppTheme>` | Raised when the theme changes. |

#### Methods

| Method | Parameters | Description |
| --- | --- | --- |
| `RegisterTheme(string name, ResourceDictionary dictionary)` | `name`: Theme name  <br>`dictionary`: Loaded ResourceDictionary | Registers a theme dictionary (Light, Dark, or custom). |
| `Initialize(AppTheme defaultTheme = AppTheme.Unspecified)` | `defaultTheme`: Optional default theme | Initializes the ThemeManager and applies saved preference or system theme. |
| `SetTheme(AppTheme theme, bool persist = true)` | `theme`: Light/Dark/Unspecified  <br>`persist`: Whether to save preference | Applies a system theme. Automatically merges Light/Dark dictionaries if registered. |
| `ToggleLightDark(bool persist = true)` | `persist`: Whether to save preference | Toggles between Light and Dark themes. |
| `ApplyCustomTheme(string name, bool persist = true)` | `name`: Custom theme name  <br>`persist`: Whether to save preference | Applies a registered custom theme. |

## System Theme Awareness
When using `AppTheme.Unspecified`:
*   The manager listens to `Application.Current.RequestedThemeChanged`.
    
*   Automatically applies the **Light or Dark dictionary** corresponding to the system theme.
    
*   Works seamlessly with `DynamicResource` for live UI updates.

Example Usage in Buttons
```csharp
private void OnSystem(object sender, EventArgs e) => ThemeManager.Current.SetTheme(AppTheme.Unspecified);
private void OnLight(object sender, EventArgs e) => ThemeManager.Current.SetTheme(AppTheme.Light);
private void OnDark(object sender, EventArgs e) => ThemeManager.Current.SetTheme(AppTheme.Dark);
private void OnToggle(object sender, EventArgs e) => ThemeManager.Current.ToggleLightDark();
private void OnCustom(object sender, EventArgs e) => ThemeManager.Current.ApplyCustomTheme("MyCustom");
```


Notes
-----

*   Use **`DynamicResource`** bindings for all colors and brushes to ensure UI updates automatically.
    
*   Labels don’t respond to `Brush` changes on `Background`; use `BackgroundColor` or a `Frame` wrapper.
    
*   All themes (Light/Dark/Custom) must be registered before applying.

