using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class UpdatePartyCommand : ICommand
    {
        public UpdatePartyCommand(int id, string displayName, string code, short? groupId, PartyNature type, string nationalIdentityCode, 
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
        public PartyNature Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdatePartyCommandHandler : ApplicationCommandHandler<UpdatePartyCommand>
    {
        private readonly IPartyRepository partyRepository;

        public UpdatePartyCommandHandler(IPartyRepository partyRepository)
        {
            this.partyRepository = partyRepository;
        }
        public override async Task HandleAsync(UpdatePartyCommand command, CancellationToken cancellationToken = default)
        {
            var party = await partyRepository.FindOrThrowAsync(command.Id, cancellationToken);

            party.EnsureVersionUnchanged(command.Version);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = party.Code;
            else if(party.CodeChanged(command.Code))
                await partyRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            if(party.TitleChanged(command.DisplayName))
                await partyRepository.EnsureTitleIsUniqueAsync(command.DisplayName, cancellationToken);

            party.Update(command.DisplayName, command.Code, command.GroupId, command.Type,
                command.NationalIdentityCode, command.EconomicCode, command.IsActive);
        }
    }
}
