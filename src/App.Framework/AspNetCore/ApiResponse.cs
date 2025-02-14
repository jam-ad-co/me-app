using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.Framework.AspNetCore
{
    public class ApiResponse
    {
        public const string SuccessStatus = "success";
        public const string ErrorStatus = "error";

        public ApiResponse(string status, string message, string errorCode, object errors)
        {
            Status = status;
            Message = message;
            ErrorCode = errorCode;
            Errors = errors;
        }

        public string Status { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public object Errors { get; set; }

        public static ApiResponse Error(string message, string errorCode = null, object errors = null)
        {
            return new ApiResponse(ErrorStatus, message, errorCode, errors);
        }

        public static ApiResponse<T> Success<T>(T data, string message = null)
        {
            return new ApiResponse<T>(data, SuccessStatus, message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Messages.Success), null, null);
        }

        public static OkObjectResult Ok<T>(T data, string message = null)
        {
            return new OkObjectResult(Success(data, message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Messages.Success)));
        }

        public static OkObjectResult NoContent(string message = null)
        {
            return new OkObjectResult(new ApiResponse(SuccessStatus, message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Messages.Success), null, null));
        }

        public static NotFoundObjectResult NotFound(string message = null, string errorCode = "404", object errors = null)
        {
            return new NotFoundObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.NotFound), errorCode, errors));
        }

        public static BadRequestObjectResult BadRequest(string message = null, string errorCode = "400", object errors = null)
        {
            return new BadRequestObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.BadRequest), errorCode, errors));
        }

        public static ObjectResult Unauthorized(string message = null, string errorCode = "401", object errors = null)
        {
            var result = new ObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.Unauthorized), errorCode, errors));
            result.StatusCode = StatusCodes.Status401Unauthorized;
            return result;
        }

        public static UnprocessableEntityObjectResult UnprocessableEntity(string message = null, string errorCode = "422", object errors = null)
        {
            return new UnprocessableEntityObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.UnprocessableEntity), errorCode, errors));
        }

        public static ConflictObjectResult Conflict(string message = null, string errorCode = "409", object errors = null)
        {
            return new ConflictObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.Conflict), errorCode, errors));
        }

        public static ObjectResult Internal(string message = null, string errorCode = "500", object errors = null)
        {
            var result = new ObjectResult(Error(message ?? DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.Internal), errorCode, errors));
            result.StatusCode = StatusCodes.Status500InternalServerError;
            return result;
        }
    }

    public class ApiResponse<T> : ApiResponse
    {
        public ApiResponse(T data, string status, string message, string errorCode, object errors)
            : base(status, message, errorCode, errors)
        {
            Data = data;
        }

        public T Data { get; set; }
    }
}
