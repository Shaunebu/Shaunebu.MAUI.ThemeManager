using Shaunebu.MAUI.ThemeManager;

namespace Shaunebu.MAUI.ThemeManager.Client;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        var light = Extensions.LoadResourceDictionary<Themes.LightTheme>();
        var dark = Extensions.LoadResourceDictionary<Themes.DarkTheme>();
        var custom = Extensions.LoadResourceDictionary<Themes.SampleCustomTheme>();

        ThemeManager.Current.RegisterTheme("Light", light);
        ThemeManager.Current.RegisterTheme("Dark", dark);
        ThemeManager.Current.RegisterTheme("MyCustom", custom);

        // Merge initial dictionary (light by default)
        Application.Current.Resources.MergedDictionaries.Add(light);

        // Initialize
        ThemeManager.Current.Initialize(AppTheme.Unspecified);


    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}