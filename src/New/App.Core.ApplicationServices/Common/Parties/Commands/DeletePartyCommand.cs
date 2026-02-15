using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class DeletePartyCommand : ICommand
    {
        public DeletePartyCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeletePartyCommandHandler : ApplicationCommandHandler<DeletePartyCommand>
    {
        private readonly IPartyRepository partyRepository;

        public DeletePartyCommandHandler(IPartyRepository partyRepository)
        {
            this.partyRepository = partyRepository;
        }

        public override async Task HandleAsync(DeletePartyCommand command, CancellationToken cancellationToken = default)
        {
            var party = await partyRepository.FindOrThrowAsync(command.Id, cancellationToken);
            party.EnsureVersionUnchanged(command.Version);

            party.Delete();

            await partyRepository.RemoveAsync(party, cancellationToken);
        }
    }
}
