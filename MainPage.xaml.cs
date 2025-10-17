namespace Shaunebu.MAUI.ThemeManager.Client
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }


        private void OnSystem(object sender, EventArgs e)
        {
            ThemeManager.Current.SetTheme(AppTheme.Unspecified);
        }

        private void OnLight(object sender, EventArgs e)
        {
            ThemeManager.Current.SetTheme(AppTheme.Light);
        }

        private void OnDark(object sender, EventArgs e)
        {
            ThemeManager.Current.SetTheme(AppTheme.Dark);
        }

        private void OnToggle(object sender, EventArgs e)
        {
            ThemeManager.Current.ToggleLightDark();
        }

        private void OnCustom(object sender, EventArgs e)
        {
            ThemeManager.Current.ApplyCustomTheme("MyCustom");
        }
    }
}
