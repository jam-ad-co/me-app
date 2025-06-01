using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.Domain.Treasury.Payments
{
    public class Payment : AuditableVersionedApplicationAggregateRoot<Payment, long>
    {
        private List<PaymentCashe> cashes = [];
        private List<PaymentBankTransfer> bankTransfers = [];
        private List<PaymentCheque> cheques = [];
        private List<PaymentChequeEndorsement> chequeEndorsements = [];

        private Payment()
        {
        }

        public Payment(long id, long number, string secondaryNumber, DateOnly date, short financialPeriodId, 
            short reasonId, short subsidiaryAccountId, int detailedAccountId, string description)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Date = date;
            FinancialPeriodId = financialPeriodId;
            TotalAmount = 0;
            ReasonId = reasonId;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            Description = description;
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public DateOnly Date { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public short ReasonId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyList<PaymentCashe> Cashes => cashes;
        public IReadOnlyList<PaymentBankTransfer> BankTransfers => bankTransfers;
        public IReadOnlyList<PaymentCheque> Cheques => cheques;
        public IReadOnlyList<PaymentChequeEndorsement> ChequeEndorsements => chequeEndorsements;

        public void Update(long number, string secondaryNumber, DateOnly date, short reasonId, 
            short subsidiaryAccountId, int detailedAccountId, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            Date = date;
            ReasonId = reasonId;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            Description = description;
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddCashItem(short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            var cash = new PaymentCashe(Id, operationId, subsidiaryAccountId, cashBoxId, amount, description);
            cashes.Add(cash);

            RecalculateTotlaAmount();
        }

        public void UpdateCashItem(long itemId, short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            var item = GetCasheItem(itemId);
            item.Update(operationId, subsidiaryAccountId, cashBoxId, amount, description);

            RecalculateTotlaAmount();
        }

        public void DeleteCashItem(long itemId)
        {
            var item = GetCasheItem(itemId);
            cashes.Remove(item);

            RecalculateTotlaAmount();
        }

        public void AddBankTransferItem(short operationId, short subsidiaryAccountId, int bankAccountId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            var bank = new PaymentBankTransfer(Id, operationId, subsidiaryAccountId, bankAccountId, date, referenceNumber, amount, description);
            bankTransfers.Add(bank);

            RecalculateTotlaAmount();
        }

        public void UpdateBankTransferItem(long itemId, short operationId, short subsidiaryAccountId, int bankId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            var item = GetBankTransferItem(itemId);
            item.Update(operationId, subsidiaryAccountId, bankId, date, referenceNumber, amount, description);

            RecalculateTotlaAmount();
        }

        public void DeleteBankTransferItem(long itemId)
        {
            var item = GetBankTransferItem(itemId);
            bankTransfers.Remove(item);

            RecalculateTotlaAmount();
        }

        public void AddChequeItem(long payableChequeId, short operationId, short subsidiaryAccountId, short bankAccountId, 
            string number, string serial, DateOnly dueDate, decimal amount, string description)
        {
            var cheque = new PaymentCheque(Id, payableChequeId, operationId, subsidiaryAccountId, bankAccountId, number, serial,
                dueDate, amount, description);
            cheques.Add(cheque);

            RecalculateTotlaAmount();
        }

        public void UpdateChequeItem(long itemId, short operationId, short subsidiaryAccountId,
            short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, string description)
        {
            var item = GetChequeItem(itemId);
            item.Update(operationId, subsidiaryAccountId, bankAccountId, number, serial, dueDate, amount, description);

            RecalculateTotlaAmount();
        }

        public void DeleteChequeItem(long itemId)
        {
            var item = GetChequeItem(itemId);
            cheques.Remove(item);

            RecalculateTotlaAmount();
        }

        public void AddChequeEndorsementItem(long receivableChequeId, decimal amount, string description)
        {
            var chequeEndorsement = new PaymentChequeEndorsement(Id, receivableChequeId, amount, description);
            chequeEndorsements.Add(chequeEndorsement);

            RecalculateTotlaAmount();
        }

        public void UpdateChequeEndorsementItem(long itemId, long receivableChequeId, decimal amount, string description)
        {
            var item = GetChequeEndorsementItem(itemId);
            item.Update(receivableChequeId, amount, description);

            RecalculateTotlaAmount();
        }

        public void DeleteChequeEndorsementItem(long itemId)
        {
            var item = GetChequeEndorsementItem(itemId);
            chequeEndorsements.Remove(item);

            RecalculateTotlaAmount();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private PaymentCashe GetCasheItem(long itemId) 
        {
            var item = cashes.FirstOrDefault(x => x.Id == itemId);
            item.IfNull().Throw(BusinessException.Create("پرداخت نقدی انتخاب شده معتبر نیست."));

            return item;
        }

        private PaymentBankTransfer GetBankTransferItem(long itemId)
        {
            var item = bankTransfers.FirstOrDefault(x => x.Id == itemId);
            item.IfNull().Throw(BusinessException.Create("حواله پرداختی انتخاب شده معتبر نیست."));

            return item;
        }

        private PaymentCheque GetChequeItem(long itemId)
        {
            var item = cheques.FirstOrDefault(x => x.Id == itemId);
            item.IfNull().Throw(BusinessException.Create("چک پرداختی انتخاب شده معتبر نیست."));

            return item;
        }

        private PaymentChequeEndorsement GetChequeEndorsementItem(long itemId)
        {
            var item = chequeEndorsements.FirstOrDefault(x => x.Id == itemId);
            item.IfNull().Throw(BusinessException.Create("چک انتخاب شده معتبر نیست."));

            return item;
        }

        private void RecalculateTotlaAmount()
        {
            var amount = cashes.Sum(x => x.Amount);
            amount += bankTransfers.Sum(x => x.Amount);
            amount += cheques.Sum(x => x.Amount);
            amount += chequeEndorsements.Sum(x => x.Amount);

            TotalAmount = amount;
        }
    }
}
