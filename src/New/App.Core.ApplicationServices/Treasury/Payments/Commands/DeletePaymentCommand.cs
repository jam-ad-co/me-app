using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.Payments;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Treasury.Payments.Commands
{
    public class DeletePaymentCommand : ICommand
    {
        public DeletePaymentCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeletePaymentCommandHandler : ApplicationCommandHandler<DeletePaymentCommand>
    {
        private readonly IPaymentRepository paymentRepository;
        private readonly IPayableCheckRepository payableCheckRepository;

        public DeletePaymentCommandHandler(IPaymentRepository paymentRepository,
            IPayableCheckRepository payableCheckRepository)
        {
            this.paymentRepository = paymentRepository;
            this.payableCheckRepository = payableCheckRepository;
        }

        public override async Task HandleAsync(DeletePaymentCommand command, CancellationToken cancellationToken = default)
        {
            var payment = await paymentRepository.FindOrThrowAsync(command.Id);
            payment.EnsureVersionUnchanged(command.Version);

            if (payment.Checks.Any())
            {
                var payableChecks = await payableCheckRepository.FindByIdsAsync(payment.Checks.Select(x => x.PayableCheckId), cancellationToken);
                foreach (var payableCheck in payableChecks) 
                {
                    payment.DeleteCheck(payableCheck);

                    payableCheck.Delete();
                    await payableCheckRepository.RemoveAsync(payableCheck, cancellationToken);
                }
            }

            payment.Delete();
            await paymentRepository.RemoveAsync(payment, cancellationToken);
        }
    }
}
