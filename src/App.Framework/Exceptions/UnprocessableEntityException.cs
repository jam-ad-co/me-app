using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class UnprocessableEntityException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.UnprocessableEntity;
        private const int DefaultStatusCode = StatusCodes.Status422UnprocessableEntity;
        private const string DefaultErrorCode = "unprocessable_entity";

        public UnprocessableEntityException()
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public UnprocessableEntityException(string message) 
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
        }

        public static UnprocessableEntityException Create() => new();

        public static UnprocessableEntityException Create(string message) => new(message);
    }
}
