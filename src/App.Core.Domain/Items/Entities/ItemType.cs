using System.ComponentModel;

namespace App.Core.Domain.Items.Entities
{
    public enum ItemType 
    {
        [Description("کالا")]
        Good = 1,

        [Description("خدمات")]
        Service = 2
    }
}
