using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.DetailAccounts;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class CreateCashDeskCommand : ICommand<int>
    {
        public CreateCashDeskCommand(string code, string title, bool isActive, decimal openingBalance)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
            OpeningBalance = openingBalance;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class CreateCashDeskCommandHandler : ApplicationCommandHandler<CreateCashDeskCommand, int>
    {
        private readonly ICashDeskRepository cashDeskRepository;
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreateCashDeskCommandHandler(ICashDeskRepository cashDeskRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.cashDeskRepository = cashDeskRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<int> HandleAsync(CreateCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await cashDeskRepository.GenerateNextCodeAsync(0, cancellationToken);
            else
                await cashDeskRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);  

            await cashDeskRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken); 

            var id = await detailAccountRepository.GenerateNextIdAsync(cancellationToken);
            var cashDesk = new CashDesk(id, command.Code, command.Title, command.IsActive, FiscalPeriodId, command.OpeningBalance);
            
            await cashDeskRepository.AddAsync(cashDesk, cancellationToken);

            return id;
        }
    }
}
