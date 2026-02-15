using App.Core.Domain.Common.Expenses;
using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Core.Domain.Trade.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Expenses.ExpenseInvoices.Commands
{
    public class CreateExpenseInvoiceCommand : ICommand<long>
    {
        public CreateExpenseInvoiceCommand(long number, string secondaryNumber, int partyId,
            DateOnly issueDate, string description, List<Line> lines = null, List<Claim> claims = null)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public Line(int expenseId, string title, decimal grossAmount, decimal discountAmount, decimal taxAmount, 
                decimal dutyAmount, decimal additionAmount, string description)
            {
                ExpenseId = expenseId;
                Title = title;
                GrossAmount = grossAmount;
                DiscountAmount = discountAmount;
                TaxAmount = taxAmount;
                DutyAmount = dutyAmount;
                AdditionAmount = additionAmount;
                Description = description;
            }

            public int ExpenseId { get; set; }
            public string Title { get; set; }
            public decimal GrossAmount { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal DutyAmount { get; set; }
            public decimal AdditionAmount { get; set; }
            public string Description { get; set; }
        }

        public class Claim
        {
            public Claim(string key, string value)
            {
                Key = key;
                Value = value;
            }

            public string Key { get; set; }
            public string Value { get; set; }
        }
    }

    public class CreateExpenseInvoiceCommandHandler : ApplicationCommandHandler<CreateExpenseInvoiceCommand, long>
    {
        private readonly IExpenseInvoicesRepository expenseInvoicesRepository;
        private readonly IExpensesRepository expensesRepository;

        public CreateExpenseInvoiceCommandHandler(IExpenseInvoicesRepository expenseInvoicesRepository,
            IExpensesRepository expensesRepository)
        {
            this.expenseInvoicesRepository = expenseInvoicesRepository;
            this.expensesRepository = expensesRepository;
        }

        public override async Task<long> HandleAsync(CreateExpenseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await expenseInvoicesRepository.GenerateNextIdAsync(cancellationToken);
            var expenses = await expensesRepository.FindByIdsAsync(command.Lines.Select(x => x.ExpenseId));

            if (command.Number > 0)
            {
                var numberExists = await expenseInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(PurchaseInvoiceExceptions.NumberConflictException);
            }
            else
                command.Number = await expenseInvoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new ExpenseInvoice(id, command.Number, command.SecondaryNumber,
                command.PartyId, command.IssueDate, command.Description, FiscalPeriodId);


            AddLines(command, expenses, invoice);

            AddClaims(command, invoice);

            invoice.FinalizeCreation();

            await expenseInvoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }

        private void AddClaims(CreateExpenseInvoiceCommand command, ExpenseInvoice invoice)
        {
            foreach (var claim in command.Claims)
                invoice.AddClaim(claim.Key, claim.Value);
        }

        private void AddLines(CreateExpenseInvoiceCommand command, IReadOnlyList<Expense> expenses, ExpenseInvoice invoice)
        {
            foreach (var line in command.Lines)
            {
                var expense = expenses.FirstOrDefault(x => x.Id == line.ExpenseId);

                invoice.AddLine(line.ExpenseId, line.Title, line.GrossAmount, line.DiscountAmount,
                    line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
            }
        }
    }
}
