using Newtonsoft.Json;

namespace BackendTestFramework.Models.Responses.ClientError
{
    public class ErrorStatus401Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }
        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}