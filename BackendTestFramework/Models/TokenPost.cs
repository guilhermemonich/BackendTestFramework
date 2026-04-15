using Newtonsoft.Json;

namespace BackendTestFramework.Models
{
    public class TokenPost
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }
        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }
        [JsonProperty("audience")]
        public string Audience { get; set; }
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        public TokenPost()
        {

        }

        public TokenPost(string client_id, string client_secret, string audience, string grant_type)
        {
            ClientId = client_id;
            ClientSecret = client_secret;
            Audience = audience;
            GrantType = grant_type;
        }
    }
}