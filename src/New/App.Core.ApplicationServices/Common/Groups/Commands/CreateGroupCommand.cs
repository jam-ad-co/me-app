using App.Core.Domain.Common.Groups;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Groups.Commands
{
    public class CreateGroupCommand : ICommand<short>
    {
        public CreateGroupCommand(string title, GroupType type)
        {
            Title = title;
            Type = type;
        }

        public string Title { get; set; }
        public GroupType Type { get; set; }
    }

    public class CreateGroupCommandHandler : ApplicationCommandHandler<CreateGroupCommand, short>
    {
        private readonly IGroupsRepository groupsRepository;

        public CreateGroupCommandHandler(IGroupsRepository groupsRepository)
        {
            this.groupsRepository = groupsRepository;
        }

        public override async Task<short> HandleAsync(CreateGroupCommand command, CancellationToken cancellationToken = default)
        {
            var titleIsDuplicate = await groupsRepository.TitleExistsAsync(command.Type, command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(GroupExceptions.GroupTitleConflictException);

            var id = await groupsRepository.GenerateNextIdAsync(cancellationToken);
            var group = new Group(id, command.Title, command.Type);

            await groupsRepository.AddAsync(group, cancellationToken);

            return id;
        }
    }
}
