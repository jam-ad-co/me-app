using App.Core.ApplicationServices.Banks.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Queries
{
    public class GetAllBanksQuery : IQuery<IEnumerable<BankDto>> 
    {
    }
}
