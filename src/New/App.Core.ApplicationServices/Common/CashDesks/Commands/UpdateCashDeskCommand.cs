using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly ICashDesksRepository cashDesksRepository;
        private readonly INodesRepository nodesRepository;

        public UpdateCashDeskCommandHandler(ICashDesksRepository cashDesksRepository,
            INodesRepository nodesRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(UpdateCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var cashDesk = await cashDesksRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || cashDesk is null).IfTrue().Throw<NotFoundException>();

            cashDesk.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = cashDesk.Code;

            if (command.Code != cashDesk.Code)
            {
                var codeIsDuplicate = await cashDesksRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxCodeConflictException);
            }

            if (command.Title != cashDesk.Title)
            {
                var codeIsDuplicate = await cashDesksRepository.TitleExistsAsync(command.Title, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxCodeConflictException);
            }

            node.Update(command.Code, command.Title, command.IsActive);
            cashDesk.Update(command.Code, command.Title, command.IsActive);

            await nodesRepository.UpdateAsync(node, cancellationToken);
            await cashDesksRepository.UpdateAsync(cashDesk, cancellationToken);
        }
    }
}
