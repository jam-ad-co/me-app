using App.Core.ApplicationServices.Accounting.Accounts.DTOs;
using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Accounting.Accounts.Queries
{
    public class GetAllAccountsQuery : IQuery<IEnumerable<AccountDto>>
    {
    }

    public class GetAllAccountsQueryHandler : QueryHandler<GetAllAccountsQuery, IEnumerable<AccountDto>>
    {
        private readonly IAccountsRepository accountsRepository;

        public GetAllAccountsQueryHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<IEnumerable<AccountDto>> HandleAsync(GetAllAccountsQuery query, CancellationToken cancellationToken = default)
        {
            var result = await accountsRepository.GetAll()
                .AsNoTracking()
                .Select(x => AccountDto.FromAccount(x))
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
