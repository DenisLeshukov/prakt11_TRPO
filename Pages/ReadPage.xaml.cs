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

namespace prakt11_TRPO.Pages
{
    /// <summary>
    /// Логика взаимодействия для ReadPage.xaml
    /// </summary>
    public partial class ReadPage : Page
    {
        public string textfile { get; set; }
        public ReadPage(string content)
        {
            textfile = content;
            InitializeComponent();
            DataContext = this;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
