using App.Core.ApplicationServices.Abstractions;
using App.Core.ApplicationServices.Common.Banks.DTOs;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Common.Banks.Queries
{
    public class GetBankByIdQuery : IQuery<BankReadModel>
    {
        public GetBankByIdQuery(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class GetBankByIdQueryHandler : ApplicationQueryHandler<GetBankByIdQuery, BankReadModel>
    {
        private readonly IReadDbContext readDbContext;

        public GetBankByIdQueryHandler(IReadDbContext readDbContext)
        {
            this.readDbContext = readDbContext;
        }

        public override async Task<BankReadModel> HandleAsync(GetBankByIdQuery query, CancellationToken cancellationToken = default)
        {
            var bank = await readDbContext.Banks.FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);
            bank.IfNull().Throw<NotFoundException>();

            return bank;
        }
    }
}
