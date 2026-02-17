namespace App.Core.Domain.Treasury.PayableChecks.Statuses
{
    public class Issued : PayableCheckStatus
    {
        public static Issued Instance = new();

        public override int Id => 1;
        public override string Name => "Issued";
        public override string Title => "پرداخت شده";

        public override bool CanUpdate() => true;
        public override bool CanDelete() => true;
        public override bool CanClear() => true;
        public override bool CanReturn() => true;

    }
}
