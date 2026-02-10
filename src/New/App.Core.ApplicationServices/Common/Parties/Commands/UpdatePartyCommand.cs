using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class UpdatePartyCommand : ICommand
    {
        public UpdatePartyCommand(int id, string displayName, string code, short? groupId, PartyType type, string nationalIdentityCode, 
            string economicCode, bool isActive, int? version)
        {
            Id = id;
            DisplayName = displayName;
            Code = code;
            GroupId = groupId;
            Type = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;
            IsActive = isActive;
            Version = version;
        }

        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Code { get; set; }
        public short? GroupId { get; set; }
        public PartyType Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdatePartyCommandHandler : ApplicationCommandHandler<UpdatePartyCommand>
    {
        private readonly IPartiesRepository partiesRepository;
        private readonly INodesRepository nodesRepository;

        public UpdatePartyCommandHandler(IPartiesRepository partiesRepository,
            INodesRepository nodesRepository)
        {
            this.partiesRepository = partiesRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(UpdatePartyCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var party = await partiesRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || party is null).IfTrue().Throw<NotFoundException>();

            party.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = party.Code;

            if (party.Code != command.Code)
            {
                var codeExists = await partiesRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(PartyExceptions.PartyCodeConflictException);
            }

            node.Update(command.Code, command.DisplayName, command.IsActive);
            party.Update(command.DisplayName, command.Code, command.GroupId, command.Type, 
                command.NationalIdentityCode, command.EconomicCode, command.IsActive);

            await nodesRepository.UpdateAsync(node, cancellationToken);
            await partiesRepository.UpdateAsync(party, cancellationToken);
        }
    }
}
