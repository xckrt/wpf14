using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    public partial class GroupsList : Page
    {
        public GroupsService service { get; set; } = new();
        public InterestGroup? SelectedGroup { get; set; }

        public GroupsList()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += GroupsList_Loaded;
        }
        public void GroupsList_Loaded(object sender, RoutedEventArgs e)
        {
            service.GetAll();
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupFormPage());
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            NavigationService.Navigate(new GroupFormPage(SelectedGroup));
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            if (MessageBox.Show("Удалить группу?", "Удаление", MessageBoxButton.YesNo)
                == MessageBoxResult.Yes)
            {
                service.Remove(SelectedGroup);
            }
        }

        private void Members_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            NavigationService.Navigate(new GroupMembersPage(SelectedGroup));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
