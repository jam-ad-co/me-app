using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class UnprocessableEntityException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.UnprocessableEntity;
        private const int DefaultStatusCode = StatusCodes.Status422UnprocessableEntity;

        public UnprocessableEntityException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
        }

        public UnprocessableEntityException(string message) 
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
        }
    }
}
