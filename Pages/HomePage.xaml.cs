using prakt11_TRPO.Classes;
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
    /// Логика взаимодействия для HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public List<string> files { get; set; } = new List<string>();
        public User _user { get; set; } = new User();
        public DocumentAccessFacade facade;
        public HomePage()
        {
            InitializeComponent();
            facade = new DocumentAccessFacade(_user);
            DataContext = this;
        }

        private void Open(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog dialog = new();
            dialog.Multiselect = false;
            bool? result = dialog.ShowDialog();

            if(result == true)
            {
                string fullPathToFolder = dialog.FolderName;
                files = facade.GetListFiles(fullPathToFolder);
            }
               
        }

    }
}
