using wpf12newest.Data;
using wpf12newest.Models;

namespace wpf12newest.Services
{
    public class UserInterestGroupsService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public void Add(UserInterestGroup membership)
        {
            _db.UserInterestGroups.Add(membership);
            _db.SaveChanges();
        }

        public void Remove(UserInterestGroup membership)
        {
            _db.UserInterestGroups.Remove(membership);
            _db.SaveChanges();
        }
    }
}
