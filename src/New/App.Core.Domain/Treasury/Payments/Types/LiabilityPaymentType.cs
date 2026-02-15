using App.Core.Domain.Common.DetailAccounts;

namespace App.Core.Domain.Treasury.Payments.Types
{
    public class LiabilityPaymentType : PaymentType
    {
        public static LiabilityPaymentType Instance = new();

        public override int Id => 1;
        public override string Name => "Liability";
        public override string Title => "بدهی";
        protected override DetailAccountType AllawedDetailAccountType => DetailAccountType.Party;

        public override bool CanHaveCash() => true;
        public override bool CanHaveCheck() => true;
        public override bool CanHaveBankTransfer() => true;
        public override bool CanHaveCheckEndorsement() => true;
    }
}
