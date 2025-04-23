using App.Core.Domain.Common.CashBoxes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CashBoxes.Commands
{
    public class UpdateCashBoxCommand : ICommand
    {
        public UpdateCashBoxCommand(short id, string code, string title, bool isActive, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }

    public class UpdateCashBoxCommandHandler : CommandHandler<UpdateCashBoxCommand>
    {
        private readonly ICashBoxesRepository cashBoxesRepository;

        public UpdateCashBoxCommandHandler(ICashBoxesRepository cashBoxesRepository)
        {
            this.cashBoxesRepository = cashBoxesRepository;
        }

        public override async Task HandleAsync(UpdateCashBoxCommand command, CancellationToken cancellationToken = default)
        {
            var cashBox = await cashBoxesRepository.GetAsync(command.Id, cancellationToken);
            cashBox.IfNull().Throw<NotFoundException>();

            cashBox.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Code != cashBox.Code) 
            {
                var codeIsDuplicate = await cashBoxesRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(CashBoxesExceptions.CashBoxCodeConflictException);
            }

            if (command.Title != cashBox.Title)
            {
                var codeIsDuplicate = await cashBoxesRepository.TitleExistsAsync(command.Title, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(CashBoxesExceptions.CashBoxCodeConflictException);
            }

            cashBox.Update(command.Code, command.Title, command.IsActive);

            await cashBoxesRepository.UpdateAsync(cashBox, cancellationToken);
        }
    }
}
