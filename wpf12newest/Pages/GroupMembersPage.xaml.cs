using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    public partial class GroupMembersPage : Page
    {
        private InterestGroup _group;
        private UserInterestGroupsService _service = new();

        public ObservableCollection<UserInterestGroup> Members { get; set; } = new();

        public string GroupTitle => $"Группа: {_group.Title}";

        public UserInterestGroup? Selected { get; set; }

        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            DataContext = this;
            Loaded += GroupMembersPage_Loaded;
        }

        private void GroupMembersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMembers();
        }
        private void LoadMembers()
        {
            Members.Clear();
            foreach (var m in _group.Memberships)
                Members.Add(m);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserToGroupPage(_group));
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (Selected == null)
            {
                MessageBox.Show("Выберите участника!");
                return;
            }

            if (MessageBox.Show("Удалить участника?", "Удаление", MessageBoxButton.YesNo)
                == MessageBoxResult.Yes)
            {
                _service.Remove(Selected);
                _group.Memberships.Remove(Selected);
                Members.Remove(Selected);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new UserProfilePage(Selected.User));
        }
    }
}
