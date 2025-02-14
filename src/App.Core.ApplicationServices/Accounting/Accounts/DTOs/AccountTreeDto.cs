using App.Core.Domain.Accounting.Accounts.Entities;
using App.Core.Domain.DTOs;

namespace App.Core.ApplicationServices.Accounting.Accounts.DTOs
{
    public class AccountTreeDto 
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public EnumDto<AccountType> Type { get; set; }
        public EnumDto<AccountLevel> Level { get; set; }
        public EnumDto<AccountNormalBalance> NormalBalance { get; set; }
        public bool CheckNormalBalance { get; set; }
        public IEnumerable<AccountTreeDto> Children { get; set; } = [];

        public static AccountTreeDto FromAccount(Account account)
        {
            return new AccountTreeDto()
            {
                Id = account.Id,
                Code = account.Code,
                Title = account.Title,
                Type = account.Type.ToEnumDto(),
                Level = account.Level.ToEnumDto(),
                NormalBalance = account.NormalBalance.ToEnumDto(),
                CheckNormalBalance = account.CheckNormalBalance,
                Children = account.Children.Select(x => FromAccount(x))
            };
        }
    }
}
