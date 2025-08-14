using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Poses
{
    public class Pos : VersionableAuditableApplicationAggregateRoot<Pos, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int TerminalNumberMaxLenght = 256;

        private Pos()
        {
        }

        public Pos(int id, string code, string title, string terminalNumber, bool isActive, int bankAccountId)
        {
            Id = id;
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public string TerminalNumber { get; private set; }
        public bool IsActive { get; private set; }
        public int BankAccountId { get; private set; }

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
