using App.Framework.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace App.Shared.AspNetCore
{
    public static class HttpRequestExtensions
    {
        public static int? GetIfMatchHeader(this HttpRequest request)
        {
            if (!request.Headers.TryGetValue("If-Match", out var ifMatch) || StringValues.IsNullOrEmpty(ifMatch))
                return null;

            var value = ifMatch.ToString().Trim();

            if (value == "*")
                return null;

            if (int.TryParse(value, out var version))
                return version;

            throw new PreconditionFailedException("مقدار ارسالی برای هدر If-Match معتبر نیست.");
        }
    }
}
