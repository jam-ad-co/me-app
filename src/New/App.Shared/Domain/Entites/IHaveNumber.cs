namespace App.Shared.Domain.Entites
{
    public interface IHaveNumber 
    {
        long Number { get; }
        short FinancialPeriodId { get; }
    }
}
