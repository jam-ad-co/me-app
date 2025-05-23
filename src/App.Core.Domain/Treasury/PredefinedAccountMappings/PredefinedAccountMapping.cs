//using App.Core.Domain.Accounting.DetailedAccounts;
//using App.Core.Domain.Entites;

//namespace App.Core.Domain.Treasury.PredefinedAccountMappings
//{
//    public class PredefinedAccountMapping : AuditableVersionedApplicationAggregateRoot<PredefinedAccountMapping, short>
//    {
//        public string Title { get; set; }
//        public FinancialTransactionType TransactionType { get; set; }
//        public InstrumentType InstrumentType { get; set; }
//        public short SubsidiaryAccountId { get; set; }
        
//        /// <summary>
//        /// نوع حساب تفصیلی برای ابزار پرداخت انتخاب شده
//        /// </summary>
//        public DetailedAccountType DetailedAccountType { get; set; }
//        public bool IsActive { get; set; }
//    }

//    public enum FinancialTransactionType 
//    {
//        Receipt = 1,
//        Payment = 2
//    }

//    public enum InstrumentType 
//    {
//        Cash = 1,
//        Cheque = 2,
//    }
//}
