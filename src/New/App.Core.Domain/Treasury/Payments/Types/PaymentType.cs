using App.Core.Domain.Common.DetailAccounts;
using App.Framework.Extensions.Enums;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.Payments.Types
{
    public abstract class PaymentType : IEnum
    {
        public static PaymentType FromId(int id)
        {
            return id switch
            {
                1 => Liability.Instance,
                2 => Expense.Instance,
                3 => Opening.Instance,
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
        public virtual void EnsureDetailAccountAllows(DetailAccount detailAccount)
        {
            if(detailAccount.Type != AllawedDetailAccountType)
                throw new BusinessException($"امکان ثبت حواله پرداخت از نوع {Title} برای طرف حساب از نوع {detailAccount.Type.Title()} وجود ندارد.");
        }
    }
}
