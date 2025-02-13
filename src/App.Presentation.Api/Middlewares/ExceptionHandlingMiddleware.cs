using App.Framework;
using App.Framework.AspNetCore;
using App.Framework.Exceptions;
using Newtonsoft.Json;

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

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = StatusCodes.Status500InternalServerError;
            var message = DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.Internal);

            if (exception is UserFriendlyException userFriendlyException)
            {
                statusCode = userFriendlyException.StatusCode;
                message = userFriendlyException.Message;
            }

            var result = ApiResponse.Error(message, statusCode.ToString());

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonConvert.SerializeObject(result));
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
