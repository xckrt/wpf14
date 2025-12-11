using System;
using System.Collections.Generic;
using System.Text;

namespace wpf12newest.Models
{
    public class UserProfile : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _avatarUrl = "C:\\Users\\xckrt\\Downloads\\8e218155ee312a2cb1d9603c5d44dc70.jpg";
        public string AvatarUrl
        {
            get => _avatarUrl;
            set => SetProperty(ref _avatarUrl, value);
        }

        private long _phone;
        public long Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        private DateTime _birthday;
        public DateTime Birthday
        {
            get => _birthday;
            set => SetProperty(ref _birthday, value);
        }

        private string _bio;
        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }

        private User _user;
        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        private int _userId;
        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }
    }
}
