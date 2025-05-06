using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Accounting.Accounts
{
    public static class AccountExceptions
    {
        public static BusinessException AccountHasChildrenException() 
            => BusinessException.Create("حساب دارای زیر مجموعه است. امکان اجرای عملیات وجود ندارد.");

        public static BusinessException SubsidiaryAccountCannotHaveChildrenException() 
            => BusinessException.Create("حساب معین نمی تواند زیرمجموعه داشته باشد.");

        public static FieldConflictException AccountCodeConflictException() 
            => FieldConflictException.Create("حساب", "کد");

        public static FieldConflictException AccountTitleConflictException() 
            => FieldConflictException.Create("حساب", "عنوان");
    }
}
