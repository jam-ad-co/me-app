using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class CreatePosCommand : ICommand<int>
    {
        public CreatePosCommand(string code, string title, string terminalNumber, bool isActive, int bankAccountId)
        {
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
    }

    public class CreatePosCommandHandler : ApplicationCommandHandler<CreatePosCommand, int>
    {
        private readonly IPosRepository posRepository;
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreatePosCommandHandler(IPosRepository posRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.posRepository = posRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<int> HandleAsync(CreatePosCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await posRepository.GenerateNextCodeAsync(0, cancellationToken);
            else
                await posRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            await posRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken); 

            var id = await detailAccountRepository.GenerateNextIdAsync(cancellationToken);
            var pos = new Pos(id, command.Code, command.Title, command.TerminalNumber, 
                command.IsActive, command.BankAccountId, FiscalPeriodId);

            await posRepository.AddAsync(pos, cancellationToken);

            return id;
        }
    }
}
