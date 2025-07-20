using App.Core.ApplicationsServices;
using App.Core.Domain.Treasury.ReceivableChequeBankings;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Core.Enums;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.ReceivableChequeBankings.Commands
{
    public class UpdateReceivableChequeBankingCommand : ICommand
    {
        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int DetailedAccountId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }
        public List<Item> Items { get; set; } = [];

        public class Item
        {
            public long ReceivableChequeId { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }

    public class UpdateReceivableChequeBankingCommandHandler : ApplicationCommandHandler<UpdateReceivableChequeBankingCommand>
    {
        private readonly IReceivableChequeBankingsRepository receivableChequeBankingsRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public UpdateReceivableChequeBankingCommandHandler(
            IReceivableChequeBankingsRepository receivableChequeBankingsRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.receivableChequeBankingsRepository = receivableChequeBankingsRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task HandleAsync(UpdateReceivableChequeBankingCommand command, CancellationToken cancellationToken = default)
        {
            var receivableChequeBanking = await receivableChequeBankingsRepository.GetAsync(command.Id, cancellationToken);
            receivableChequeBanking.IfNull().Throw<NotFoundException>();
            receivableChequeBanking.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();
            
            receivableChequeBanking.Update(command.Number, command.SecondaryNumber, command.DetailedAccountId, command.Date, command.Description);

            await UpdateItems(command, receivableChequeBanking, cancellationToken);
            
            receivableChequeBanking.FinalizeUpdate();

            await receivableChequeBankingsRepository.UpdateAsync(receivableChequeBanking, cancellationToken);
        }

        private async Task UpdateItems(UpdateReceivableChequeBankingCommand command, ReceivableChequeBanking receivableChequeBanking, CancellationToken cancellationToken)
        {
            foreach (var item in command.Items)
            {
                if (item.ChangeType == ChangeType.Unchanged)
                    continue;
                
                var receivableCheque = await receivableChequesRepository.GetAsync(item.ReceivableChequeId, cancellationToken);
                // TODO: Add validation based on operation

                switch (item.ChangeType)
                {
                    case ChangeType.Added:
                        receivableChequeBanking.AddItem(item.ReceivableChequeId);
                        break;
                    case ChangeType.Deleted:
                        receivableChequeBanking.DeleteItem(item.ReceivableChequeId);
                        break;
                }
            }
        }
    }
} 