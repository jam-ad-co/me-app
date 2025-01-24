using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Entities;
using App.Core.Domain.Banks.Exceptions;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Create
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
            var existsBank = await banksRepository.FindAsync(command.Title);
            if (existsBank is not null)
                throw new BankTitleConlictException();

            var id = await banksRepository.GenerateNextIdAsync();
            var bank = new Bank(id, command.Title);

            await banksRepository.AddAsync(bank);

            return id;
        }
    }
}
