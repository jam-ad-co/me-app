using App.Core.Domain.Common.DetailAccounts;

namespace App.Core.Domain.Treasury.Payments.Types
{
    public class OpeningPaymentType : PaymentType
    {
        public static OpeningPaymentType Instance = new();

        public override int Id => 3;
        public override string Name => "Opening";
        public override string Title => "استقرار";
        protected override DetailAccountType AllawedDetailAccountType => DetailAccountType.Party;

        public override bool CanHaveCash() => false;
        public override bool CanHaveCheck() => true;
        public override bool CanHaveBankTransfer() => true;
        public override bool CanHaveCheckEndorsement() => false;
    }

    //    [Title("انتقال بانک به بانک")]
    //    BankToBank = 4,

    //    [Title("صندوق به صندوق")]
    //    CashToCash = 5,

    //    [Title("بانک به صندوق")]
    //    BankToCash = 6,

    //    [Title("صندوق به بانک")]
    //    CashToBank = 7
    //}
}
