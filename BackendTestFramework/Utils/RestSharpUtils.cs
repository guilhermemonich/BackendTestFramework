using RestSharp;
using BackendTestFramework.Services.Http;

namespace BackendTestFramework.Utils
{
    public class RestSharpUtils
    {
        public static string GetResponseContent(RestResponse response)
        {
            return response.Content;
        }

        public static string GetHttpResponseContent(BaseHttpResponse response)
        {
            return response.ResponseContent;
        }

        public static string GetResponseContentPrettify(RestResponse response)
        {
            return JsonHelper.JsonPretty(response.Content);
        }

        public static int GetResponseStatusCode(RestResponse response)
        {
            return (int)response.StatusCode;
        }
    }
}