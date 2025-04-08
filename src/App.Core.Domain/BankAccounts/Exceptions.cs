using App.Core.Domain.Exceptions;

namespace App.Core.Domain.BankAccounts
{
    public static class Exceptions
    {
        public static FieldConflictExceptions BankAccountCodeConflictException() => FieldConflictExceptions.Create("حساب بانکی", "کد");
    }
}
