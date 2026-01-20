using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Web;
using System.Windows.Forms;

using GraphQLParser;

using RestSharp;
using RestSharp.Authenticators;

using Utilities.Models.HTTP;

namespace Utilities.Services
{
    public class JWTService
    {
        static string _baseUrl,
            _domain,
            _systemUserName,
            _systemUserPassword,
            _userAgent,
            _redirectURL,
            _clientId,
            _clientSecret;

        public static string GetToken(string baseUrl
            , string domain
            , string systemUserName
            , string systemUserPassword
            , string userAgent
            , string redirectURL
            , string clientId
            , string clientSecret)
        {
            _baseUrl = baseUrl;
            _domain = domain;
            _systemUserName = systemUserName;
            _systemUserPassword = systemUserPassword;
            _userAgent = userAgent;
            _redirectURL = redirectURL;
            _clientId = clientId;
            _clientSecret = clientSecret;

            // 1. Get Cookie
            var cookie = GetCookie();

            // 2. Authenticate
            cookie = Authenticate(cookie);

            // 3. Authorize
            var authorizationCode = Authorize(cookie);

            // 4. Exchange Authorization Code for Token
            if (authorizationCode != null)
            {
                var tokenResponse = ExchangeAuthorizationCodeForToken(cookie, authorizationCode);

                return tokenResponse?.Data?.Access_Token;
            }
            return "Fail to get JWT.";
        }

        private static Cookie GetCookie()
        {
            var urlSession = $"{_baseUrl}/login";

            var options = new RestClientOptions(urlSession)
            {
                ThrowOnAnyError = true,
                MaxTimeout = 30000
            };

            var client = new RestClient(options);
            var request = new RestRequest { Method = Method.Get };

            try
            {
                var response = client.ExecuteAsync(request).GetAwaiter().GetResult();

                if (response.IsSuccessful)
                {
                    return response.Cookies[0];
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"ccelerateAuth Get Cookie Failed. Error: {e}", "Accelerate Error", MessageBoxButtons.OK);
            }
            return null;
        }

        private static Cookie Authenticate(Cookie cookie)
        {
            var urlSession = $"{_baseUrl}/login";

            var options = new RestClientOptions(urlSession)
            {
                ThrowOnAnyError = true,
                MaxTimeout = 30000,
            };

            var client = new RestClient(options);
            client.CookieContainer.Add(cookie);

            var request = new RestRequest { Method = Method.Post };
            request.AddParameter("$ok", "clicked");
            request.AddParameter("$cancel", "");
            request.AddParameter("${_csrf.parameterName}", "${_csrf.token}");
            request.AddParameter("companyDomain", _domain);
            request.AddParameter("username", $"{_domain}-{_systemUserName}");
            request.AddParameter("placeholder", _systemUserName);
            request.AddParameter("password", _systemUserPassword);

            request.AddHeader("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
            request.AddHeader("accept-language", "en-US,en;q=0.9");
            request.AddHeader("cache-control", "no-cache");
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddHeader("origin", _baseUrl);
            request.AddHeader("pragma", "no-cache");
            request.AddHeader("referer", $"{_baseUrl}/login?error=true");
            request.AddHeader("user-agent", _userAgent);

            RestResponse response = null;
            try
            {
                response = client.ExecutePostAsync(request).GetAwaiter().GetResult();
                if (response.IsSuccessful)
                {
                    return response.Cookies[0];
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"AccelerateAuth Authenticate Failed. Error: {e}", "Accelerate Error");
            }
            return null;
        }

        private static string Authorize(Cookie cookie)
        {
            var urlSession = $"{_baseUrl}/oauth/authorize?response_type=code&client_id={_clientId}&state=111&redirect_uri={_redirectURL}";
            var options = new RestClientOptions(urlSession)
            {
                ThrowOnAnyError = false,
                ThrowOnDeserializationError = true,
                MaxTimeout = 30000,
                FollowRedirects = false, // Prevents from redirecting in order to get the location header.
            };

            var client = new RestClient(options);

            var request = new RestRequest { Method = Method.Get };
            client.CookieContainer.Add(cookie);
            request.AddHeader("accept-language", "en-US,en;q=0.9");
            request.AddHeader("cache-control", "no-cache");
            request.AddHeader("pragma", "no-cache");
            request.AddHeader("user-agent", "calc-engine-api");

            RestResponse response = null;
            try
            {
                response = client.ExecuteAsync(request).GetAwaiter().GetResult();

                // Gets the location header.
                var locationHeader = response.Headers.FirstOrDefault(a => a.Name.ToLower() == "location");
                if (locationHeader != null)
                {
                    // Gets the code query parameter from the location header.
                    var locationUri = new Uri(locationHeader.Value.ToString());
                    return HttpUtility.ParseQueryString(locationUri.Query).Get("code");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"AccelerateAuth Authorize Failed. Error: {e}", "Accelerate Error");
            }
            return null;
        }

        private static RestResponse<ExchangeAuthorizationCodeForTokenModel> ExchangeAuthorizationCodeForToken(Cookie cookie, string authorizationCode)
        {
            var urlSession = $"{_baseUrl}/oauth/token";

            var options = new RestClientOptions(_baseUrl)
            {

                MaxTimeout = 30000,
                UserAgent = _userAgent
            };

            var client = new RestClient(options);
            client.Authenticator = new HttpBasicAuthenticator(_clientId, _clientSecret);
            var request = new RestRequest { Method = Method.Post };

            client.CookieContainer.Add(cookie);
            request.Resource = "/oauth/token";
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Accept", "*/*");
            request.AddParameter("grant_type", "authorization_code");
            request.AddParameter("code", authorizationCode);
            request.AddParameter("redirect_uri", _redirectURL);
            request.AddParameter("client_id", _clientId);
            request.AddParameter("client_secret", _clientSecret);


            RestResponse results = null;

            try
            {
                return client.ExecutePostAsync<ExchangeAuthorizationCodeForTokenModel>(request).GetAwaiter().GetResult();

            }
            catch (Exception e)
            {
                Console.WriteLine($"AccelerateAuth Exchange Authorization Code For Token Failed. Error: {e}",
                    "Accelerate Error");
            }
            return null;
        }

        /// <summary>
        /// Check if the token is valid.
        /// Cannot be null or empty
        /// Must not expire in the next 5 minutes
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static bool IsValid(string token)
        {
            if (string.IsNullOrEmpty(token)) return false;

            var tokenHandler = new JwtSecurityTokenHandler();
            var _token = tokenHandler.ReadToken(token);
            var validTo = _token.ValidTo.ToLocalTime();
            return validTo > DateTime.Now.Add(new TimeSpan(0,5,0));
        }
    }
}
