//using App.Core.Domain.Accounting.DetailedAccounts.Entites;
//using App.Core.Domain.Entites;

//namespace App.Core.Domain.Accounting.DetailedAccounts
//{
//    public class DetailedAccount : VersionedApplicationAggregateRoot<DetailedAccount, string>
//    {
//        public DetailedAccount(string id, string code, string title, DetailedAccountType type, bool isActive)
//        {
//            Id = id;
//            Code = code;
//            Title = title;
//            Type = type;
//            IsActive = isActive;

//            RaiseCreatedEvent();
//        }

//        public string Code { get; private set; }
//        public string Title { get; private set; }
//        public DetailedAccountType Type { get; private set; }
//        public bool IsActive { get; private set; }

//        public void Update(string code, string title, DetailedAccountType type, bool isActive)
//        {
//            Code = code;
//            Title = title;
//            Type = type;
//            IsActive = isActive;

//            RaiseUpdatedEvent();
//        }

//        public void Delete()
//        {
//            RaiseDeletedEvent();
//        }
//    }
//}
