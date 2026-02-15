using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class CreatePartyCommand : ICommand<int>
    {
        public CreatePartyCommand(string displayName, string code, short? groupId, PartyNature type, string nationalIdentityCode,
            string economicCode, bool isActive, PartyBalanceStatus openingBalanceStatus, decimal openingBalance)
        {
            DisplayName = displayName;
            Code = code;
            GroupId = groupId;
            Type = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;
            IsActive = isActive;
            OpeningBalanceStatus = openingBalanceStatus;
            OpeningBalance = openingBalance;
        }

        public string DisplayName { get; set; }
        public string Code { get; set; }
        public short? GroupId { get; set; }
        public PartyNature Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class CreatePartyCommandHandler : ApplicationCommandHandler<CreatePartyCommand, int>
    {
        private readonly IPartyRepository partyRepository;
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreatePartyCommandHandler(IPartyRepository partyRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.partyRepository = partyRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<int> HandleAsync(CreatePartyCommand command, CancellationToken cancellationToken = default)
        {
            if(string.IsNullOrWhiteSpace(command.Code))
                command.Code = await partyRepository.GenerateNextCodeAsync(FiscalPeriodId, cancellationToken);
            else
                await partyRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            await partyRepository.EnsureTitleIsUniqueAsync(command.DisplayName, cancellationToken);
            
            var id = await detailAccountRepository.GenerateNextIdAsync(cancellationToken);
            var party = new Party(id, command.DisplayName, command.Code, command.GroupId, command.Type,
                command.NationalIdentityCode, command.EconomicCode, command.IsActive,
                FiscalPeriodId, command.OpeningBalanceStatus, command.OpeningBalance);

            await partyRepository.AddAsync(party, cancellationToken);

            return id;
        }
    }
}
