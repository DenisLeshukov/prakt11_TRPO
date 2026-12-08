using prakt11_TRPO.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private string selectedFolder = string.Empty;
        public ObservableCollection<string> files { get; set; } = new ObservableCollection<string>();
        public User _user { get; set; } = new User();
        public DocumentAccessFacade facade;
        public string selectedItem { get; set; }
        public HomePage()
        {
            InitializeComponent();
            
            
            DataContext = this;
        }

        private void Open(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(_user.Role))
            {
                MessageBox.Show("Выберите роль");
                return; 
            }
            facade = new DocumentAccessFacade(_user);
            Microsoft.Win32.OpenFolderDialog dialog = new();
            dialog.Multiselect = false;
            bool? result = dialog.ShowDialog();

            if(result == true)
            {
                selectedFolder = dialog.FolderName;

                var filenames = facade.GetListFiles(selectedFolder);
                files.Clear();
                foreach (var file in filenames) {
                    files.Add(file);
                }
            }
               
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItem))
            {
                return;
            }
            string fullPath = System.IO.Path.Combine(selectedFolder, selectedItem);
            var content = facade.Open(fullPath);
            if (content is null)
            {
                MessageBox.Show($"Нет доступа к файлу");
                return;
            }
            NavigationService.Navigate(new ReadPage(content));
        }
    }
}
