using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Categories.Exceptions
{
    public class CategoryTitleConflictException : FieldConflictExceptions
    {
        public CategoryTitleConflictException()
            : base("دسته‌بندی", "عنوان")
        {
        }
    }
}
