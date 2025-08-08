using App.Core.Domain.Common.Items;
using App.Core.Domain.Sales.Invoices;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Sales.Invoices
{
    public class CreateInvoiceCommand : ICommand<long>
    {
        public CreateInvoiceCommand(long number, int partyId, short saleTypeId, DateOnly issueDate, 
            decimal extraDiscountAmount, string description, List<Entry> items)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExtraDiscountAmount = extraDiscountAmount;
            Description = description;
            Items = items;
        }

        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal ExtraDiscountAmount { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice, 
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);
    }

    public class CreateInvoiceCommandHandler : ApplicationCommandHandler<CreateInvoiceCommand, long>
    {
        private readonly IInvoicesRepository invoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreateInvoiceCommandHandler(IInvoicesRepository invoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.invoicesRepository = invoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreateInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await invoicesRepository.GenerateNextIdAsync(cancellationToken);

            var items = await itemsRepository.GetAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await invoicesRepository.NumberExistsAsync(FinancialPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(InvoiceExceptions.NumberConflictException);
            }
            else 
                command.Number = await invoicesRepository.GenerateNextNumberAsync(FinancialPeriodId, cancellationToken);

            var invoice = new Invoice(id, command.Number, command.PartyId, command.SaleTypeId, command.IssueDate,
                command.ExtraDiscountAmount, command.Description, FinancialPeriodId);

            foreach (var entry in command.Items)
            {
                var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                invoice.AddItem(entry.ItemId, entry.ItemCode, item.Title, entry.WarehouseId, entry.UnitId, entry.Quantity, unit.ConversionRate,
                    entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
            }

            invoice.FinalizeCreation();

            await invoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }
    }
}
