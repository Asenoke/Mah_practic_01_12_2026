using ControlzEx.Theming;
using Mah_practic_01_12_2026.pages;
using MahApps.Metro.Controls;
using System.Windows;

namespace Mah_practic_01_12_2026
{
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new DownloadsPage();
        }

        private void BtnDownloads_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DownloadsPage();
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new SettingsPage();
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new AboutPage();
        }

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            var current = ThemeManager.Current.DetectTheme(Application.Current);
            var target = current?.BaseColorScheme == "Dark" ? "Light.Purple" : "Dark.Purple";
            ThemeManager.Current.ChangeTheme(Application.Current, target);
        }
    }
}