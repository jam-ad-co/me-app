using App.Framework.Validation.Throw;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Expenses.ExpenseInvoices
{
    public class ExpenseInvoice : ProcessableAuditableAggregateRoot<ExpenseInvoice, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<ExpenseInvoiceLine> lines = [];
        private List<ExpenseInvoiceClaim> claims = [];

        private ExpenseInvoice()
        {
        }

        public ExpenseInvoice(long id, long number, string secondaryNumber, int partyId,
            DateOnly issueDate, string description, short fiscalPeriodId)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;

            RecalculateTotlaAmounts();
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public int PartyId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal TotalGrossAmount { get; private set; }
        public decimal TotalDiscountAmount { get; private set; }
        public decimal TotalTaxAmount { get; private set; }
        public decimal TotalDutyAmount { get; private set; }
        public decimal TotalAdditionAmount { get; private set; }
        public decimal TotalNetAmount { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public ICollection<ExpenseInvoiceLine> Lines => lines;
        public IReadOnlyCollection<ExpenseInvoiceClaim> Claims => claims;

        public void Update(long number, string secondaryNumber, int partyId, DateOnly issueDate, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;

            RecalculateTotlaAmounts();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddLine(int expenseId, string title, decimal grossAmount, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var line = new ExpenseInvoiceLine(Id, expenseId, title, grossAmount, discountAmount, 
                taxAmount, dutyAmount, additionAmount, description);

            lines.Add(line);
            RecalculateTotlaAmounts();
        }

        public void UpdateLine(long lineId, int expenseId, string title, decimal grossAmount, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var item = lines.FirstOrDefault(x => x.Id == lineId);

            item.IfNull().Throw(BusinessException.Create($"ردیف {title} وجود ندارد."));

            item.Update(expenseId, title, grossAmount, discountAmount, taxAmount, dutyAmount, additionAmount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteLine(long lineId)
        {
            var item = lines.FirstOrDefault(x => x.Id == lineId);

            if (item is null)
                return;

            lines.Remove(item);

            RecalculateTotlaAmounts();
        }

        public void AddClaim(string key, string value)
        {
            var claim = new ExpenseInvoiceClaim(Id, key, value);
            claims.Add(claim);
        }

        public void UpdateClaim(long id, string key, string value)
        {
            var claim = claims.FirstOrDefault(x => x.Id == id);

            if (claim is null)
                return;

            claim.Update(key, value);
        }

        public void DeleteClaim(long id)
        {
            var claim = claims.FirstOrDefault(x => x.Id == id);

            if (claim is null)
                return;

            claims.Remove(claim);
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private void RecalculateTotlaAmounts()
        {
            TotalGrossAmount = lines.Sum(x => x.GrossAmount);
            TotalDiscountAmount = lines.Sum(x => x.DiscountAmount);
            TotalTaxAmount = lines.Sum(x => x.TaxAmount);
            TotalDutyAmount = lines.Sum(x => x.DutyAmount);
            TotalAdditionAmount = lines.Sum(x => x.AdditionAmount);
            TotalNetAmount = lines.Sum(x => x.NetAmount);
        }
    }
}
