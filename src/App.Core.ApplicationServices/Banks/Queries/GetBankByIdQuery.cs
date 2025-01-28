using App.Core.ApplicationServices.Banks.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Queries
{
    public class GetBankByIdQuery : IQuery<BankDto>
    {
        public GetBankByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
