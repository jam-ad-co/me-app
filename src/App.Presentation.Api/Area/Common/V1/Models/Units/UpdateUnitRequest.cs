using System.ComponentModel.DataAnnotations;

namespace App.Presentation.Api.Area.Common.V1.Models.Units
{
    public class UpdateUnitRequest
    {
        public string Title { get; set; }
        public int Version { get; set; }
    }

}
