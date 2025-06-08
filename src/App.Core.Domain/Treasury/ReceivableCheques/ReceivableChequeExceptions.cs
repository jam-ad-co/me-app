using App.Core.Domain.Exceptions;
using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Treasury.ReceivableCheques
{
    public static class ReceivableChequeExceptions 
    {
        public static BusinessException InvalidChequeStateOperationException(string number, ReceivableChequeState currecntState)
            => new($"چک شماره {number} در وضعیت {currecntState.Title} است و عملیاتی درخواستی برای آن مجاز نیست.");

        public static BusinessException InvalidChequeStateOperationException(ReceivableCheque cheque) 
            => InvalidChequeStateOperationException(cheque.Number, cheque.State);
    }
}
