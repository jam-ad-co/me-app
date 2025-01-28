using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Entities;
using App.Core.Domain.Banks.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Throw;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Banks.Commands
{
    public class CreateBankCommandHanler : CommandHandler<CreateBankCommand, long>
    {
        private readonly IBanksRepository banksRepository;

        public CreateBankCommandHanler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task<long> HandleAsync(CreateBankCommand command, CancellationToken cancellationToken = default)
        {
            var titleIsDuplicate = await banksRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<BankTitleConlictException>();

            var id = await banksRepository.GenerateNextIdAsync(cancellationToken);
            var bank = new Bank(id, command.Title);

            await banksRepository.AddAsync(bank, cancellationToken);

            return id;
        }
    }
}
