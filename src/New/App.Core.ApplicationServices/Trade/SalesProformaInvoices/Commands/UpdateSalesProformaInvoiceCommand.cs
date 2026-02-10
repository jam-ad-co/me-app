using App.Core.Domain.Common.Items;
using App.Core.Domain.Trade.SalesProformaInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Trade.SalesProformaInvoices.Commands
{
    public class UpdateSalesProformaInvoiceCommand : ICommand
    {
        public UpdateSalesProformaInvoiceCommand(long id, long number, int partyId, short saleTypeId, DateOnly issueDate,
            DateOnly expireDate, string description, int? version, List<Entry> items = null, List<Claim> claims = null)
        {
            Id = id;
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExpireDate = expireDate;
            Description = description;
            Version = version;
            Items = items ?? [];
            Claims = claims ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpireDate { get; set; }
        public string Description { get; set; }
        public int? Version { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(long id, int ItemId, string ItemCode, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description, ChangeType ChangeType);

        public record Claim(long id, string key, string value, ChangeType ChangeType);
    }

    public class UpdateSalesProformaInvoiceCommandHandler : ApplicationCommandHandler<UpdateSalesProformaInvoiceCommand>
    {
        private readonly ISalesProformaInvoicesRepository salesProformaInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public UpdateSalesProformaInvoiceCommandHandler(ISalesProformaInvoicesRepository salesProformaInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.salesProformaInvoicesRepository = salesProformaInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task HandleAsync(UpdateSalesProformaInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await salesProformaInvoicesRepository.GetByIdAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var items = await itemsRepository.GetByIdsAsync(command.Items.Select(x => x.ItemId));

            if (command.Number <= 0)
            {
                command.Number = invoice.Number;
            }
            else if (command.Number != invoice.Number)
            {
                var numberExists = await salesProformaInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(SalesProformaInvoiceExceptions.NumberConflictException);
            }

            invoice.Update(command.Number, command.PartyId, command.SaleTypeId, command.IssueDate, command.ExpireDate, command.Description);

            UpdateItems(command, invoice, items);

            UpdateClaims(command, invoice);

            invoice.FinalizeUpdate();

            await salesProformaInvoicesRepository.UpdateAsync(invoice, cancellationToken);
        }

        private static void UpdateClaims(UpdateSalesProformaInvoiceCommand command, SalesProformaInvoice invoice)
        {
            foreach (var claim in command.Claims)
            {
                if (claim.ChangeType == ChangeType.Added)
                    invoice.AddClaim(claim.key, claim.value);
                else if (claim.ChangeType == ChangeType.Updated)
                    invoice.UpdateClaim(claim.id, claim.key, claim.value);
                if (claim.ChangeType == ChangeType.Deleted)
                    invoice.DeleteClaim(claim.id);
            }
        }

        private static void UpdateItems(UpdateSalesProformaInvoiceCommand command, SalesProformaInvoice invoice, IReadOnlyList<Item> items)
        {
            foreach (var entry in command.Items)
            {
                if (entry.ChangeType == ChangeType.Added)
                {
                    var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                    var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                    invoice.AddItem(entry.ItemId, entry.ItemCode, item.Title, entry.UnitId, entry.Quantity, unit.ConversionRate,
                        entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
                }
                else if (entry.ChangeType == ChangeType.Updated)
                {
                    var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                    var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                    invoice.UpdateItem(entry.id, entry.ItemId, entry.ItemCode, item.Title, entry.UnitId, entry.Quantity, unit.ConversionRate,
                        entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
                }
                else if (entry.ChangeType == ChangeType.Deleted)
                {
                    invoice.DeleteItem(entry.id);
                }
            }
        }
    }
}
