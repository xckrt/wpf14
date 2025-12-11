using System;
using System.Collections.Generic;
using System.Text;

namespace wpf12newest.Models
{
    public class UserInterestGroup:ObservableObject
    {
        private int _userId;
        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        private int _InterestGroupId;
        public int InterestGroupId
        {
            get => _InterestGroupId;
            set => SetProperty(ref _InterestGroupId, value);
        }
        private DateTime _joinedAt;
        public DateTime JoinedAt
        {
            get => _joinedAt;
            set => SetProperty(ref _joinedAt, value);
        }
        private bool _isModerator;
        public bool IsModerator
        {
            get => _isModerator;
            set => SetProperty(ref _isModerator, value);
        }
        private User _user;
        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
        private InterestGroup _interestGroup;
        public InterestGroup InterestGroup
        {
            get => _interestGroup;
            set => SetProperty(ref _interestGroup, value);
        }
    }
}
