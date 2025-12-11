using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using wpf12newest.Models;
using wpf12newest.Services;
using Microsoft.Win32;
namespace wpf12newest.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserFormPage.xaml
    /// </summary>
    public partial class UserFormPage : Page
    {
        private readonly UserService _service = new UserService();
        
        private User _user = new();
        public int defaultRole = BaseDbService.Instance.Context.Roles.First(r => r.Title.ToLower() == "пользователь").RoleId;
        private User _newestUser;
        private bool _isEdit = false;

        public UserFormPage(User? editUser = null)
        {
            InitializeComponent();

            if (editUser != null)
            {
                _user = editUser;
                _newestUser = _service.Users.FirstOrDefault(u => u.Id == editUser.Id);
                _isEdit = true;

                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }
            }
            else
            {
                _user.UserProfile = new UserProfile();
            }

            DataContext = _user;
        }

        private void PickAvatar_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                _user.UserProfile.AvatarUrl = dialog.FileName;
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(!IsValid(this) && !_isEdit)
                {
                    MessageBox.Show("Пожалуйста, исправьте ошибки в полях ввода (выделены красным).",
                            "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; 
                }
                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }

                if (_isEdit && _newestUser != null)
                {
                    
                    _newestUser.Login = _user.Login;
                    _newestUser.Name = _user.Name;
                    _newestUser.Email = _user.Email;
                    _newestUser.Password = _user.Password;
                    _newestUser.CreatedAt = _user.CreatedAt;
                    _newestUser.RoleId = _user.RoleId;

                    
                    if (_newestUser.UserProfile == null)
                    {
                        _newestUser.UserProfile = new UserProfile();
                    }
                    _newestUser.UserProfile.AvatarUrl = _user.UserProfile.AvatarUrl;
                    _newestUser.UserProfile.Phone = _user.UserProfile.Phone;
                    _newestUser.UserProfile.Birthday = _user.UserProfile.Birthday;
                    _newestUser.UserProfile.Bio = _user.UserProfile.Bio;

                    _service.Commit();
                    MessageBox.Show("Данные успешно обновлены!");
                }
                else
                {
                   
                    _service.Add(_user);
                    MessageBox.Show("Пользователь успешно добавлен!");
                }
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nДетали: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool IsValid(DependencyObject parent)
        {

            if (System.Windows.Controls.Validation.GetHasError(parent))
                return false;


            foreach (object child in LogicalTreeHelper.GetChildren(parent))
            {
                if (child is DependencyObject dependencyObject)
                {
                    if (!IsValid(dependencyObject)) return false;
                }
            }
            return true;
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

       


    }
}
