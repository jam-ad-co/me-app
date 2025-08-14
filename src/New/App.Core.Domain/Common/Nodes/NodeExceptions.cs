using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Nodes
{
    public static class NodeExceptions 
    {
        public static FieldConflictException NodeCodeConflictException()
            => FieldConflictException.Create("حساب", "کد");
    }
}
