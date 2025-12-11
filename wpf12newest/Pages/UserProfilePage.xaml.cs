using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    public partial class UserProfilePage : Page
    {
        public User User { get; set; }

        public UserProfilePage(User user)
        {
            InitializeComponent();
            User = user;
            DataContext = this;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserFormPage(User));
        }
    }
}
