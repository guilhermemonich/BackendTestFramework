using RestSharp;

namespace BackendTestFramework.Services.Http.RestSharp.Mapper
{
    public static class RestSharpResponseMapper
    {
        public static BaseHttpResponse MapRestResponseToBaseHttpResponse(RestResponse restResponse)
        {
            BaseHttpResponse result = new BaseHttpResponse(restResponse.ResponseUri.AbsolutePath,
                restResponse.ResponseUri.AbsoluteUri,
                restResponse.Content,
                restResponse.IsSuccessful,
                restResponse.StatusCode);
            return result;
        }
    }
}