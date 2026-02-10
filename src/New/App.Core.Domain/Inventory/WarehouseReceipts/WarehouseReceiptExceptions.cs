using App.Framework.Extensions.Enums;
using App.Shared.Domain.Exceptions;
using App.Shared.Enums;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public static class WarehouseReceiptExceptions 
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("رسید انبار", "شماره");

        public static BusinessException OpeningReceiptAlreadyExistsException()
            => BusinessException.Create("برای این دوره مالی قبلا موجودی ابتدای دوره ثبت شده است. برای هر سال تنها یک سند موجودی ابتدای دوره می‌تواند ثبت شود. در صورت نیاز سند قبلی رات ویرایش کنید.");

        public static BusinessException StocktakingConflictException()
            => BusinessException.Create("امکان اجرا عملیات درخواستی وجود ندارد. برای این انبار در این تاریخ یا بعد از آن انبارگردانی انجام شده است.");

        public static BusinessException UnauthorizedIssuerModificationException(IssuerSystem issuerSystem)
            => BusinessException.Create($"امکان تغییر سند وجود ندارد؛ این سند توسط زیرسیستم '{issuerSystem.Title}' صادر شده است.");
    }
}
