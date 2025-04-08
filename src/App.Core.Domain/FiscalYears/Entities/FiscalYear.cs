using App.Core.Domain.Entites;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.FiscalYears.Entities
{
    public class FiscalYear : BaseAggregateRoot<FiscalYear>, IHaveNumberVersion
    {
        public string  Title { get; private set; }
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public FiscalYearStatus Status { get; private set; }
        public bool IsDefault { get; private set; }
    }
}
