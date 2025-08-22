using App.Shared.Domain.Exceptions;
using App.Framework;

namespace App.Shared
{
    public class ApplicationConfiguration
    {
        public static Dictionary<string, string> Messages => new()
        {
            { DefaultMessages.Keys.Messages.Success, "عملیات با موفقیت انچام شد." },
            { DefaultMessages.Keys.Errors.Internal, "خطایی رخ داده است." },
            { DefaultMessages.Keys.Errors.NotFound, "اطلاعات مورد نظر شما وجود ندارد یا ممکن است حذف شده باشد." },
            { DefaultMessages.Keys.Errors.BadRequest, "پارامترهای ورودی اشتباه است." },
            { DefaultMessages.Keys.Errors.Unauthorized, "شما دسترسی کافی برای انجام این عملیات را ندارید." },
            { DefaultMessages.Keys.Errors.UnprocessableEntity, "اطلاعات وارد شده صحیح نیست." },
            { DefaultMessages.Keys.Errors.Conflict, "اطلاعات مشابه وجود دارد." },
            { DefaultMessages.Keys.Errors.Concurrency, "اطلاعات توسط کاربر دیگری تغییر کرده است. دوباره تلاش کنید." },
            { DefaultMessages.Keys.Errors.PreconditionFailed, "پیش‌شرط لازم رعایت نشده است. لطفا علت را بررسی کرده و دوباره تلاش کنید." },
            { FieldConflictException.MessageKey, "{0} دیگری با همین {1} وجود دارد." },
        };
    }
}
