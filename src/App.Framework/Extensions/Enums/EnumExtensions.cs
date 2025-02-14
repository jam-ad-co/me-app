using System.ComponentModel;
using System.Reflection;

namespace App.Framework.Extensions.Enums
{
    public static class EnumExtensions
    {
        public static T Get<T>(this Enum value)
            where T : Attribute
        {
            var field = value.GetType().GetField(value.ToString());
            return field.GetCustomAttribute<T>();
        }

        public static string Description(this Enum value)
        {
            var attribute = value.Get<DescriptionAttribute>();
            if (attribute is null)
                return value.ToString();
            else
                return attribute.Description;
        }

        public static string Name(this Enum value)
        {
            var attribute = value.Get<NameAttribute>();
            if (attribute is null)
                return value.ToString();
            else
                return attribute.Name;
        }

        public static string Title(this Enum value)
        {
            var attribute = value.Get<TitleAttribute>();
            if (attribute is null)
                return value.ToString();
            else
                return attribute.Title;
        }
    }
}
