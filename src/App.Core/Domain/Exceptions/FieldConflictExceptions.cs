using App.Framework.Exceptions;

namespace App.Core.Domain.Exceptions
{
    public class FieldConflictExceptions : ConflictException
    {
        public FieldConflictExceptions(string entityName, string fieldName)
            : base($"{entityName} دیگری با همین {fieldName} وجود دارد.")
        {
            
        }
    }
}
