using App.Core.ApplicationServices.Accounting.Accounts.DTOs;
using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Accounting.Accounts.Queries
{
    public class GetAccountByIdQuery : IQuery<AccountDto>
    {
        public GetAccountByIdQuery(short id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class GetAccountByIdQueryHandler : QueryHandler<GetAccountByIdQuery, AccountDto>
    {
        private readonly IAccountsRepository accountsRepository;

        public GetAccountByIdQueryHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<AccountDto> HandleAsync(GetAccountByIdQuery query, CancellationToken cancellationToken = default)
        {
            var account = await accountsRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

            account.IfNull().Throw<NotFoundException>();

            return AccountDto.FromAccount(account);
        }
    }
}
