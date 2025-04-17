using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Accounting.Accounts
{
    public static class AccountExceptions
    {
        public static BusinessException AccountHasChildrenException() 
            => BusinessException.Create("حساب دارای زیر مجموعه است. امکان اجرای عملیات وجود ندارد.");

        public static BusinessException SubsidiaryAccountCannotHaveChildrenException() 
            => BusinessException.Create("حساب معین نمی تواند زیرمجموعه داشته باشد.");

        public static FieldConflictExceptions AccountCodeConflictException() 
            => FieldConflictExceptions.Create("حساب", "کد");

        public static FieldConflictExceptions AccountTitleConflictException() 
            => FieldConflictExceptions.Create("حساب", "عنوان");
    }
}
