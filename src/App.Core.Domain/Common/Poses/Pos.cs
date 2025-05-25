using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.Poses
{
    public class Pos : AuditableVersionedApplicationAggregateRoot<Pos, short>
    {
        public const int CodeMaxLength = 32;
        public const int TerminalNumberMaxLenght = 256;

        private List<PosOpening> openings = [];
        private List<PosSummery> summaries = [];

        private Pos()
        {
        }

        public Pos(short id, string code, string terminalNumber, bool isActive, short bankAccountId, int detailedAccountId, FinancialPeriod financialPeriod)
        {
            Id = id;
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
            DetailedAccountId = detailedAccountId;

            var opening = new PosOpening(Id, financialPeriod.Id, 0, false, financialPeriod.FromDate);
            openings.Add(opening);

            var summery = new PosSummery(Id, financialPeriod.Id);
            summaries.Add(summery);

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string TerminalNumber { get; private set; }
        public bool IsActive { get; private set; }
        public short BankAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }

        public IReadOnlyList<PosOpening> Openings => openings;
        public IReadOnlyList<PosSummery> Summaries => summaries;

        public void Update(string code, string title, bool isActive, short bankAccountId)
        {
            Code = code;
            TerminalNumber = title;
            IsActive = isActive;
            BankAccountId = bankAccountId;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
