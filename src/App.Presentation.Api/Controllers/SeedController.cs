using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.Reasons;
using App.Framework.AspNetCore;
using App.Framework.Domain.Uow;
using App.Infrastructures.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Presentation.Api.Controllers
{
    [Route("api/v1/seed")]
    public class SeedController : ApplicationController
    {
        private readonly ApplicationDbContext context;
        private readonly IUnitOfWork uow;

        public SeedController(ApplicationDbContext context, [FromServices] IUnitOfWork uow)
        {
            this.context = context;
            this.uow = uow;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(CancellationToken cancellationToken)
        {
            try
            {
                await uow.BeginTransactionAsync();

                // bank
                var bank = context.Banks.FirstOrDefault(x => x.Title == "پاسارگاد");
                if (bank == null) 
                {
                    var bankId = (short)await context.GenerateNextSequenceAsync<Bank>(cancellationToken);
                    bank = new Bank(bankId, "پاسارگاد");
                    await context.Banks.AddAsync(bank, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                }

                // finantial-period
                var fp = await context.FinancialPeriods.FirstOrDefaultAsync(x => x.Title == "2025");
                if (fp is null)
                {
                    fp = new FinancialPeriod((short)await context.GenerateNextSequenceAsync<FinancialPeriod>(cancellationToken), "2025", new DateOnly(2025, 01, 01), new DateOnly(2025, 12, 31), FinancialPeriodStatus.New);
                    await context.FinancialPeriods.AddAsync(fp);
                    await context.SaveChangesAsync();
                }


                // account
                var group = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "11");
                if (group is null)
                {
                    group = new Account((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "11", "دارایی های جاری", AccountType.Asset, true);
                    await context.Accounts.AddAsync(group);
                    await context.SaveChangesAsync();
                }

                var general1 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "1110");
                if (general1 is null)
                {
                    general1 = group.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "1110", "موجودی نقد و بانک", true);
                    await context.AddAsync(general1);
                    await context.SaveChangesAsync();
                }

                var general2 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "1112");
                if (general2 is null)
                {
                    general2 = group.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "1112", "حسابها و اسناد دريافتني تجاري", true);
                    await context.AddAsync(general2);
                    await context.SaveChangesAsync();
                }

                var subsidiary1 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "111010");
                if (subsidiary1 is null)
                {
                    subsidiary1 = general1.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111010", "موجودی صندوق ریالی", true);
                    await context.AddAsync(subsidiary1);
                    await context.SaveChangesAsync();
                }

                var subsidiary2 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "111011");
                if (subsidiary2 is null)
                {
                    subsidiary2 = general1.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111011", "موجودی بانک ریالی", true);
                    await context.AddAsync(subsidiary2);
                    await context.SaveChangesAsync();
                }


                // party
                var daParty = await context.DetailedAccounts.FirstOrDefaultAsync(x => x.Code == "1000");
                if (daParty is null)
                {
                    var daIdParty = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                    daParty = new DetailedAccount(daIdParty, "1000", "محسن ایلخانی", DetailedAccountType.Party, true, daIdParty);
                    await context.DetailedAccounts.AddAsync(daParty);
                    await context.SaveChangesAsync();
                    var party = new Party(daParty.Id, daParty.Title, daParty.Code, null, PartyType.Legal, "0780011211", "", true, daParty.Id, fp.Id, PartyBalanceStatus.Neutral, 0);
                    await context.Parties.AddAsync(party);
                    await context.SaveChangesAsync();
                }



                // bankAccount
                var daBankAccount = await context.DetailedAccounts.FirstOrDefaultAsync(x => x.Code == "2000");
                if (daBankAccount is null)
                {

                    var daIdBankAccount = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                    daBankAccount = new DetailedAccount(daIdBankAccount, "2000", "حساب جاری 2000 بانک پاسارگاد شعبه کوی نصر", DetailedAccountType.BankAccount, true, daIdBankAccount);
                    await context.DetailedAccounts.AddAsync(daBankAccount);
                    await context.SaveChangesAsync();

                    var bankAccount = new BankAccount((short)daBankAccount.Id, daBankAccount.Code, daBankAccount.Title, bank.Id, "کوی نصر", "", "", "2000", "", "", "محسن ایلخانی", true, daBankAccount.Id, fp.Id, 0, fp.FromDate);
                    await context.BankAccounts.AddAsync(bankAccount);
                    await context.SaveChangesAsync();
                }


                // cashbox
                var daCashBox = await context.DetailedAccounts.FirstOrDefaultAsync(x => x.Code == "3000");
                if (daCashBox is null)
                {
                    var daIdCashBox = (short)await context.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
                    daCashBox = new DetailedAccount(daIdCashBox, "3000", "صندوق مرکزی", DetailedAccountType.CashBox, true, daIdCashBox);
                    await context.DetailedAccounts.AddAsync(daCashBox);
                    await context.SaveChangesAsync();

                    var cashBox = new CashBox((short)daCashBox.Id, daCashBox.Code, daCashBox.Title, daCashBox.IsActive, daCashBox.Id, fp.Id, 0, fp.FromDate);
                    await context.CashBoxes.AddAsync(cashBox);
                    await context.SaveChangesAsync();
                }


                // operation
                var operation1 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت نقدی عادی");
                if (operation1 is null)
                {
                    operation1 = new Operation()
                    {
                        Title = "دریافت نقدی عادی",
                        TransactionType = FinancialTransactionType.Receipt,
                        InstrumentType = InstrumentType.Cash,
                        SubsidiaryAccountId = subsidiary1.Id,
                        DetailedAccountType = DetailedAccountType.CashBox,
                        IsActive = true,
                    };
                    await context.Operations.AddAsync(operation1);
                    await context.SaveChangesAsync();
                }

                var operation2 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت حواله");
                if (operation2 is null)
                {
                    operation2 = new Operation()
                    {
                        Title = "دریافت حواله",
                        TransactionType = FinancialTransactionType.Receipt,
                        InstrumentType = InstrumentType.Bank,
                        SubsidiaryAccountId = subsidiary2.Id,
                        DetailedAccountType = DetailedAccountType.BankAccount,
                        IsActive = true,
                    };
                    await context.Operations.AddAsync(operation2);
                    await context.SaveChangesAsync();
                }


                // reason 
                var reason = await context.Reasons.FirstOrDefaultAsync(x => x.Title == "بابت حساب های دریافتنی");
                if (reason is null)
                {

                    reason = new Reason()
                    {
                        Title = "بابت حساب های دریافتنی",
                        SubsidiaryAccountId = subsidiary2.Id,
                        DetailedAccountType = DetailedAccountType.Party,
                        IsActive = true
                    };
                    await context.Reasons.AddAsync(reason);
                    await context.SaveChangesAsync();
                }

                await uow.CommitTransactionAsync();
            }
            catch (Exception)
            {
                await uow.RollbackTransactionAsync();
            }

            return NoContent();
        }
    }
}
