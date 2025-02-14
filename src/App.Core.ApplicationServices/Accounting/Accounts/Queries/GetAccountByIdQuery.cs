using App.Core.ApplicationServices.Accounting.Accounts.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Queries
{
    public class GetAccountByIdQuery : IQuery<AccountDto>
    {
        public GetAccountByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
