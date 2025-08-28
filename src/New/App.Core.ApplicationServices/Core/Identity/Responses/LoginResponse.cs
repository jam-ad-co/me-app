namespace App.Core.ApplicationServices.Core.Identity.Responses
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public DateTime AccessTokenExpiresAt { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }
        public IEnumerable<string> Permissions { get; set; }
        public UserProfile Profile { get; set; }

        public record UserProfile(string UserName, string DisplayName);
    }
}
