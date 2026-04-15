using Newtonsoft.Json;

namespace BackendTestFramework.Models.Responses.ClientError
{
    public class ErrorStatus404FileResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
    }
}