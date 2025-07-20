using App.Framework.Extensions.Enums;

namespace App.Shared.Domain.DTOs
{
    public class EnumDto<T>
        where T : Enum
    {
        public EnumDto(T id)
        {
            Id = id;
        }

        public T Id { get; set; }
        public string Name => Id.Name();
        public string Title => Id.Title();
    }

    public static class EnumDtoExtensions
    {
        public static EnumDto<T> ToEnumDto<T>(this T value)
            where T : Enum
        {
            return new EnumDto<T>(value);
        }
    }
}
