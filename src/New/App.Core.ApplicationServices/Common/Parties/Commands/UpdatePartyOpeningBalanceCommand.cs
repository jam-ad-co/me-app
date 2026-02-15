using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class UpdatePartyOpeningBalanceCommand : ICommand 
    {
        public UpdatePartyOpeningBalanceCommand(int id, PartyBalanceStatus openingBalanceStatus, decimal openingBalance, int? version)
        {
            Id = id;
            OpeningBalanceStatus = openingBalanceStatus;
            OpeningBalance = openingBalance;
            Version = version;
        }

        public int Id { get; set; }
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
        public int? Version { get; set; }
    }

    public class UpdatePartyOpeningBalanceCommandHandler : ApplicationCommandHandler<UpdatePartyOpeningBalanceCommand>
    {
        private readonly IPartyRepository partiesRepository;

        public UpdatePartyOpeningBalanceCommandHandler(IPartyRepository partiesRepository)
        {
            this.partiesRepository = partiesRepository;
        }

        public override async Task HandleAsync(UpdatePartyOpeningBalanceCommand command, CancellationToken cancellationToken = default)
        {
            var party = await partiesRepository.FindOrThrowAsync(command.Id, cancellationToken);
            party.EnsureVersionUnchanged(command.Version);

            party.UpdateOpeningBalance(FiscalPeriodId, command.OpeningBalanceStatus, command.OpeningBalance);
        }
    }
}
