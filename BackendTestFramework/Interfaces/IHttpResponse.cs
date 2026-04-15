using System.Net;

namespace BackendTestFramework.Interfaces
{
    public interface IHttpResponse
    {
        string AbsolutePath { get; set; }
        string AbsoluteUri { get; set; }
        string Content { get; set; }
        string ResponseContent { get; set; }
        bool Success { get; set; }
        HttpStatusCode StatusCode { get; set; }
    }
}