using App.Framework;
using App.Framework.Exceptions;

namespace App.Shared.Domain.Exceptions
{
    public class FieldConflictException : ConflictException
    {
        public const string MessageKey = "Errors.FieldConflict";
        public FieldConflictException(string entityName, string fieldName)
            : base(string.Format(DefaultMessages.GetMessage(MessageKey), entityName, fieldName))
        {
        }

        public static FieldConflictException Create(string entityName, string fieldName) => new(entityName, fieldName);
    }
}
