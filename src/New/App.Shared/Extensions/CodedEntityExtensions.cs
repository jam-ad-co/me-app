using App.Shared.Domain.Entites;

namespace App.Shared.Extensions
{
    public static class CodedEntityExtensions 
    {
        public static bool CodeChanged(this IHaveCode entity, string expectedCode) 
        {
            return entity.Code != expectedCode;
        }
    }
}
