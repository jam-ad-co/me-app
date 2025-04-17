using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Accounting.DetailedAccounts
{
    public static class DetailedAccountExceptions
    {
        public static FieldConflictExceptions DetailedAccountCodeConflictException() 
            => FieldConflictExceptions.Create("حساب تفصیلی", "کد");
    }
}
