using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Poses
{
    public class Pos : VersionableAuditableApplicationAggregateRoot<Pos, int>, IHaveCode
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int TerminalNumberMaxLenght = 256;

        private List<PosOpening> openings = [];
        private Pos()
        {
        }

        public Pos(int id, string code, string title, string terminalNumber, bool isActive, int bankAccountId, short fiscalPeriodId)
        {
            Id = id;
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;

            openings.Add(new PosOpening(Id, fiscalPeriodId, 0, false));

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public string TerminalNumber { get; private set; }
        public bool IsActive { get; private set; }
        public int BankAccountId { get; private set; }

        public IReadOnlyCollection<PosOpening> Openings => openings;

        public void Update(string code, string title, string terminalNumber, bool isActive, int bankAccountId)
        {
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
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
