using App.Core.Domain;
using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.PartyTransactionHistories;
using App.Core.Domain.Treasury.ContextualAccountMappings;
using App.Core.Domain.Treasury.PredefinedAccountMappings;
using App.Framework.AspNetCore;
using App.Framework.Domain.Uow;
using App.Infrastructures.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Presentation.Api.Controllers
{
    [Route("api/v1/home")]
    public class HomeController : ApplicationController
    {
        private readonly ApplicationDbContext context;
        private readonly IUnitOfWork uow;

        public HomeController(ApplicationDbContext context, [FromServices] IUnitOfWork uow)
        {
            this.context = context;
            this.uow = uow;
        }

        [HttpPost("seed")]
        public async Task<IActionResult> SeedAsync(CancellationToken cancellationToken)
        {
            try
            {
                await uow.BeginTransactionAsync();

                // finantial-period
                var fp = new FinancialPeriod((short)await context.GenerateNextSequenceAsync<FinancialPeriod>(cancellationToken), "سال مالی 2025", new DateOnly(2025, 01, 01), new DateOnly(2025, 12, 31), FinancialPeriodStatus.New);
                await context.FinancialPeriods.AddAsync(fp);
                await context.SaveChangesAsync();


                // account
                var group = new Account((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "11", "دارایی های جاری", AccountType.Asset, true);
                await context.Accounts.AddAsync(group);
                await context.SaveChangesAsync();

                var general1 = group.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "1110", "موجودی نقد و بانک", true);
                var general2 = group.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "1112", "حسابها و اسناد دريافتني تجاري", true);
                await context.AddRangeAsync(general1, general2);
                await context.SaveChangesAsync();

                var subsidiary1 = general1.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111010", "موجودی صندوق ریالی", true);
                var subsidiary2 = general1.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111011", "موجودی بانک ریالی", true);
                await context.AddRangeAsync(subsidiary1, subsidiary2);
                await context.SaveChangesAsync();


                // party
                var daIdParty = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                var daParty = new DetailedAccount(daIdParty, "1000", "محسن ایلخانی", DetailedAccountType.Party, true, daIdParty);
                await context.DetailedAccounts.AddAsync(daParty);
                await context.SaveChangesAsync();

                var party = new Party(daParty.Id, daParty.Title, daParty.Code, null, PartyType.Legal, "0780011211", "", true, daParty.Id, fp.Id, PartyBalanceStatus.Neutral, 0);
                await context.Parties.AddAsync(party);
                await context.SaveChangesAsync();


                // bank
                var daIdBank = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                var daBank = new DetailedAccount(daIdBank, "2000", "حساب جاری 2000 بانک پاسارگاد شعبه کوی نصر", DetailedAccountType.BankAccount, true, daIdBank);
                await context.DetailedAccounts.AddAsync(daBank);
                await context.SaveChangesAsync();

                var bankAccount = new Bank((short)daBank.Id, daBank.Code, daBank.Title, "پاسارگاد", "کوی نصر", "", "", "2000", "", "", "محسن ایلخانی", true, daBank.Id, fp.Id, 0, fp.FromDate);
                await context.Banks.AddAsync(bankAccount);
                await context.SaveChangesAsync();


                // cashbox
                var daIdCashBox = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                var daCashBox = new DetailedAccount(daIdCashBox, "3000", "صندوق مرکزی", DetailedAccountType.CashBox, true, daIdCashBox);
                await context.DetailedAccounts.AddAsync(daCashBox);
                await context.SaveChangesAsync();

                var cashBox = new CashBox((short)daCashBox.Id, daCashBox.Code, daCashBox.Title, daCashBox.IsActive, daCashBox.Id, fp.Id, 0, fp.FromDate);
                await context.CashBoxes.AddAsync(cashBox);
                await context.SaveChangesAsync();


                // actions
                var action = new PredefinedAccountMapping()
                {
                    Title = "دریافت نقدی عادی",
                    TransactionType = FinancialTransactionType.Receipt,
                    InstrumentType = InstrumentType.Cash,
                    SubsidiaryAccountId = subsidiary1.Id,
                    DetailedAccountType = DetailedAccountType.CashBox,
                    IsActive = true,
                };
                await context.PredefinedAccountMappings.AddAsync(action);
                await context.SaveChangesAsync();


                // reason 
                var reason = new ContextualAccountMapping()
                {
                    Title = "بابت حساب های دریافتنی",
                    SubsidiaryAccountId = subsidiary2.Id,
                    DetailedAccountType = DetailedAccountType.Party,
                    IsActive = true
                };
                await context.ContextualAccountMappings.AddAsync(reason);
                await context.SaveChangesAsync();

                await uow.CommitTransactionAsync();
            }
            catch (Exception)
            {
                await uow.RollbackTransactionAsync();
            }

            return NoContent();
        }

        [HttpPost("create-recive")]
        public async Task<IActionResult> PostAsync([FromBody] CreateReciveRequest request, CancellationToken cancellationToken)
        {
            try
            {
                await uow.BeginTransactionAsync();

                var reason = await context.ContextualAccountMappings.FirstOrDefaultAsync(x => x.Id == request.ContextualAccountMappingId);

                var receive = new Receive()
                {
                    Number = request.Number,
                    ContextualAccountMappingId = request.ContextualAccountMappingId,
                    SubsidiaryAccountId = reason.SubsidiaryAccountId,
                    DetailedAccountId = request.DetailedAccountId,
                    TransactionDate = DateOnly.FromDateTime(DateTime.Now),
                };

                await context.Receives.AddAsync(receive, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                foreach (var item in request.Cashes)
                {
                    var action = await context.PredefinedAccountMappings.FirstOrDefaultAsync(x => x.Id == item.PredefinedAccountMappingId);

                    var cashe = new ReceiveCashe()
                    {
                        PredefinedAccountMappingId = item.PredefinedAccountMappingId,
                        SubsidiaryAccountId = action.SubsidiaryAccountId,
                        CashBoxId = item.CashBoxId,
                        Amount = item.Amount,
                        Description = item.Description
                    };
                    receive.Cashes.Add(cashe);
                    receive.TotalAmount += item.Amount;

                    await context.SaveChangesAsync(cancellationToken);

                    var cashboxHistoryId = await context.GenerateNextSequenceAsync<CashBoxTransactionHistory>(cancellationToken);
                    var cashboxHistory = new CashBoxTransactionHistory(cashboxHistoryId, (short)item.CashBoxId, receive.TransactionDate, cashe.Description, item.Amount, 0, CashBoxTransactionType.Receipt, cashe.Id, 1);
                    await context.CashBoxTransactionHistories.AddAsync(cashboxHistory, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);

                    if (reason.DetailedAccountType == DetailedAccountType.Party)
                    {
                        var partyHistoryId = await context.GenerateNextSequenceAsync<PartyTransactionHistory>(cancellationToken);
                        var partyHistory = new PartyTransactionHistory(partyHistoryId, (int)receive.DetailedAccountId, receive.TransactionDate, item.Description, 0, item.Amount, PartyTransactionType.Receipt, cashe.Id, 1);
                        await context.PartyTransactionHistories.AddAsync(partyHistory, cancellationToken);
                        await context.SaveChangesAsync(cancellationToken);
                    }
                    else if (reason.DetailedAccountType == DetailedAccountType.CostCenter) 
                    {
                        
                    }
                }

                await uow.CommitTransactionAsync(cancellationToken);

                return ApiResponse.Ok(receive);
            }
            catch (Exception ex)
            {
                await uow.RollbackTransactionAsync();
                return ApiResponse.Internal(ex.Message);
            }
        }
    }

    public class CreateReciveRequest
    {
        public long Number { get; set; }
        public long ContextualAccountMappingId { get; set; }
        public long DetailedAccountId { get; set; }
        public List<CreateReciveItem> Cashes { get; set; } = [];
    }

    public class CreateReciveItem
    {
        public short PredefinedAccountMappingId { get; set; }
        public long CashBoxId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}
