using App.Core.Domain.Common.Items;
using App.Core.Domain.Trade.SalesReturnInvoices;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Trade.SalesReturnInvoices.Commands
{
    public class CreateSalesReturnInvoiceCommand : ICommand<long>
    {
        public CreateSalesReturnInvoiceCommand(long number, int partyId, short saleTypeId, DateOnly issueDate,
            string description, List<Entry> items = null, List<Claim> claims = null)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            Description = description;
            Items = items ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);

        public record Claim(string key, string value);
    }

    public class CreateSalesReturnInvoiceCommandHandler : ApplicationCommandHandler<CreateSalesReturnInvoiceCommand, long>
    {
        private readonly ISalesReturnInvoicesRepository salesReturnInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreateSalesReturnInvoiceCommandHandler(ISalesReturnInvoicesRepository salesReturnInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.salesReturnInvoicesRepository = salesReturnInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreateSalesReturnInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await salesReturnInvoicesRepository.GenerateNextIdAsync(cancellationToken);
            var items = await itemsRepository.FindByIdsAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await salesReturnInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(SalesReturnInvoiceExceptions.NumberConflictException);
            }
            else
                command.Number = await salesReturnInvoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new SalesReturnInvoice(id, command.Number, command.PartyId, command.SaleTypeId, command.IssueDate,
                command.Description, FiscalPeriodId);

            AddItems(command, items, invoice);

            AddClaims(command, invoice);

            invoice.FinalizeCreation();

            await salesReturnInvoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }

        private static void AddClaims(CreateSalesReturnInvoiceCommand command, SalesReturnInvoice invoice)
        {
            foreach (var claim in command.Claims)
                invoice.AddClaim(claim.key, claim.value);
        }

        private static void AddItems(CreateSalesReturnInvoiceCommand command, IReadOnlyList<Item> items, SalesReturnInvoice invoice)
        {
            foreach (var entry in command.Items)
            {
                var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                invoice.AddItem(entry.ItemId, entry.ItemCode, item.Title, entry.WarehouseId, entry.UnitId, entry.Quantity, unit.ConversionRate,
                    entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
            }
        }
    }
}
