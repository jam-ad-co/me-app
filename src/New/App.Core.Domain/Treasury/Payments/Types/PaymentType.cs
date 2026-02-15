using App.Core.Domain.Common.DetailAccounts;
using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.Payments.Types
{
    public abstract class PaymentType : IEnum
    {
        public static PaymentType FromId(int id)
        {
            return id switch
            {
                1 => LiabilityPaymentType.Instance,
                2 => ExpensePaymentType.Instance,
                3 => OpeningPaymentType.Instance,
                _ => throw new InvalidOperationException($"Unknown state {id}")
            };
        }

        public abstract int Id { get; }
        public abstract string Name { get; }
        public abstract string Title { get; }
        protected abstract DetailAccountType AllawedDetailAccountType { get; }

        public virtual bool CanHaveCash() => false;
        public virtual bool CanHaveCheck() => false;
        public virtual bool CanHaveBankTransfer() => false;
        public virtual bool CanHaveCheckEndorsement() => false;
        public virtual bool DetailAccountTypeAllows(DetailAccountType detailAccountType)
        {
            return AllawedDetailAccountType == detailAccountType;
        }
    }
}
