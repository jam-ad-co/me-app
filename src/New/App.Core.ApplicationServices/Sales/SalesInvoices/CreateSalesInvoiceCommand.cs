using App.Core.Domain.Common.Items;
using App.Core.Domain.Sales.Invoices;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Sales.Invoices
{
    public class CreateSalesInvoiceCommand : ICommand<long>
    {
        public CreateSalesInvoiceCommand(long number, int partyId, short saleTypeId, DateOnly issueDate, 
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

    public class CreateSalesInvoiceCommandHandler : ApplicationCommandHandler<CreateSalesInvoiceCommand, long>
    {
        private readonly ISalesInvoicesRepository invoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreateSalesInvoiceCommandHandler(ISalesInvoicesRepository invoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.invoicesRepository = invoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreateSalesInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await invoicesRepository.GenerateNextIdAsync(cancellationToken);

            var items = await itemsRepository.GetAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await invoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(SalesInvoiceExceptions.NumberConflictException);
            }
            else 
                command.Number = await invoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new SalesInvoice(id, command.Number, command.PartyId, command.SaleTypeId, command.IssueDate,
                command.ExtraDiscountAmount, command.Description, FiscalPeriodId);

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
