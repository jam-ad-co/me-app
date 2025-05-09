using App.Core.Domain.Common.Poses;
using Microsoft.EntityFrameworkCore;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Poses
{
    [ServiceRegistration(serviceType: typeof(IPosesRepository), lifetime: ServiceLifetime.Scoped)]
    public class PosesRepository : Repository<Pos, short>, IPosesRepository
    {
        public PosesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Pos>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Poses
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TerminalNumberExistsAsync(string terminalNumber, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Poses
                .AnyAsync(x => x.TerminalNumber == terminalNumber, cancellationToken);
        }
    }
}
