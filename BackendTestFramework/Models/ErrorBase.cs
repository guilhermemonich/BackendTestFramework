using Newtonsoft.Json;

namespace BackendTestFramework.Models
{
    public class ErrorBase
    {
        [JsonProperty("error")]
        public string Error { get; set; }
        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}