using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class PreconditionFailedException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Concurrency;
        private const int DefaultStatusCode = StatusCodes.Status412PreconditionFailed;
        private const string DefaultErrorCode = "precondition_failed";

        public PreconditionFailedException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public PreconditionFailedException(string message)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }
    }
}
