using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using wpf12newest.Data;
using wpf12newest.Models;

namespace wpf12newest.Services
{
    public class RoleService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public static ObservableCollection<Role> Roles { get; set; } = new();
        public void GetAll()
        {
            var groups = _db.Roles.ToList();
            Roles.Clear();
            foreach (var group in groups)
                Roles.Add(group);
        }
        public int Commit() => _db.SaveChanges();
        public RoleService()
        {
            GetAll();
        }
        public void Add(Role role)
        {
            var _role = new Role
            {
                Title = role.Title,
            };
            _db.Add<Role>(_role);
            Commit();
            Roles.Add(_role);
        }
        public void Remove(Role role)
        {
            _db.Remove<Role>(role);
            if (Commit() > 0)
                if (Roles.Contains(role))
                    Roles.Remove(role);
        }

        public void LoadRelation(Role role, string relation)
        {
            var entry = _db.Entry(role);
            var navigation = entry.Metadata.FindNavigation(relation)
            ?? throw new InvalidOperationException($"Navigation '{relation}' notfound");
            if (navigation.IsCollection)
            {
                entry.Collection(relation).Load();
            }
            else
            {
                entry.Reference(relation).Load();
            }
        }
        public ObservableCollection<User> GetUsersByRole(int roleId)
        {
            var users = _db.Users
                .Include(u => u.Role)
                .Include(u => u.UserProfile)
                .Where(u => u.RoleId == roleId)
                .ToList();

            var result = new ObservableCollection<User>();
            foreach (var user in users)
            {
                result.Add(user);
            }
            return result;
        }
    }
}
