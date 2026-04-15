namespace BackendTestFramework.Models
{
    public class TokenOktaPost
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string RedirectUrl { get; set; }
        public string Scope { get; set; }
        public string GrantType { get; set; }

        public TokenOktaPost()
        {

        }

        public TokenOktaPost(string clientId, string clientSecret, string redirectUrl, string scope, string grantType)
        {
            ClientId = clientId;
            ClientSecret = clientSecret;
            RedirectUrl = redirectUrl;
            GrantType = grantType;
            Scope = scope;
        }
    }
}