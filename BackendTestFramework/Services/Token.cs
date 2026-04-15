using RestSharp;
using BackendTestFramework.Models;
using BackendTestFramework.Models.Responses;
using BackendTestFramework.Utils;
using BackendTestFramework.Utils.Environment;

namespace BackendTestFramework.Services
{
    public static class Token
    {
        private const string _envVariableExpiredTokenName = "env_expired_token";
        private const string _bearer = "Bearer";

        public static TokenResponse GetToken(TokenPost tokenPost)
        {
            RestClient Client = new RestClient(BackendCoreEnvironmentVariables.AuthUrl);
            RestRequest Request = new RestRequest() { Method = Method.Post };

            Request.AddStringBody(JsonHelper.JsonSerialize(tokenPost), DataFormat.Json);
            RestResponse Response = Client.ExecuteAsync(Request).GetAwaiter().GetResult();
            string responseContent = RestSharpUtils.GetResponseContent(Response);

            return JsonHelper.JsonDeserialize<TokenResponse>(responseContent);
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