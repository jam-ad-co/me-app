using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class ConcurrencyException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Concurrency;
        private const int DefaultStatusCode = StatusCodes.Status412PreconditionFailed;
        private const string DefaultErrorCode = "concurrency";

        public ConcurrencyException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public ConcurrencyException(string message)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }
    }
}
