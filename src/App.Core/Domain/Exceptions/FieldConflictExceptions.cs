using App.Framework;
using App.Framework.Exceptions;

namespace App.Core.Domain.Exceptions
{
    public class FieldConflictExceptions : ConflictException
    {
        public const string MessageKey = "Errors.FieldConflict";
        public FieldConflictExceptions(string entityName, string fieldName)
            : base(string.Format(DefaultMessages.GetMessage(MessageKey), entityName, fieldName))
        {
        }

        public static FieldConflictExceptions Create(string entityName, string fieldName) => new(entityName, fieldName);
    }
}
