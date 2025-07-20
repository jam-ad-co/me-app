using App.Framework.Exceptions;

namespace App.Shared.Domain.Exceptions
{
    public class BusinessException : UnprocessableEntityException
    {
        private const string DefaultErrorCode = "business";
        public BusinessException()
            : base()
        {
            ErrorCode = DefaultErrorCode;
        }

        public BusinessException(string message) 
            : base(message)
        {
            ErrorCode = DefaultErrorCode;
        }

        public static new BusinessException Create() => new();

        public static new BusinessException Create(string message) => new(message);
    }
}
