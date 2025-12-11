using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;

namespace wpf12newest.Pages
{
    public partial class GroupFormPage : Page
    {
        private readonly GroupsService _service = new();
        private InterestGroup _group;
        private bool _isEdit = false;

        public GroupFormPage(InterestGroup? edit = null)
        {
            InitializeComponent();

            _group = edit ?? new InterestGroup();

            if (edit != null)
                _isEdit = true;

            DataContext = _group;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_group.Title))
            {
                MessageBox.Show("Название группы обязательно!");
                return;
            }

            if (!_service.IsTitleUnique(_group.Title, _isEdit ? _group.Id : null))
            {
                MessageBox.Show("Группа с таким названием уже существует!");
                return;
            }

            if (_isEdit)
                _service.Update();
            else
                _service.Add(_group);

            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
