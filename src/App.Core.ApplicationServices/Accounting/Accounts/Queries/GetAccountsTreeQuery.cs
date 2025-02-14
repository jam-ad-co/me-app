using App.Core.ApplicationServices.Accounting.Accounts.DTOs;
using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Accounting.Accounts.Queries
{
    public class GetAccountsTreeQuery : IQuery<IEnumerable<AccountTreeDto>>
    {
    }
    public class GetAccountsTreeQueryQueryHandler : QueryHandler<GetAccountsTreeQuery, IEnumerable<AccountTreeDto>>
    {
        private readonly IAccountsRepository accountsRepository;

        public GetAccountsTreeQueryQueryHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<IEnumerable<AccountTreeDto>> HandleAsync(GetAccountsTreeQuery query, CancellationToken cancellationToken = default)
        {
            var result = await accountsRepository.GetAll()
                .AsNoTracking()
                .Include(x => x.Children)
                .ThenInclude(x => x.Children)
                .Select(x => AccountTreeDto.FromAccount(x))
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
