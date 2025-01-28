using App.Core.ApplicationServices.Banks.DTOs;
using App.Core.Domain.Banks.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Banks.Queries
{
    public class GetAllBanksQueryHandler : QueryHandler<GetAllBanksQuery, IEnumerable<BankDto>>
    {
        private readonly IBanksRepository banksRepository;

        public GetAllBanksQueryHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task<IEnumerable<BankDto>> HandleAsync(GetAllBanksQuery query, CancellationToken cancellationToken = default)
        {
            var result = await banksRepository.GetAll()
                .AsNoTracking()
                .Select(x => new BankDto()
                {
                    Id = x.Id,
                    Title = x.Title,
                    Version = x.Version
                })
                .OrderBy(x => x.Title)
                .ToListAsync();

            return result;
        }
    }
}
