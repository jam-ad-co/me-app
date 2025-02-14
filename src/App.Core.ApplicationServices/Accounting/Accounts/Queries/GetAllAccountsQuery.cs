using App.Core.ApplicationServices.Accounting.Accounts.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Queries
{
    public class GetAllAccountsQuery : IQuery<IEnumerable<AccountDto>>
    {
    }
}
