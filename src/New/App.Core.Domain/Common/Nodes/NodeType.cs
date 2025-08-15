using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.Nodes
{
    public enum NodeType 
    {
        [Title("صندوق")]
        CashDesk,

        [Title("حساب بانکی")]
        BankAccount,

        [Title("کارتخوان")]
        Pos,

        [Title("طرف حساب")]
        Party,

        [Title("مرکز هزینه")]
        CostCenter
    }
}
