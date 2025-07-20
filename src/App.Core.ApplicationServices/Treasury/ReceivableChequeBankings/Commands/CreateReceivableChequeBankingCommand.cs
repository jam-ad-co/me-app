using App.Core.ApplicationsServices;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.ReceivableChequeBankings;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.ReceivableChequeBankings.Commands
{
    public class CreateReceivableChequeBankingCommand : ICommand<long>
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public ReceivableChequeBankingOperation Operation { get; set; }
        public int DetailedAccountId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public List<long> Items { get; set; } = [];
    }

    public class CreateReceivableChequeBankingCommandHandler : ApplicationCommandHandler<CreateReceivableChequeBankingCommand, long>
    {
        private readonly IReceivableChequeBankingsRepository receivableChequeBankingsRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public CreateReceivableChequeBankingCommandHandler(
            IReceivableChequeBankingsRepository receivableChequeBankingsRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.receivableChequeBankingsRepository = receivableChequeBankingsRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task<long> HandleAsync(CreateReceivableChequeBankingCommand command, CancellationToken cancellationToken = default)
        {
            var id = await receivableChequeBankingsRepository.GenerateNextIdAsync(cancellationToken);
            var receivableChequeBanking = new ReceivableChequeBanking(command.Number, command.SecondaryNumber, command.Operation,
                command.DetailedAccountId, command.Date, command.Description, FinancialPeriodId);

            foreach (var receivableChequeId in command.Items)
            {
                var receivableCheque = await receivableChequesRepository.GetAsync(receivableChequeId, cancellationToken);
                receivableCheque.IfNull().Throw(BusinessException.Create($"چک وارد شده معتبر نیست."));

                switch (command.Operation)
                {
                    case ReceivableChequeBankingOperation.Deposit:
                        receivableCheque.Deposit(1, command.DetailedAccountId, "", id, command.Date);
                        break;

                    case ReceivableChequeBankingOperation.Collect:
                        receivableCheque.Collect(1, command.DetailedAccountId, "", id, command.Date);
                        break;

                    case ReceivableChequeBankingOperation.Protest:
                        receivableCheque.Protest(1, command.DetailedAccountId, "", id, command.Date);
                        break;
                }

                receivableChequeBanking.AddItem(receivableChequeId);
            }

            receivableChequeBanking.FinalizeCreation();

            await receivableChequeBankingsRepository.AddAsync(receivableChequeBanking, cancellationToken);

            return id;
        }
    }
} 