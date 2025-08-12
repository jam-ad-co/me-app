using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.ReceivableCheques
{
    public static class ReceivableChequeExceptions 
    {
        public static BusinessException ReceivableChequeInvalidStateException(string Number)
            => BusinessException.Create($"چک شماره {Number} در وضعیتی نیست که بتوانید عملیات درخواستی را اجرا کنید.");
    }
}
