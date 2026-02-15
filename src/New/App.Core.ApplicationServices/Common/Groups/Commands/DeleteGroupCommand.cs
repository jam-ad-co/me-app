using App.Core.Domain.Common.Groups;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Groups.Commands
{
    public class DeleteGroupCommand : ICommand
    {
        public DeleteGroupCommand(short id, int? version)
        {
            Id = id;
            Version = version;
        }

        public short Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteGroupCommandHandler : ApplicationCommandHandler<DeleteGroupCommand>
    {
        private readonly IGroupsRepository groupsRepository;

        public DeleteGroupCommandHandler(IGroupsRepository groupsRepository)
        {
            this.groupsRepository = groupsRepository;
        }

        public override async Task HandleAsync(DeleteGroupCommand command, CancellationToken cancellationToken = default)
        {
            var group = await groupsRepository.FindByIdAsync(command.Id, cancellationToken);
            
            group.IfNull().Throw<NotFoundException>();

            group.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            group.Delete();

            await groupsRepository.RemoveAsync(group, cancellationToken);
        }
    }
}
