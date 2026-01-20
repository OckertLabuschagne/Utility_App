using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace VelocityEHS.Common.Checklist.Utilities.Authentication
{
    public class DefaultTokenProvider
    {
        readonly IHttpClientFactory _httpClientFactory;

        readonly AuthenticationOptions _authenticationOptions;

        readonly IHttpContextAccessor _httpContextAccessor;

        public DefaultTokenProvider()
        {
        }

        /// <summary>
        /// Gets a token by making a request using the client_credentials grant type.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns></returns>
        public async Task<string> GetClientTokenAsync(CancellationToken cancelationToken = default)
        {
            if(!IsConfigValid())
            {
                return "";
            }

            var httpClient = BuildHttpClient();
            var request = BuildRequest();

            var tokenResponse = await httpClient.RequestClientCredentialsTokenAsync(request, cancelationToken);

            if (tokenResponse.IsError)
            {
                Console.WriteLine(tokenResponse.ErrorDescription);

                return "";
            }


            return tokenResponse.AccessToken;
        }

        public async Task<string> GetCurrentUserTokenAsync()
        {
            var token = await _httpContextAccessor.HttpContext
                                                  .GetTokenAsync(OAuth2IntrospectionDefaults.AuthenticationScheme, "access_token");

            return token;
        }

        private bool IsConfigValid()
        {
            var isValid = true;

            if(string.IsNullOrWhiteSpace(_authenticationOptions.Authority))
            {
                isValid = false;
            }

            if(string.IsNullOrWhiteSpace(_authenticationOptions.TokenEndpointPath))
            {
                isValid = false;
            }

            if(string.IsNullOrWhiteSpace(_authenticationOptions.ClientId) || string.IsNullOrWhiteSpace(_authenticationOptions.ClientSecret))
            {
                isValid = false;
            }

            return isValid;
        }

        private HttpClient BuildHttpClient()
        {
            var httpClient = new HttpClient();

            return httpClient;
        }

        private ClientCredentialsTokenRequest BuildRequest()
        {
            var address = new UriBuilder(_authenticationOptions.Authority);
            address.Path = _authenticationOptions.TokenEndpointPath;

            return new ClientCredentialsTokenRequest
            {
                Address = address.ToString(),
                ClientId = _authenticationOptions.ClientId,
                ClientSecret = _authenticationOptions.ClientSecret
            };
        }
    }
}