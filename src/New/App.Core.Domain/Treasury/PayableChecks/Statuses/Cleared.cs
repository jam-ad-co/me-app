namespace App.Core.Domain.Treasury.PayableChecks.Statuses
{
    public class Cleared : PayableCheckStatus 
    {
        public static Cleared Instance = new();

        public override int Id => 2;
        public override string Name => "Cleared";
        public override string Title => "وصول شده";
    }
}
