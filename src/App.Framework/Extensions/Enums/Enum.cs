namespace App.Framework.Extensions.Enums
{
    public static class Enum<T> 
        where T : Enum
    {
        public static List<T> ToList()
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .ToList();
        }
    }
}
