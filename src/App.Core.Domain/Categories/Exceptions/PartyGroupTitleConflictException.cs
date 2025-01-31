using App.Framework.Exceptions;

namespace App.Core.Domain.Categories.Exceptions
{
    public class CategoryTitleConflictException : ConflictException
    {
        public CategoryTitleConflictException()
            : base("دسته‌بندی دیگری با همین عنوان وجود دارد.")
        {
        }
    }
}
