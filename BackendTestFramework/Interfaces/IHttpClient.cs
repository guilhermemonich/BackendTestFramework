using BackendTestFramework.Services.Http;

namespace BackendTestFramework.Interfaces
{
    public interface IHttpClient
    {
        BaseHttpRequest Request { get; set; }
        BaseHttpResponse MakeRequest();
        void SetAuthorizationHeader(string accessToken);
        void SetHeaders(Dictionary<string, string> headers);
        void SetPathParams(Dictionary<string, string> pathParams);
        void SetQueryParams(Dictionary<string, string> queryParams);
        void SetBodyParams(string bodyParams);
    }
}