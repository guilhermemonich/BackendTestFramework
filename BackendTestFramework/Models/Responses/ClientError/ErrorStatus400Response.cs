using Newtonsoft.Json;

namespace BackendTestFramework.Models.Responses.ClientError
{
    public class ErrorStatus400Response
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("detail")]
        public string Detail { get; set; }
    }
}