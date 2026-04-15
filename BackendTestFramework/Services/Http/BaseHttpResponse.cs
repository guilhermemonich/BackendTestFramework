using System.Net;
using BackendTestFramework.Interfaces;

namespace BackendTestFramework.Services.Http
{
    public class BaseHttpResponse : IHttpResponse
    {
        public string AbsolutePath { get; set; }
        public string AbsoluteUri { get; set; }
        public string Content { get; set; }
        public string ResponseContent { get; set; }
        public bool Success { get; set; }
        public HttpStatusCode StatusCode { get; set; }

        public BaseHttpResponse(string absolutePath, string absoluteUri, string responseContent, bool success, HttpStatusCode statusCode)
        {
            AbsolutePath = absolutePath;
            AbsoluteUri = absoluteUri;
            ResponseContent = responseContent;
            Success = success;
            StatusCode = statusCode;
        }

        public int GetStatusCodeInt()
        {
            return (int)StatusCode;
        }
    }
}