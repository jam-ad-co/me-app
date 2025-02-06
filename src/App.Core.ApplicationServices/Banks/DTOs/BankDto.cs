using App.Core.Domain.Banks.Entities;

namespace App.Core.ApplicationServices.Banks.DTOs
{
    public class BankDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }

        public static BankDto FromBank(Bank bank) 
        {
            return new BankDto()
            {
                Id = bank.Id,
                Title = bank.Title,
                Version = bank.Version,
            };
        }
    }
}
