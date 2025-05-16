using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class CreatePartyCommand : ICommand<int>
    {
        public CreatePartyCommand(string displayName, string code, short? groupId, PartyType type, string nationalIdentityCode, string economicCode,
            bool isActive, PartyBalanceStatus openingBalanceStatus, decimal openingBalance)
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
        public PartyType Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class CreatePartyCommandHandler : ApplicationCommandHandler<CreatePartyCommand, int>
    {
        private readonly IPartiesRepository partiesRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreatePartyCommandHandler(IPartiesRepository partiesRepository,
            IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.partiesRepository = partiesRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<int> HandleAsync(CreatePartyCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await partiesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(PartyExceptions.PartyCodeConflictException);

            var id = await partiesRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = detailedAccountId;

            var party = new Party(id, command.DisplayName, command.Code, command.GroupId, command.Type, command.NationalIdentityCode,
                command.EconomicCode, command.IsActive, detailedAccountId, FinancialPeriodId, command.OpeningBalanceStatus, command.OpeningBalance);

            await partiesRepository.AddAsync(party, cancellationToken);

            return id;
        }
    }
}
