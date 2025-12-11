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
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    /// <summary>
    /// Логика взаимодействия для RoleUsersPage.xaml
    /// </summary>
    public partial class RoleUsersPage : Page
    {
        private Role _role;
        private UserService _userService;
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public string RoleTitle => $"Роль: {_role?.Title ?? "Неизвестно"}";

        public RoleUsersPage(Role role)
        {
            InitializeComponent();
            _role = role;
            _userService = new UserService();

            DataContext = this;
            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();

            var roleUsers = _userService.Users.Where(u => u.RoleId == _role.RoleId).ToList();

            foreach (var user in roleUsers)
            {
                Users.Add(user);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _userService.GetAll();
            LoadUsers();
        }
    }
}
