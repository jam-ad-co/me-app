using App.Core.Domain.Common.Groups;

namespace App.Presentation.Api.Areas.Common.V1.Models.Groups
{
    public class CreateGroupRequest
    {
        public string Title { get; set; }
        public GroupType Type { get; set; }
    }
}
