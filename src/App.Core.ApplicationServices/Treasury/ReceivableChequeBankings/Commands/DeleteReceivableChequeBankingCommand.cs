using App.Core.ApplicationsServices;
using App.Core.Domain.Treasury.ReceivableChequeBankings;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.ReceivableChequeBankings.Commands
{
    public class DeleteReceivableChequeBankingCommand : ICommand
    {
        public DeleteReceivableChequeBankingCommand(long id)
        {
            Id = id;
        }

        public long Id { get; }
    }

    public class DeleteReceivableChequeBankingCommandHandler : ApplicationCommandHandler<DeleteReceivableChequeBankingCommand>
    {
        private readonly IReceivableChequeBankingsRepository receivableChequeBankingsRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public DeleteReceivableChequeBankingCommandHandler(
            IReceivableChequeBankingsRepository receivableChequeBankingsRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.receivableChequeBankingsRepository = receivableChequeBankingsRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task HandleAsync(DeleteReceivableChequeBankingCommand command, CancellationToken cancellationToken = default)
        {
            var receivableChequeBanking = await receivableChequeBankingsRepository.GetAsync(command.Id, cancellationToken);
            receivableChequeBanking.IfNull().Throw<NotFoundException>();
            
            // TODO: check if any logic is needed for receivable cheques
            
            receivableChequeBanking.Delete();
            
            await receivableChequeBankingsRepository.RemoveAsync(receivableChequeBanking, cancellationToken);
        }
    }
} 