using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace wpf12newest.Models
{
    public class InterestGroup:ObservableObject
    {
        private ObservableCollection<UserInterestGroup> _memberships;

        public ObservableCollection<UserInterestGroup> Memberships
        {
            get => _memberships;
            set => SetProperty(ref _memberships, value);
        }
        private int _Id;
        public int Id
        {
            get => _Id;
            set => SetProperty(ref _Id, value);
        }

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }
    }
}
