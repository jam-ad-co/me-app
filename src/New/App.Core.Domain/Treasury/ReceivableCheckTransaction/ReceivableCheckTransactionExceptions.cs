using App.Core.Domain.Common.DetailAccounts;
using App.Framework.Extensions.Enums;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.ReceivableCheckBankings
{
    public static class ReceivableCheckTransactionExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("سند", "شماره");

        public static BusinessException InvalidDebtorNodeException(ReceivableCheckTransactionType transactionType,
            params DetailAccountType[] accountTypes)
        {
            var transactionTypeName = transactionType.Title();
            var nodeTypeTitles = string.Join(" یا ", accountTypes.Select(x => x.Title()));

            var message = $"برای عملیات '{transactionTypeName}' حساب مقابل، می بایست از نوع '{nodeTypeTitles}' باشد.";
            
            return BusinessException.Create(message);
        }
    }
}
