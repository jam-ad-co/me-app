using App.Core.Domain.Common.Poses;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Poses
{
    [ServiceRegistration(serviceType: typeof(IPosRepository), lifetime: ServiceLifetime.Scoped)]
    public class PosesRepository : CodedEntityRepository<Pos, int>, IPosRepository
    {
        public PosesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> TerminalNumberExistsAsync(string terminalNumber, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Poses
                .AnyAsync(x => x.TerminalNumber == terminalNumber, cancellationToken);
        }
    }
}
