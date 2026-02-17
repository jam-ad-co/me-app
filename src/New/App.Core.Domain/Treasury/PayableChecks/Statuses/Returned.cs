namespace App.Core.Domain.Treasury.PayableChecks.Statuses
{
    public class Returned : PayableCheckStatus
    {
        public static Returned Instance = new();

        public override int Id => 3;
        public override string Name => "Returned";
        public override string Title => "مسترد شده";
    }
}
