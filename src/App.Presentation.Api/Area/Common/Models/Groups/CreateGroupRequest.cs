using App.Core.Domain.Common.Groups;

namespace App.Presentation.Api.Area.Common.Models.Groups
{
    public class CreateGroupRequest
    {
        public string Title { get; set; }
        public GroupType Type { get; set; }
    }

    public class UpdateGroupRequest
    {
        public string Title { get; set; }
        public int Version { get; set; }
    }
}
