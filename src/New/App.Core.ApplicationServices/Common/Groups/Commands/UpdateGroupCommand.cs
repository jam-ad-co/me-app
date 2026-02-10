using App.Core.Domain.Common.Groups;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Groups.Commands
{
    public class UpdateGroupCommand : ICommand
    {
        public UpdateGroupCommand(short id, string title, int? version)
        {
            Id = id;
            Title = title;
            Version = version;
        }

        public short Id { get; set; }
        public string Title { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateGroupCommandHandler : ApplicationCommandHandler<UpdateGroupCommand>
    {
        private readonly IGroupsRepository groupsRepository;

        public UpdateGroupCommandHandler(IGroupsRepository groupsRepository)
        {
            this.groupsRepository = groupsRepository;
        }

        public override async Task HandleAsync(UpdateGroupCommand command, CancellationToken cancellationToken = default)
        {
            var group = await groupsRepository.GetByIdAsync(command.Id, cancellationToken);
            group.IfNull().Throw<NotFoundException>();

            group.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Title != group.Title)
            {
                var titleIsDuplicate = await groupsRepository.TitleExistsAsync(group.Type, command.Title, cancellationToken);
                titleIsDuplicate.IfTrue().Throw(GroupExceptions.GroupTitleConflictException);
            }

            group.Update(command.Title);

            await groupsRepository.UpdateAsync(group);
        }
    }
}
