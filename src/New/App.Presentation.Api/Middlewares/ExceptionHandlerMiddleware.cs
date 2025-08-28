using App.Framework;
using App.Framework.AspNetCore;
using App.Framework.Exceptions;
using Newtonsoft.Json;

namespace App.Presentation.Api.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (BadRequestException ex) 
            {
                await HandleBadRequestExceptionAsync(httpContext, ex);
            }
            catch (UserFriendlyException ex)
            {
                await HandleUserFrienlyExceptionAsync(httpContext, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleUserFrienlyExceptionAsync(HttpContext context, UserFriendlyException exception)
        {
            var response = ApiResponse.Error(exception.Message, exception.ErrorCode);
            await WriteResponse(context, exception.StatusCode, response);
        }

        private async Task HandleBadRequestExceptionAsync(HttpContext context, BadRequestException exception)
        {
            var response = ApiResponse.Error(exception.Message, exception.ErrorCode, exception.ValidationResult?.Errors);
            await WriteResponse(context, exception.StatusCode, response);
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = ApiResponse.Error(DefaultMessages.GetMessage(DefaultMessages.Keys.Errors.Internal), "internal");
            await WriteResponse(context, StatusCodes.Status500InternalServerError, response);
        }

        private async Task WriteResponse(HttpContext context, int statusCode, object response)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }
    }

    public static class ExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlerMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlerMiddleware>();
        }
    }
}
