using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class UpdatePosCommand : ICommand
    {
        public UpdatePosCommand(int id, string code, string title, string terminalNumber, bool isActive, int bankAccountId, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
        public int? Version { get; set; }
    }

    public class UpdatePosCommandHandler : ApplicationCommandHandler<UpdatePosCommand>
    {
        private readonly IPosRepository posRepository;

        public UpdatePosCommandHandler(IPosRepository posRepository)
        {
            this.posRepository = posRepository;
        }

        public override async Task HandleAsync(UpdatePosCommand command, CancellationToken cancellationToken = default)
        {
            var pos = await posRepository.FindOrThrowAsync(command.Id, cancellationToken);

            pos.EnsureVersionUnchanged(command.Version);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = pos.Code;
            else if(pos.CodeChanged(command.Code))
                await posRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            if(pos.TitleChanged(command.Title))
                await posRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            pos.Update(command.Code, command.Title, command.TerminalNumber, command.IsActive, command.BankAccountId);
        }
    }
}
