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
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    /// <summary>
    /// Логика взаимодействия для RoleList.xaml
    /// </summary>
    public partial class RoleList : Page
    {
        public RoleService service { get; set; } = new();
        public Role? current { get; set; } = null;
        public RoleList()
        {
            service.GetAll();
            DataContext = this;
            InitializeComponent();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleForm());
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }

            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(current);
            }
        }
        private void Edit(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                NavigationService.Navigate(new RoleForm(current));
            }
            else
            {
                MessageBox.Show("Выберите роль");
            }
        }
        private void ViewUsers(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите роль для просмотра пользователей!");
                return;
            }

            NavigationService.Navigate(new RoleUsersPage(current));
        }
    }
}

