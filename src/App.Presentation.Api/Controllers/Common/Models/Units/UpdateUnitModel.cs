using System.ComponentModel.DataAnnotations;

namespace App.Presentation.Api.Controllers.Common.Models.Units
{
    public class UpdateUnitModel
    {
        [Required]
        [StringLength(256, MinimumLength = 1)]
        public string Name { get; set; }

        [Required]
        public int Version { get; set; }
    }

}
