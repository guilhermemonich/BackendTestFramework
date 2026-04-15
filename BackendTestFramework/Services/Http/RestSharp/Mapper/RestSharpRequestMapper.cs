using RestSharp;

namespace BackendTestFramework.Services.Http.RestSharp.Mapper
{
    public static class RestSharpRequestMapper
    {
        public static RestRequest MapBaseHttpRequestToRestRequest(BaseHttpRequest httpRequest)
        {
            RestRequest result = new RestRequest(httpRequest.ResourceUri, httpRequest.HttpMethod);
            TransformHeaders(result, httpRequest.Headers);
            TransformPathParameters(result, httpRequest.PathParams);
            TransformQueryParameters(result, httpRequest.QueryParams);
            TransformBodyParameters(result, httpRequest.BodyParams);
            return result;
        }

        private static void TransformHeaders(RestRequest request, Dictionary<string, string> headers)
        {
            foreach (KeyValuePair<string, string> header in headers)
                request.AddHeader(header.Key, header.Value);
        }

        private static void TransformQueryParameters(RestRequest request, Dictionary<string, string> queryParameters)
        {
            foreach (KeyValuePair<string, string> queryParameter in queryParameters)
                if (string.IsNullOrEmpty(queryParameter.Key) == false)
                    request.AddQueryParameter(queryParameter.Key, queryParameter.Value);
        }

        private static void TransformBodyParameters(RestRequest request, string bodyParameters)
        {
            request.AddStringBody(bodyParameters, DataFormat.Json);
        }

        private static void TransformPathParameters(RestRequest request, Dictionary<string, string> pathParameters)
        {
            foreach (KeyValuePair<string, string> pathParameter in pathParameters)
                TreatPathParameter(request, pathParameter);
        }

        private static void TreatPathParameter(RestRequest request, KeyValuePair<string, string> pathParameter)
        {
            if (string.IsNullOrEmpty(pathParameter.Value))
                ReplaceNullOrEmptyPathParameter(request, pathParameter.Key);
            else if (string.IsNullOrEmpty(pathParameter.Value.Trim()))
                ReplaceBlankSpacesPathParameter(request, pathParameter.Key, pathParameter.Value);
            else
                request.AddUrlSegment(pathParameter.Key, pathParameter.Value);
        }

        internal static RestRequest MapBaseHttpRequestToRestRequest(object request)
        {
            throw new NotImplementedException();
        }

        private static void ReplaceNullOrEmptyPathParameter(RestRequest request, string namePathParameter)
        {
            request.Resource = request.Resource.Replace(string.Concat("{", namePathParameter, "}"), string.Empty);
        }

        private static void ReplaceBlankSpacesPathParameter(RestRequest request, string namePathParameter, string valuePathParameter)
        {
            string blankSpacesCode = string.Empty;
            for (int i = 0; i < valuePathParameter.Length; i++)
                blankSpacesCode += "%20";
            request.Resource = request.Resource.Replace(string.Concat("{", namePathParameter, "}"), blankSpacesCode);
        }
    }
}