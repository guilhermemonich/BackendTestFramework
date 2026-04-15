using RestSharp;
using BackendTestFramework.Interfaces;
using BackendTestFramework.Services.Http.RestSharp.Mapper;

namespace BackendTestFramework.Services.Http
{
    public abstract class BaseHttpClient : IHttpClient
    {
        public BaseHttpRequest Request { get; set; }
        public RestClient RestClient { get; set; }

        public BaseHttpClient(string baseUri, string route, Method method)
        {
            Request = new BaseHttpRequest
            {
                Uri = baseUri,
                ResourceUri = route,
                HttpMethod = method,
                Headers = new Dictionary<string, string>(),
                PathParams = new Dictionary<string, string>(),
                QueryParams = new Dictionary<string, string>(),
                BodyParams = string.Empty
            };
        }

        public abstract BaseHttpResponse MakeRequest();

        public Stream DownloadStream()
        {
            RestRequest RestRequest = RestSharpRequestMapper.MapBaseHttpRequestToRestRequest(Request);
            return RestClient.DownloadStreamAsync(RestRequest).Result;
        }

        public void SetAuthorizationHeader(string accessToken)
        {
            Request.Headers.Clear();
            Request.Headers.Add(HttpHeaders.Authorization, string.Format("Bearer {0}", accessToken));
        }

        public void SetHeaders(Dictionary<string, string> headers)
        {
            foreach (KeyValuePair<string, string> header in headers)
                Request.Headers.Add(header.Key, header.Value);
        }

        public void SetPathParams(Dictionary<string, string> pathParams)
        {
            Request.PathParams.Clear();
            foreach (KeyValuePair<string, string> pathParam in pathParams)
                Request.PathParams.Add(pathParam.Key, pathParam.Value);
        }

        public void SetQueryParams(Dictionary<string, string> queryParams)
        {
            Request.QueryParams.Clear();
            foreach (KeyValuePair<string, string> queryParam in queryParams)
                Request.QueryParams.Add(queryParam.Key, queryParam.Value);
        }

        public void SetBodyParams(string bodyParams)
        {
            Request.BodyParams = bodyParams;
        }
    }
}