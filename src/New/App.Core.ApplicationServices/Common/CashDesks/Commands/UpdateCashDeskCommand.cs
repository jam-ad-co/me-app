using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class UpdateCashDeskCommand : ICommand
    {
        public UpdateCashDeskCommand(int id, string code, string title, bool isActive, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateCashDeskCommandHandler : ApplicationCommandHandler<UpdateCashDeskCommand>
    {
        private readonly ICashDeskRepository cashDeskRepository;

        public UpdateCashDeskCommandHandler(ICashDeskRepository cashDeskRepository)
        {
            this.cashDeskRepository = cashDeskRepository;
        }

        public override async Task HandleAsync(UpdateCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var cashDesk = await cashDeskRepository.FindOrThrowAsync(command.Id, cancellationToken);

            cashDesk.EnsureVersionUnchanged(command.Version);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = cashDesk.Code;
            else if(cashDesk.CodeChanged(command.Code))
                await cashDeskRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            if(cashDesk.TitleChanged(command.Title))    
                await cashDeskRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            cashDesk.Update(command.Code, command.Title, command.IsActive);
        }
    }
}
