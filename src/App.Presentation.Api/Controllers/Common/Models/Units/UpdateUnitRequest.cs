using System.ComponentModel.DataAnnotations;

namespace App.Presentation.Api.Controllers.Common.Models.Units
{
    public class UpdateUnitRequest
    {
        public string Title { get; set; }
        public int Version { get; set; }
    }

}
