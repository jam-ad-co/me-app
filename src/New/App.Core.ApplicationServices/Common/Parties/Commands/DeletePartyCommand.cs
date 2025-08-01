using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class DeletePartyCommand : ICommand
    {
        public DeletePartyCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }

    public class DeletePartyCommandHandler : ApplicationCommandHandler<DeletePartyCommand>
    {
        private readonly IPartiesRepository partiesRepository;

        public DeletePartyCommandHandler(IPartiesRepository partiesRepository)
        {
            this.partiesRepository = partiesRepository;
        }

        public override async Task HandleAsync(DeletePartyCommand command, CancellationToken cancellationToken = default)
        {
            var party = await partiesRepository.GetAsync(command.Id, cancellationToken);
            party.IfNull().Throw<NotFoundException>();

            party.Delete();

            await partiesRepository.RemoveAsync(party, cancellationToken);
        }
    }
}
