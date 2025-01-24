using App.Framework.Exceptions;
using App.Framework.Validation;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace App.Presentation.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {

            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = StatusCodes.Status500InternalServerError;
            var message = "خطایی رخ داده است.";

            if (exception is ValidationException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                message = exception.Message;
            }
            else if (exception is ConflictException)
            {
                statusCode = StatusCodes.Status409Conflict;
                message = exception.Message;
            }
            else if (exception is ConcurrencyException
                || exception is DbUpdateConcurrencyException)
            {
                statusCode = StatusCodes.Status409Conflict;
                message = "اطلاعات تغییر کرده است. دوباره تلاش  کنید.";
            }            
            else if (exception is NotFoundException)
            {
                statusCode = StatusCodes.Status404NotFound;
                message = "اطلاعات مورد نظر شما وجود ندارد یا ممکن است حذف شده باشد.";
            }
            else if (exception is UserFriendlyException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                message = exception.Message;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = new
            {
                message,
            };

            return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
