using App.Core.Domain.Common.DetailAccounts;

namespace App.Core.Domain.Common.Poses
{
    public class Pos : DetailAccount
    {
        public const int TerminalNumberMaxLenght = 256;

        private List<PosOpening> openings = [];
        private Pos()
        {
        }

        public Pos(int id, string code, string title, string terminalNumber, 
            bool isActive, int bankAccountId, short fiscalPeriodId)
            : base(id, code, title, DetailAccountType.Pos, isActive)
        {
            TerminalNumber = terminalNumber;
            BankAccountId = bankAccountId;

            openings.Add(new PosOpening(Id, fiscalPeriodId, 0, false));

            RaiseCreatedEvent();
        }

        public string TerminalNumber { get; private set; }
        public int BankAccountId { get; private set; }

        public IReadOnlyCollection<PosOpening> Openings => openings;

        public void Update(string code, string title, string terminalNumber, bool isActive, int bankAccountId)
        {
            Update(code, title, isActive);
            TerminalNumber = terminalNumber;
            BankAccountId = bankAccountId;

            RaiseUpdatedEvent();
        }

        public new void Delete()
        {
            base.Delete();
            RaiseDeletedEvent();
        }
    }
}
