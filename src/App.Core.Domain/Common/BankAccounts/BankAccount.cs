using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccount : AuditableVersionedApplicationAggregateRoot<BankAccount, short>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int BranchNameMaxLength = 64;
        public const int BranchCodeMaxLength = 64;
        public const int TypeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int CardNumberMaxLength = 64;
        public const int IbanMaxLength = 64;
        public const int OwnerNameMaxLength = 256;

        private List<BankAccountOpening> openings = [];
        private List<BankAccountSummary> summaries= [];

        private BankAccount()
        {
        }

        public BankAccount(short id, string code, string title, short bankId, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive, int detailedAccountId,
            short financialPeriodId, decimal openingBalance, DateOnly openingDate)
        {
            Id = id;
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            DetailedAccountId = detailedAccountId;

            var opening = new BankAccountOpening(Id, financialPeriodId, openingBalance, false, openingDate);
            openings.Add(opening);

            var summery = new BankAccountSummary(Id, financialPeriodId);
            summaries.Add(summery);

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public short BankId { get; private set; }
        public string BranchName { get; private set; }
        public string BranchCode { get; private set; }
        public string Type { get; private set; }
        public string AccountNumber { get; private set; }
        public string CardNumber { get; private set; }
        public string Iban { get; private set; }
        public string OwnerName { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; set; }

        public IReadOnlyList<BankAccountOpening> Openings => openings;
        public IReadOnlyList<BankAccountSummary> Summaries => summaries;

        public void Update(string code, string title, short bankId, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber,
            string iban, string ownerName, bool isActive)
        {
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
