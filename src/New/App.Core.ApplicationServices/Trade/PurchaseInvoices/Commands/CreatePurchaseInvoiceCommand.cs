using App.Core.Domain.Common.Items;
using App.Core.Domain.Trade.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.PurchaseInvoices.Commands
{
    public class CreatePurchaseInvoiceCommand : ICommand<long>
    {
        public CreatePurchaseInvoiceCommand(long number, string secondaryNumber, int partyId,
            DateOnly issueDate, string description, List<Entry> items = null, List<Claim> claims = null)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Items = items ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);

        public record Claim(string key, string value);
    }

    public class CreatePurchaseInvoiceCommandHandler : ApplicationCommandHandler<CreatePurchaseInvoiceCommand, long>
    {
        private readonly IPurchaseInvoicesRepository purchaseInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreatePurchaseInvoiceCommandHandler(IPurchaseInvoicesRepository purchaseInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.purchaseInvoicesRepository = purchaseInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreatePurchaseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await purchaseInvoicesRepository.GenerateNextIdAsync(cancellationToken);

            var items = await itemsRepository.FindByIdsAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await purchaseInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(PurchaseInvoiceExceptions.NumberConflictException);
            }
            else
                command.Number = await purchaseInvoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new PurchaseInvoice(id, command.Number, command.SecondaryNumber, command.PartyId, command.IssueDate,
                command.Description, FiscalPeriodId);

            AddItems(command, items, invoice);

            AddClaims(command, invoice);

            invoice.FinalizeCreation();

            await purchaseInvoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }

        private void AddClaims(CreatePurchaseInvoiceCommand command, PurchaseInvoice invoice)
        {
            foreach (var claim in command.Claims)
                invoice.AddClaim(claim.key, claim.value);
        }

        private void AddItems(CreatePurchaseInvoiceCommand command, IReadOnlyList<Item> items, PurchaseInvoice invoice)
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
