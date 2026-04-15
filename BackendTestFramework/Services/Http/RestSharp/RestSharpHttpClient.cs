using RestSharp;
using BackendTestFramework.Services.Http.RestSharp.Mapper;

namespace BackendTestFramework.Services.Http.RestSharp
{
    public class RestSharpHttpClient : BaseHttpClient
    {
        public RestClient _restSharpClient;

        public RestSharpHttpClient(string baseUri, string route, Method method) :
            base(baseUri, route, method)
        {
            RestClient = new RestClient(baseUri);
        }

        public override BaseHttpResponse MakeRequest()
        {
            RestRequest RestRequest = RestSharpRequestMapper.MapBaseHttpRequestToRestRequest(Request);
            RestResponse RestResponse = RestClient.ExecuteAsync(RestRequest).GetAwaiter().GetResult();
            return RestSharpResponseMapper.MapRestResponseToBaseHttpResponse(RestResponse);
        }
    }
}