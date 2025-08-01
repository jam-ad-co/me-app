using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Parties
{
    public static class PartyExceptions
    {
        public static FieldConflictException PartyCodeConflictException() =>
            FieldConflictException.Create("طرف حساب", "کد");
    }
}
