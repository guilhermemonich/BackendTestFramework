using RestSharp;
using BackendTestFramework.Interfaces;

namespace BackendTestFramework.Services.Http
{
    public class BaseHttpRequest : IHttpRequest
    {
        public string Uri { get; set; }
        public string ResourceUri { get; set; }
        public Method HttpMethod { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public Dictionary<string, string> PathParams { get; set; }
        public Dictionary<string, string> QueryParams { get; set; }
        public string BodyParams { get; set; }
    }
}