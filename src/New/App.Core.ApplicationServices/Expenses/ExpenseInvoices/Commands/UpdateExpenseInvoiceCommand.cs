using App.Core.Domain.Common.Expenses;
using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Core.Domain.Trade.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Expenses.ExpenseInvoices.Commands
{
    public class UpdateExpenseInvoiceCommand : ICommand
    {
        public UpdateExpenseInvoiceCommand(long id, long number, string secondaryNumber, int partyId,
            DateOnly issueDate, string description, int? version, List<Line> lines = null, List<Claim> claims = null)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];
        public int? Version { get; set; }

        public class Line
        {
            public Line(long id, int expenseId, string title, decimal grossAmount, decimal discountAmount, decimal taxAmount, 
                decimal dutyAmount, decimal additionAmount, string description, ChangeType changeType)
            {
                Id = id;
                ExpenseId = expenseId;
                Title = title;
                GrossAmount = grossAmount;
                DiscountAmount = discountAmount;
                TaxAmount = taxAmount;
                DutyAmount = dutyAmount;
                AdditionAmount = additionAmount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public int ExpenseId { get; set; }
            public string Title { get; set; }
            public decimal GrossAmount { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal DutyAmount { get; set; }
            public decimal AdditionAmount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class Claim
        {
            public Claim(long id, string key, string value, ChangeType changeType)
            {
                Id = id;
                Key = key;
                Value = value;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }

    public class UpdateExpenseInvoiceCommandHandler : ApplicationCommandHandler<UpdateExpenseInvoiceCommand>
    {
        private readonly IExpenseInvoicesRepository expenseInvoicesRepository;
        private readonly IExpensesRepository expensesRepository;

        public UpdateExpenseInvoiceCommandHandler(IExpenseInvoicesRepository expenseInvoicesRepository,
            IExpensesRepository expensesRepository)
        {
            this.expenseInvoicesRepository = expenseInvoicesRepository;
            this.expensesRepository = expensesRepository;
        }

        public override async Task HandleAsync(UpdateExpenseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await expenseInvoicesRepository.GetByIdAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();
            var expenses = await expensesRepository.GetByIdsAsync(command.Lines.Select(x => x.ExpenseId));

            if (command.Number != invoice.Number)
            {
                var numberExists = await expenseInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(PurchaseInvoiceExceptions.NumberConflictException);
            }
            else if (command.Number <= 0)
                command.Number = invoice.Number;

            invoice.Update(command.Number, command.SecondaryNumber, command.PartyId, command.IssueDate, command.Description);

            UpdateLines(command, invoice, expenses);

            UpdateClaims(command, invoice);

            invoice.FinalizeUpdate();

            await expenseInvoicesRepository.UpdateAsync(invoice, cancellationToken);
        }

        private void UpdateClaims(UpdateExpenseInvoiceCommand command, ExpenseInvoice invoice)
        {
            foreach (var claim in command.Claims)
            {
                if (claim.ChangeType == ChangeType.Added)
                    invoice.AddClaim(claim.Key, claim.Value);
                else if (claim.ChangeType == ChangeType.Updated)
                    invoice.UpdateClaim(claim.Id, claim.Key, claim.Value);
                if (claim.ChangeType == ChangeType.Deleted)
                    invoice.DeleteClaim(claim.Id);
            }
        }

        private void UpdateLines(UpdateExpenseInvoiceCommand command, ExpenseInvoice invoice, IReadOnlyList<Expense> expenses)
        {
            foreach (var line in command.Lines)
            {
                if (line.ChangeType == ChangeType.Added)
                {
                    var expense = expenses.FirstOrDefault(x => x.Id == line.ExpenseId);

                    invoice.AddLine(line.ExpenseId, line.Title, line.GrossAmount, line.DiscountAmount,
                        line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    var expense = expenses.FirstOrDefault(x => x.Id == line.ExpenseId);

                    invoice.UpdateLine(line.Id, line.ExpenseId, line.Title, line.GrossAmount, line.DiscountAmount,
                        line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    invoice.DeleteLine(line.Id);
                }
            }
        }
    }
}
