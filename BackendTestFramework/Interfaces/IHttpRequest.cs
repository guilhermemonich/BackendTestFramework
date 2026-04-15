using RestSharp;

namespace BackendTestFramework.Interfaces
{
    public interface IHttpRequest
    {
        string Uri { get; set; }
        string ResourceUri { get; set; }
        Method HttpMethod { get; set; }
        Dictionary<string, string> Headers { get; set; }
        Dictionary<string, string> PathParams { get; set; }
        Dictionary<string, string> QueryParams { get; set; }
        string BodyParams { get; set; }
    }
}