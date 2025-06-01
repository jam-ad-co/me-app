using App.Core.ApplicationsServices;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.PayableCheques;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.Payments.Commands
{
    public class DeletePaymentCommand : ICommand
    {
        public DeletePaymentCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeletePaymentCommandHandler : ApplicationCommandHandler<DeletePaymentCommand>
    {
        private readonly IPaymentsRepository paymentsRepository;
        private readonly IPayableChequesRepository payableChequesRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public DeletePaymentCommandHandler(IPaymentsRepository paymentsRepository,
            IPayableChequesRepository payableChequesRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.paymentsRepository = paymentsRepository;
            this.payableChequesRepository = payableChequesRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task HandleAsync(DeletePaymentCommand command, CancellationToken cancellationToken = default)
        {
            var payment = await paymentsRepository.GetAsync(command.Id, cancellationToken);

            payment.IfNull().Throw<NotFoundException>();

            await RemoveChequesAsync(payment, cancellationToken);
            // TODO wite needed code 
            //await RemoveChequeEndorsementsAsync(payment, cancellationToken);

            payment.Delete();

            await paymentsRepository.RemoveAsync(payment, cancellationToken);
        }

        private async Task RemoveChequesAsync(Payment receipt, CancellationToken cancellationToken)
        {
            foreach (var item in receipt.Cheques)
            {
                var payableCheque = await payableChequesRepository.GetAsync(item.PayableChequeId);

                payableCheque.CanManipulate().IfFalse()
                    .Throw(BusinessException.Create($"چک شماره {item.Number} در وضعیتی نیست که بتوانید آنرا حذف کنید."));

                payableCheque.Delete();
                await payableChequesRepository.RemoveAsync(payableCheque, cancellationToken);
            }
        }

        private Task RemoveChequeEndorsementsAsync(Payment receipt, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
