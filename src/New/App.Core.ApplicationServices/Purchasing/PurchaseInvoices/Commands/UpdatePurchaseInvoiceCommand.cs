using App.Core.Domain.Common.Items;
using App.Core.Domain.Purchasing.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Purchasing.PurchaseInvoices.Commands
{
    public class UpdatePurchaseInvoiceCommand : ICommand
    {
        public UpdatePurchaseInvoiceCommand(long id, long number, string secondaryNumber, int partyId, 
            DateOnly issueDate, string description, int version, List<Entry> items)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            Items = items;
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public int Version { get; set; }

        public record Entry(long id, int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description, ChangeType ChangeType);
    }

    public class UpdatePurchaseInvoiceCommandHandler : ApplicationCommandHandler<UpdatePurchaseInvoiceCommand>
    {
        private readonly IPurchaseInvoicesRepository purchaseInvoicesRepository;
        private readonly IItemsRepository itemsRepository;

        public UpdatePurchaseInvoiceCommandHandler(IPurchaseInvoicesRepository purchaseInvoicesRepository,
            IItemsRepository itemsRepository)
        {
            this.purchaseInvoicesRepository = purchaseInvoicesRepository;
            this.itemsRepository = itemsRepository;
        }

        public override async Task HandleAsync(UpdatePurchaseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await purchaseInvoicesRepository.GetAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();
            var items = await itemsRepository.GetAsync(command.Items.Select(x => x.ItemId));

            if (command.Number != invoice.Number)
            {
                var numberExists = await purchaseInvoicesRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(PurchaseInvoiceExceptions.NumberConflictException);
            }
            else if (command.Number <= 0)
                command.Number = invoice.Number;

            invoice.Update(command.Number, command.SecondaryNumber, command.PartyId, command.IssueDate, command.Description);

            foreach (var entry in command.Items)
            {
                if (entry.ChangeType == ChangeType.Added)
                {
                    var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                    var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                    invoice.AddItem(entry.ItemId, entry.ItemCode, item.Title, entry.WarehouseId, entry.UnitId, entry.Quantity, unit.ConversionRate,
                        entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
                }
                else if (entry.ChangeType == ChangeType.Updated)
                {
                    var item = items.FirstOrDefault(x => x.Id == entry.ItemId);
                    var unit = item.Units.FirstOrDefault(x => x.UnitId == entry.UnitId);

                    invoice.UpdateItem(entry.id, entry.ItemId, entry.ItemCode, item.Title, entry.WarehouseId, entry.UnitId, entry.Quantity, unit.ConversionRate,
                        entry.UnitPrice, entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description);
                }
                else if (entry.ChangeType == ChangeType.Deleted)
                {
                    invoice.DeleteItem(entry.id);
                }
            }

            invoice.FinalizeUpdate();

            await purchaseInvoicesRepository.UpdateAsync(invoice, cancellationToken);
        }
    }
}
