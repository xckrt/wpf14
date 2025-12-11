using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using wpf12newest.Data;
using wpf12newest.Models;

namespace wpf12newest.Services
{
    public class UserService
    {

        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            GetAll();
        }
        public int Commit() => _db.SaveChanges();

        public void Add(User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId,

                UserProfile = new UserProfile
                {
                    AvatarUrl = user.UserProfile?.AvatarUrl ?? "",
                    Phone = user.UserProfile?.Phone ?? 0,
                    Birthday = user.UserProfile?.Birthday ?? DateTime.Now,
                    Bio = user.UserProfile?.Bio ?? ""
                }
            };

            _db.Users.Add(_user);
            Commit();
            Users.Add(_user);

        }
        public void GetAll()
        {
            var list = _db.Users
                .Include(u => u.Role)
                .Include(u => u.UserProfile)
                .Include(u => u.UserInterestGroups)
                    .ThenInclude(m => m.InterestGroup)
                .ToList();

            Users.Clear();
            foreach (var u in list)
                Users.Add(u);
        }
        public User GetById(int id)
        {
            return _db.Users
                .Include(u => u.Role)
                .Include(u => u.UserProfile)
                .Include(u => u.UserInterestGroups)
                    .ThenInclude(m => m.InterestGroup)
                .FirstOrDefault(u => u.Id == id);
        }
        public bool IsLoginUnique(string login, int? ignoreId = null)
        {
            return !_db.Users.Any(x => x.Login.ToLower() == login.ToLower() && x.Id != ignoreId);
        }
        public bool IsEmailUnique(string email, int? ignoreId = null)
        {
            return !_db.Users.Any(x => x.Email.ToLower() == email.ToLower() && x.Id != ignoreId);
        }
        public void Remove(User user)
        {
            _db.Remove<User>(user);
            if (Commit() > 0)
                if (Users.Contains(user))
                    Users.Remove(user);
        }
        public void Update(User updatedUser)
        {
            var user = _db.Users.FirstOrDefault(x => x.Id == updatedUser.Id);

            if (user == null)
                return;

        
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Login = updatedUser.Login;
            user.Password = updatedUser.Password;
            user.CreatedAt = updatedUser.CreatedAt;

            Commit();
            GetAll();
        }
    }
}
