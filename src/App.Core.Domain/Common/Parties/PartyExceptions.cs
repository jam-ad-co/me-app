using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Parties
{
    public static class PartyExceptions
    {
        public static FieldConflictExceptions PartyCodeConflictException() =>
            FieldConflictExceptions.Create("طرف حساب", "کد");
    }
}
