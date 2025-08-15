using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.ReceivableChecks
{
    public static class ReceivableCheckExceptions
    {
        public static BusinessException InvalidOperationException(string Number)
            => BusinessException.Create($"عملیاتی درخواستی برای چک شماره {Number} قابل اجرا نیست.");

        public static BusinessException InvalidTransactionIssueDateException(string Number)
            => BusinessException.Create($"تاریخ معتبر نیست. برای چک شماره {Number} تراکنشی بعد از این تاریخ شده است قبلا.");
    }
}
