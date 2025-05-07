namespace App.Core.Domain.Core.Identity
{
    public interface IUsersRepository
    {
        Task<User> GetAsync(int id, CancellationToken cancellationToken = default);
    }
}
