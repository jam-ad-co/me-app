using App.Shared.Domain.Entites;

namespace App.Shared.Extensions
{
    public static class TitledEntityExtensions
    {
        public static bool TitleChanged(this IHaveTitle entity, string expectedTitle)
        {
            return entity.Title != expectedTitle;
        }
    }
}
