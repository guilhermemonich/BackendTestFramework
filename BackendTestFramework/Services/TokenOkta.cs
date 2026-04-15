using RestSharp;
using RestSharp.Authenticators;
using BackendTestFramework.Models;
using BackendTestFramework.Models.Responses;
using BackendTestFramework.Utils;
using BackendTestFramework.Utils.Environment;
using BackendTestFramework.Constants;

namespace BackendTestFramework.Services
{
    public static class TokenOkta
    {
        private const string _envVariableExpiredTokenName = "env_expired_token";
        private const string _envVariableOktaAuthServer = "env_okta_auth_server";
        private const string _bearer = "Bearer";

        public static TokenResponse GetToken(TokenOktaPost tokenPost)
        {

            var options = new RestClientOptions(BackendCoreEnvironmentVariables.OktaUrl)
            {
                Authenticator = new HttpBasicAuthenticator(tokenPost.ClientId, tokenPost.ClientSecret)
            };
            var client = new RestClient(options);

            var request = new RestRequest(SetOktaAuthServerUrl(), Method.Post);
            AddParametersInRequest(request, tokenPost);

            var response = client.ExecuteAsync(request).GetAwaiter().GetResult();
            var responseContent = RestSharpUtils.GetResponseContent(response);
            return JsonHelper.JsonDeserialize<TokenResponse>(responseContent);
        }

        private static string SetOktaAuthServerUrl()
        {
            string authServer = EnvironmentHelper.GetEnvironmentVariable(_envVariableOktaAuthServer);
            string baseUrl = $"/oauth2/{authServer}/v1/token";

            return baseUrl;
        }

        private static void AddParametersInRequest(RestRequest Request, TokenOktaPost tokenPost)
        {
            Request.AddParameter(Tags.GrantType, tokenPost.GrantType);
            Request.AddParameter(Tags.RedirectUrl, tokenPost.RedirectUrl);
            Request.AddParameter(Tags.Scope, tokenPost.Scope);
        }

        public static TokenResponse GetExpiredToken()
        {
            TokenResponse tokenExpired = new TokenResponse()
            {
                AccessToken = EnvironmentHelper.GetEnvironmentVariable(_envVariableExpiredTokenName),
                ExpiresIn = 86400,
                TokenType = _bearer
            };

            return tokenExpired;
        }
    }
}