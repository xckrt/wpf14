using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using wpf12newest.Data;
using wpf12newest.Models;

namespace wpf12newest.Services
{
    public class GroupsService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<InterestGroup> Groups { get; set; } = new();

        public GroupsService()
        {
            GetAll();
        }

        public void GetAll()
        {
            var list = _db.InterestGroups
                .Include(g => g.Memberships)
                .ThenInclude(m => m.User)
                .ToList();

            Groups.Clear();
            foreach (var g in list)
                Groups.Add(g);
        }

        public void Add(InterestGroup group)
        {
            _db.InterestGroups.Add(group);
            _db.SaveChanges();
            Groups.Add(group);
        }

        public void Update()
        {
            _db.SaveChanges();
        }

        public void Remove(InterestGroup group)
        {
            _db.InterestGroups.Remove(group);
            _db.SaveChanges();
            Groups.Remove(group);
        }

        public bool IsTitleUnique(string title, int? ignoreId = null)
        {
            return !_db.InterestGroups
                .Any(x => x.Title.ToLower() == title.ToLower()
                       && x.Id != ignoreId);
        }
    }
}
