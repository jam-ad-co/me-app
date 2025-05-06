namespace App.Core.Domain.Core.Identity
{
    public interface IJwtTokenGenerator
    {
        (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, IList<string> permissions);
    }

}
