using App.Core.ApplicationsServices;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.PayableCheques;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Core.DomainServices.Treasury;
using App.Core.Enums;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.Payments.Commands
{
    public class UpdatePaymentCommand : ICommand
    {
        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }

        public List<CasheItem> CasheItems { get; set; } = [];
        public List<BankTransferItem> BankTransferItemItems { get; set; } = [];
        public List<ChequeItem> ChequeItems { get; set; } = [];
        public List<ChequeEndorsementItem> ChequeEndorsementItems { get; set; } = [];

        public class CasheItem
        {
            public CasheItem(long id, short operationId, int cashBoxId, decimal amount, string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                CashBoxId = cashBoxId;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class BankTransferItem
        {
            public BankTransferItem(long id, short operationId, int bankAccountId, DateOnly date, string referenceNumber, decimal amount, 
                string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                BankAccountId = bankAccountId;
                Date = date;
                ReferenceNumber = referenceNumber;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int BankAccountId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class ChequeItem
        {
            public ChequeItem(long id, short operationId, short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, 
                string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                BankAccountId = bankAccountId;
                Number = number;
                Serial = serial;
                DueDate = dueDate;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public short BankAccountId { get; set; }
            public string Number { get; set; }
            public string Serial { get; set; }
            public DateOnly DueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class ChequeEndorsementItem
        {
            public ChequeEndorsementItem(long id, short operationId, long receivableChequeId, string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                ReceivableChequeId = receivableChequeId;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public long ReceivableChequeId { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }

    public class UpdatePaymentCommandHandler : ApplicationCommandHandler<UpdatePaymentCommand>
    {
        private readonly IPaymentsRepository paymentsRepository;
        private readonly IPayableChequesRepository payableChequesRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;
        private readonly IReasonsService reasonsService;
        private readonly IOperationsService operationsService;

        public UpdatePaymentCommandHandler(IPaymentsRepository paymentsRepository,
            IPayableChequesRepository payableChequesRepository,
            IReceivableChequesRepository receivableChequesRepository,
            IReasonsService reasonsService,
            IOperationsService operationsService)
        {
            this.paymentsRepository = paymentsRepository;
            this.payableChequesRepository = payableChequesRepository;
            this.receivableChequesRepository = receivableChequesRepository;
            this.reasonsService = reasonsService;
            this.operationsService = operationsService;
        }

        public override async Task HandleAsync(UpdatePaymentCommand command, CancellationToken cancellationToken = default)
        {
            var payment = await paymentsRepository.GetAsync(command.Id, cancellationToken);

            payment.IfNull().Throw<NotFoundException>();

            payment.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var (reason, reasonAccount) = await reasonsService.ValidateAsync(command.ReasonId, command.DetailedAccountId);

            payment.Update(command.Number, command.SecondaryNumber, command.Date, reason.Id, reason.SubsidiaryAccountId,
                command.DetailedAccountId, command.Description);

            await UpdateCashesAsync(command, payment, cancellationToken);
            await UpdateBankTransfersAsync(command, payment, cancellationToken);
            await UpdateCheques(command, payment, cancellationToken);
            // TODO write needed code
            //await UpdateChequeEndorsements(command, payment, cancellationToken);

            payment.FinalizeUpdate();

            await paymentsRepository.UpdateAsync(payment, cancellationToken);
        }

        private Task UpdateChequeEndorsements(UpdatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        private async Task UpdateCheques(UpdatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.ChequeItems)
            {
                if (item.ChangeType == ChangeType.Unchanged)
                    continue;

                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.BankAccountId, cancellationToken);

                switch (item.ChangeType)
                {
                    case ChangeType.Added:
                        {
                            var payableChequeId = await payableChequesRepository.GenerateNextIdAsync(cancellationToken);
                            var payableCheque = new PayableCheque(payableChequeId, payment.Id, payment.DetailedAccountId, item.BankAccountId, item.Number,
                                item.Serial, item.DueDate, item.Amount, item.Description);

                            await payableChequesRepository.AddAsync(payableCheque, cancellationToken);

                            payment.AddChequeItem(payableChequeId, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Number,
                                item.Serial, item.DueDate, item.Amount, item.Description);
                        }
                        break;

                    case ChangeType.Updated:
                        {
                            var updatedItem = payment.Cheques.FirstOrDefault(x => x.Id == item.Id);

                            var payableCheque = await payableChequesRepository.GetAsync(updatedItem.PayableChequeId, cancellationToken);

                            payableCheque.IfNull()
                                .Throw(BusinessException.Create($"چک {item.Number} پیدا نشد."));

                            payableCheque.CanManipulate().IfFalse()
                                .Throw(BusinessException.Create($"چک {item.Number} در وضعیتی نیست که بتوانید آنرا ویرایش کنید."));

                            payableCheque.Update(payment.DetailedAccountId, item.BankAccountId, item.Number, item.Serial, item.DueDate,
                                item.Amount, item.Description);

                            await payableChequesRepository.UpdateAsync(payableCheque, cancellationToken);

                            payment.UpdateChequeItem(item.Id, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, 
                                item.Number, item.Serial, item.DueDate, item.Amount, item.Description);
                        }
                        break;

                    case ChangeType.Deleted:
                        {
                            var deletedItem = payment.Cheques.FirstOrDefault(x => x.Id == item.Id);

                            var payableCheque = await payableChequesRepository.GetAsync(deletedItem.PayableChequeId, cancellationToken);

                            payableCheque.IfNull()
                                .Throw(BusinessException.Create($"چک {item.Number} پیدا نشد."));

                            payableCheque.CanManipulate().IfFalse()
                                .Throw(BusinessException.Create($"چک {item.Number} در وضعیتی نیست که بتوانید آنرا ویرایش کنید."));

                            payableCheque.Delete();

                            await payableChequesRepository.RemoveAsync(payableCheque, cancellationToken);

                            payment.DeleteChequeItem(item.Id);
                        }
                        break;
                }


            }
        }

        private async Task UpdateBankTransfersAsync(UpdatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.BankTransferItemItems)
            {
                if (item.ChangeType == ChangeType.Unchanged)
                    continue;

                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.BankAccountId, cancellationToken);

                switch (item.ChangeType)
                {
                    case ChangeType.Added:
                        payment.AddBankTransferItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber,
                            item.Amount, item.Description);
                        break;

                    case ChangeType.Updated:
                        payment.UpdateBankTransferItem(item.Id, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date,
                            item.ReferenceNumber, item.Amount, item.Description);
                        break;

                    case ChangeType.Deleted:
                        payment.DeleteBankTransferItem(item.Id);

                        break;
                }
            }
        }

        private async Task UpdateCashesAsync(UpdatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.CasheItems)
            {
                if (item.ChangeType == ChangeType.Unchanged)
                    continue;

                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.CashBoxId, cancellationToken);

                switch (item.ChangeType)
                {
                    case ChangeType.Added:
                        payment.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
                        break;

                    case ChangeType.Updated:
                        payment.UpdateCashItem(item.Id, operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
                        break;

                    case ChangeType.Deleted:
                        payment.DeleteCashItem(item.Id);
                        break;
                }
            }
        }
    }
}
