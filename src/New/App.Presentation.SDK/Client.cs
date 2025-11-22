using App.Presentation.SDK.Models;
using System.Net.Http.Json;

namespace App.Presentation.SDK
{
    public class Client
    {
        private readonly HttpClient httpClient;

        internal Client(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
    }

    public class ClientBuilder
    {
        private string baseUrl = "https://api.example.com/";
        private TimeSpan timeout = TimeSpan.FromSeconds(30);

        public ClientBuilder UseBaseUrl(string url)
        {
            baseUrl = url;
            return this;
        }

        public ClientBuilder UseTimeout(TimeSpan timeout)
        {
            this.timeout = timeout;
            return this;
        }

        public Client Build()
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = timeout
            };

            return new Client(httpClient);
        }
    }

    internal static class HttpClientExtensions
    {
        public static async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(this HttpClient client, string uri, TRequest body, CancellationToken cancellationToken = default) 
        {
            try
            {
                var response = await client.PostAsJsonAsync(uri, cancellationToken);
                return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
            }
            catch (Exception)
            {
                return ApiResponse<TResponse>.Unknown();
            }
        }

        public static async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(this HttpClient client, string uri, TRequest body, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await client.PutAsJsonAsync(uri, body, cancellationToken);
                return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
            }
            catch (Exception)
            {
                return ApiResponse<TResponse>.Unknown();
            }
        }

        public static async Task<ApiResponse<TResponse>> DeleteAsync<TRequest, TResponse>(this HttpClient client, string uri, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await client.DeleteAsync(uri, cancellationToken);
                return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
            }
            catch (Exception)
            {
                return ApiResponse<TResponse>.Unknown();
            }
        }
    }
}
