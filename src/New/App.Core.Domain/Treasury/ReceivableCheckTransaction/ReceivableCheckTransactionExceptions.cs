using App.Core.Domain.Common.Nodes;
using App.Framework.Extensions.Enums;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.ReceivableCheckBankings
{
    public static class ReceivableCheckTransactionExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("سند", "شماره");

        public static BusinessException InvalidDebtorNodeException(ReceivableCheckTransactionType transactionType,
            params NodeType[] nodeTypes)
        {
            var transactionTypeName = transactionType.Title();
            var nodeTypeTitles = string.Join(" یا ", nodeTypes.Select(x => x.Title()));

            var message = $"برای عملیات '{transactionTypeName}' حساب مقابل، می بایست از نوع '{nodeTypeTitles}' باشد.";
            
            return BusinessException.Create(message);
        }
    }
}
