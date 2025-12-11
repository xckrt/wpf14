using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace wpf12newest.Models
{
    public class Role : ObservableObject
    {
        private ObservableCollection<User> _user;
        public ObservableCollection<User> Users
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        private int _roleId;
        public int RoleId
        {
            get => _roleId;
            set => SetProperty(ref _roleId, value);
        }

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
    }
}
