using App.Core.Domain.Common.Items;
using App.Core.Domain.Trade.SalesInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.SalesInvoices.Commands
{
    public class CreateSalesInvoiceCommand : ICommand<long>
    {
        public CreateSalesInvoiceCommand(long number, int partyId, short saleTypeId, DateOnly issueDate,
            decimal extraDiscountAmount, string description, List<Entry> items = null, List<Claim> claims = null)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExtraDiscountAmount = extraDiscountAmount;
            Description = description;
            Items = items ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal ExtraDiscountAmount { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);

        public record Claim(string key, string value);
    }

    public class CreateSalesInvoiceCommandHandler : ApplicationCommandHandler<CreateSalesInvoiceCommand, long>
    {
        private readonly ISalesInvoicesRepository salesInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreateSalesInvoiceCommandHandler(ISalesInvoicesRepository salesInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.salesInvoicesRepository = salesInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreateSalesInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await salesInvoicesRepository.GenerateNextIdAsync(cancellationToken);

            var items = await itemsRepository.GetAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await salesInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(SalesInvoiceExceptions.NumberConflictException);
            }
            else
                command.Number = await salesInvoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new SalesInvoice(id, command.Number, command.PartyId, command.SaleTypeId, command.IssueDate,
                command.ExtraDiscountAmount, command.Description, FiscalPeriodId);

            AddItems(command, items, invoice);

            AddClaims(command, invoice);

            invoice.FinalizeCreation();

            await salesInvoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }

        private static void AddClaims(CreateSalesInvoiceCommand command, SalesInvoice invoice)
        {
            foreach (var claim in command.Claims)
                invoice.AddClaim(claim.key, claim.value);
        }

        private static void AddItems(CreateSalesInvoiceCommand command, IReadOnlyList<Item> items, SalesInvoice invoice)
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
