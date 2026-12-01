
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace FixFlowMvc.Helpers
{
    public class ApiClientHelper
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiClientHelper(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<HttpClient> GetAuthenticatedClientAsync()
        {
            var client = _httpClientFactory.CreateClient("FixFlowApi");

            var httpContext = _httpContextAccessor.HttpContext;

            var token = await httpContext.GetTokenAsync("access_token");

            // TEMPORARY DEBUG CHECK
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new Exception("JWT token was not found in the MVC authentication ticket.");
            }

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return client;
        }
    }
}
