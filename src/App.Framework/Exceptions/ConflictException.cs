using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class ConflictException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Conflict;
        private const int DefaultStatusCode = StatusCodes.Status409Conflict;
        private const string DefaultErrorCode = "conflict";

        public ConflictException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public ConflictException(string message)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public static ConflictException Create(string message) => new ConflictException(message);
    }
}
