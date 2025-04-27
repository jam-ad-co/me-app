using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.Banks
{
    public class Bank : AuditableVersionedApplicationAggregateRoot<Bank, short>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int BankNameMaxLength = 64;
        public const int BranchNameMaxLength = 64;
        public const int BranchCodeMaxLength = 64;
        public const int TypeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int CardNumberMaxLength = 64;
        public const int IbanMaxLength = 64;
        public const int OwnerNameMaxLength = 256;

        private List<BankOpening> openings = [];
        private List<BankSummary> summaries= [];

        private Bank()
        {
        }

        public Bank(short id, string code, string title, string bankName, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive, int detailedAccountId,
            short financialPeriodId, decimal openingBalance, DateOnly openingDate)
        {
            Id = id;
            Code = code;
            Title = title;
            BankName = bankName;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            DetailedAccountId = detailedAccountId;

            var opening = new BankOpening(Id, financialPeriodId, openingBalance, false, openingDate);
            openings.Add(opening);

            var summery = new BankSummary(Id, financialPeriodId);
            summaries.Add(summery);

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public string BankName { get; private set; }
        public string BranchName { get; private set; }
        public string BranchCode { get; private set; }
        public string Type { get; private set; }
        public string AccountNumber { get; private set; }
        public string CardNumber { get; private set; }
        public string Iban { get; private set; }
        public string OwnerName { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; set; }

        public IReadOnlyList<BankOpening> Openings => openings;
        public IReadOnlyList<BankSummary> Summaries => summaries;

        public void Update(string code, string title, string bankName, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber,
            string iban, string ownerName, bool isActive)
        {
            Code = code;
            Title = title;
            BankName = bankName;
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
