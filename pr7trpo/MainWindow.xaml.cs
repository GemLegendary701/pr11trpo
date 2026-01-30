using pr7trpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr7trpo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.LoginPage());
        }
        private void LightThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Apply("DefaultColors.xaml");

        }
        private void DarkThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Apply("DarkTheme.xaml");
        }
    }
}