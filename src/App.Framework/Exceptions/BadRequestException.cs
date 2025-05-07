using App.Framework.Validation;
using Microsoft.AspNetCore.Http;

namespace App.Framework.Exceptions
{
    public class BadRequestException : UserFriendlyException
    {
        private const string MessageKey = DefaultMessages.Keys.Errors.BadRequest;
        private const int DefaultStatusCode = StatusCodes.Status400BadRequest;
        private const string DefaultErrorCode = "bad_request";

        public BadRequestException(ValidationResult validationResult = null)
            : base(DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
            ValidationResult = validationResult;
        }

        public BadRequestException(string message, ValidationResult validationResult = null)
            : base(message ?? DefaultMessages.GetMessage(MessageKey))
        {
            StatusCode = DefaultStatusCode;
            ErrorCode = DefaultErrorCode;
            ValidationResult = validationResult;
        }

        public ValidationResult ValidationResult { get; private set; }

        public static BadRequestException Create(string message, ValidationResult validationResult = null) => new(message, validationResult);
        public static BadRequestException Create(ValidationResult validationResult = null) => new(validationResult);
    }
}
