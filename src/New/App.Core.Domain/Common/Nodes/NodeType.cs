using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.Nodes
{
    [Flags]
    public enum NodeType 
    {
        [Title("صندوق")]
        CashDesk = 1,

        [Title("حساب بانکی")]
        BankAccount = 2,

        [Title("کارتخوان")]
        Pos = 4,

        [Title("طرف حساب")]
        Party = 8,

        [Title("مرکز هزینه")]
        CostCenter = 16
    }
}
