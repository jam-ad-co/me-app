using App.Core.Domain.Common.Items;
using App.Core.Domain.Trade.SalesProformaInvoices;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Trade.SalesProformaInvoices.Commands
{
    public class CreateSalesProformaInvoiceCommand : ICommand<long>
    {
        public CreateSalesProformaInvoiceCommand(long number, int partyId, short saleTypeId, DateOnly issueDate,
            DateOnly expireDate, string description, List<Entry> items = null, List<Claim> claims = null)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExpireDate = expireDate;
            Description = description;
            Items = items ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpireDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);

        public record Claim(string key, string value);
    }

    public class CreateSalesProformaInvoiceCommandHandler : ApplicationCommandHandler<CreateSalesProformaInvoiceCommand, long>
    {
        private readonly ISalesProformaInvoicesRepository SalesProformaInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public CreateSalesProformaInvoiceCommandHandler(ISalesProformaInvoicesRepository SalesProformaInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.SalesProformaInvoicesRepository = SalesProformaInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task<long> HandleAsync(CreateSalesProformaInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var id = await SalesProformaInvoicesRepository.GenerateNextIdAsync(cancellationToken);

            var items = await itemsRepository.FindByIdsAsync(command.Items.Select(x => x.ItemId));

            if (command.Number > 0)
            {
                var numberExists = await SalesProformaInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(SalesProformaInvoiceExceptions.NumberConflictException);
            }
            else
                command.Number = await SalesProformaInvoicesRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var invoice = new SalesProformaInvoice(id, command.Number, command.PartyId, command.SaleTypeId,
                command.IssueDate, command.ExpireDate, command.Description, FiscalPeriodId);

            AddItems(command, items, invoice);

            AddClaims(command, invoice);

            invoice.FinalizeCreation();

            await SalesProformaInvoicesRepository.AddAsync(invoice, cancellationToken);

            return id;
        }

        private static void AddClaims(CreateSalesProformaInvoiceCommand command, SalesProformaInvoice invoice)
        {
            foreach (var claim in command.Claims)
                invoice.AddClaim(claim.key, claim.value);
        }

        private static void AddItems(CreateSalesProformaInvoiceCommand command, IReadOnlyList<Item> items, SalesProformaInvoice invoice)
        {
            foreach (var entry in command.Items)
            {
                var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                invoice.AddItem(entry.ItemId, entry.ItemCode, item.Title, entry.UnitId, entry.Quantity, unit.ConversionRate,
                    entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
            }
        }
    }
}
