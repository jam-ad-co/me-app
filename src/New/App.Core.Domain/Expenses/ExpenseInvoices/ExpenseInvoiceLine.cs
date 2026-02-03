using App.Framework.Domain.Entities;

namespace App.Core.Domain.Expenses.ExpenseInvoices
{
    public class ExpenseInvoiceLine : Entity<long>
    {
        public const int TitleMaxLength = 1024;
        public const int DescriptionMaxLength = 1024;

        private ExpenseInvoiceLine()
        {
        }

        public ExpenseInvoiceLine(long expenseInvoiceId, int expenseId, string title, decimal grossAmount, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            ExpenseInvoiceId = expenseInvoiceId;
            ExpenseId = expenseId;
            Title = title;
            GrossAmount = grossAmount;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            DutyAmount = dutyAmount;
            AdditionAmount = additionAmount;
            Description = description;

            NetAmount = GrossAmount - DiscountAmount + TaxAmount + DutyAmount + AdditionAmount;
        }

        public long ExpenseInvoiceId { get; private set; }
        public int ExpenseId { get; private set; }
        public string Title { get; private set; }
        public decimal GrossAmount { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public decimal TaxAmount { get; private set; }
        public decimal DutyAmount { get; private set; }
        public decimal AdditionAmount { get; private set; }
        public decimal NetAmount { get; private set; }
        public string Description { get; private set; }

        public void Update(int expenseId, string title, decimal grossAmount, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            ExpenseId = expenseId;
            Title = title;
            GrossAmount = grossAmount;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            DutyAmount = dutyAmount;
            AdditionAmount = additionAmount;
            Description = description;

            NetAmount = GrossAmount - DiscountAmount + TaxAmount + DutyAmount + AdditionAmount;
        }
    }
}
