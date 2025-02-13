using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class NotFoundException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.NotFound;
        private const int DefaultStatusCode = StatusCodes.Status401Unauthorized;
        private const string DefaultErrorCode = "not_found";

        public NotFoundException() 
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public NotFoundException(string message) 
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }
    }
}
