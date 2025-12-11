using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    public partial class AddUserToGroupPage : Page
    {
        private InterestGroup _group;
        private UserService _userService = new();
        private UserInterestGroupsService _service = new();

        public ObservableCollection<User> Users { get; set; } = new();

        public User SelectedUser { get; set; }
        public DateTime SelectedDate { get; set; } = DateTime.Now;
        public bool IsModerator { get; set; }

        public AddUserToGroupPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;

            DataContext = this;

            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();

            foreach (var u in _userService.Users)
            {
                if (!_group.Memberships.Any(m => m.UserId == u.Id))
                    Users.Add(u);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            var membership = new UserInterestGroup
            {
                UserId = SelectedUser.Id,
                InterestGroupId = _group.Id,
                JoinedAt = SelectedDate,
                IsModerator = IsModerator,
                User = SelectedUser
            };

            _service.Add(membership);
            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
