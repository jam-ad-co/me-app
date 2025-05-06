using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Accounting.DetailedAccounts
{
    public static class DetailedAccountExceptions
    {
        public static FieldConflictException DetailedAccountCodeConflictException() 
            => FieldConflictException.Create("حساب تفصیلی", "کد");
    }
}
