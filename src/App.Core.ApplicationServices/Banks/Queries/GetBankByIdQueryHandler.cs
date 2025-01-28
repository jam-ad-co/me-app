using App.Core.ApplicationServices.Banks.DTOs;
using App.Core.Domain.Banks.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Banks.Queries
{
    public class GetBankByIdQueryHandler : QueryHandler<GetBankByIdQuery, BankDto>
    {
        private readonly IBanksRepository banksRepository;

        public GetBankByIdQueryHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }
        public override async Task<BankDto> HandleAsync(GetBankByIdQuery query, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

            bank.IfNull().Throw<NotFoundException>();

            var result = new BankDto()
            {
                Id = bank.Id,
                Title = bank.Title,
                Version = bank.Version
            };

            return result;
        }
    }
}
