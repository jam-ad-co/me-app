using App.Core.Domain.Common.DetailAccounts;

namespace App.Core.Domain.Treasury.Payments.Types
{
    public class ExpensePaymentType : PaymentType
    {
        public static ExpensePaymentType Instance = new();

        public override int Id => 2;
        public override string Name => "Expense";
        public override string Title => "هزینه";
        protected override DetailAccountType AllawedDetailAccountType => DetailAccountType.Expense;

        public override bool CanHaveCash() => true;
        public override bool CanHaveCheck() => false;
        public override bool CanHaveBankTransfer() => true;
        public override bool CanHaveCheckEndorsement() => false;
    }
}
