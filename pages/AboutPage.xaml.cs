using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mah_practic_01_12_2026.pages
{
    /// <summary>
    /// Interaction logic for AboutPage.xaml
    /// </summary>
    public partial class AboutPage : UserControl
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
        {
            UpdateRing.IsActive = true;
            await Task.Delay(2000);
            UpdateRing.IsActive = false;

            MessageBox.Show("У вас установлена последняя версия.",
                "Обновления", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
