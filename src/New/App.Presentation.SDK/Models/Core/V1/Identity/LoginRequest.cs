namespace App.Presentation.SDK.Models.Core.V1.Identity
{
    public class LoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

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
