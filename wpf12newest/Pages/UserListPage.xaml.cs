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
    /// Логика взаимодействия для UserListPage.xaml
    /// </summary>
    public partial class UserListPage : Page
    {
        public UserService service { get; set; } = new();
        public User? SelectedUser { get; set; }

        public UserListPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += UserListPage_Loaded;
        }
        private void UserListPage_Loaded(object sender,RoutedEventArgs e)
        {
            service.GetAll();
        }
        private void AddClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserFormPage());
        }

        

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }

            if (MessageBox.Show("Удалить?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(SelectedUser);
            }
        }

        private void Role_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleList());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupsList());
        }

        private void UserProfileClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new UserProfilePage(SelectedUser));
        }
    }
}
