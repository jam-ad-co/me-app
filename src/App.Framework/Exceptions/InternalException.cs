using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class InternalException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Internal;
        private const int DefaultStatusCode = StatusCodes.Status500InternalServerError;
        private const string DefaultErrorCode = "internal";

        public InternalException(Exception exception)
            : base(DefaultMessages.GetMessage(MessageKey), exception)
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public InternalException(string message, Exception exception)
            : base(message ?? DefaultMessages.GetMessage(MessageKey), exception)
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }
    }
}
