using App.Core.Domain.Common.Items;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class DeleteItemCommand : ICommand
    {
        public DeleteItemCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteItemCommandHandler : ApplicationCommandHandler<DeleteItemCommand>
    {
        private readonly IItemsRepository itemsRepository;

        public DeleteItemCommandHandler(IItemsRepository itemsRepository)
        {
            this.itemsRepository = itemsRepository;
        }

        public override async Task HandleAsync(DeleteItemCommand command, CancellationToken cancellationToken = default)
        {
            var item = await itemsRepository.FindByIdAsync(command.Id, cancellationToken);
            
            item.IfNull().Throw<NotFoundException>();

            item.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            item.Delete();

            await itemsRepository.RemoveAsync(item, cancellationToken);
        }
    }
}
