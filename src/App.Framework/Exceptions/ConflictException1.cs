using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class ConflictException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Conflict;
        private const int DefaultStatusCode = StatusCodes.Status409Conflict;

        public ConflictException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
        }

        public ConflictException(string message)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
        }
    }
}
