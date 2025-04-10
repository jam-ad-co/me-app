using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Accounting.DetailedAccounts
{
    public static partial class DomainExceptions
    {
        public static FieldConflictExceptions DetailedAccountCodeConflictException() => FieldConflictExceptions.Create("حساب تفصیلی", "کد");
    }
}
