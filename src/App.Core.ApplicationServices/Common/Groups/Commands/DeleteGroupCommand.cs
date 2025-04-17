using App.Core.Domain.Common.Groups;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Groups.Commands
{
    public class DeleteGroupCommand : ICommand
    {
        public DeleteGroupCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteGroupCommandHandler : CommandHandler<DeleteGroupCommand>
    {
        private readonly IGroupsRepository groupsRepository;

        public DeleteGroupCommandHandler(IGroupsRepository groupsRepository)
        {
            this.groupsRepository = groupsRepository;
        }

        public override async Task HandleAsync(DeleteGroupCommand command, CancellationToken cancellationToken = default)
        {
            var group = await groupsRepository.GetAsync(command.Id, cancellationToken);
            group.IfNull().Throw<NotFoundException>();

            group.Delete();

            await groupsRepository.RemoveAsync(group, cancellationToken);
        }
    }
}
