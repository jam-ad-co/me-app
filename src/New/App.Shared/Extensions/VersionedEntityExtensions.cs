using App.Framework.Domain.Entities;
using App.Framework.Exceptions;

namespace App.Shared.Extensions
{
    public static class VersionedEntityExtensions 
    {
        public static void EnsureVersionUnchanged(this IHaveVersion entity, int? expectedVersion) 
        {
            if (expectedVersion.HasValue
                && entity.Version != expectedVersion)
                throw new ConcurrencyException();
        }
    }
}
