using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class UnauthorizedException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.Unauthorized;
        private const int DefaultStatusCode = StatusCodes.Status401Unauthorized;
        private const string DefaultErrorCode = "unauthorized";

        public UnauthorizedException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public UnauthorizedException(string message)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }
    }
}
