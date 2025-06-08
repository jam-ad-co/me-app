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

                var subsidiary3 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "111012");
                if (subsidiary3 is null)
                {
                    subsidiary3 = general1.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111012", "موجودی کارت خوان ریالی", true);
                    await context.AddAsync(subsidiary3);
                    await context.SaveChangesAsync();
                }


                var general2 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "1112");
                if (general2 is null)
                {
                    general2 = group.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "1112", "حساب ها و اسناد دريافتنی", true);
                    await context.AddAsync(general2);
                    await context.SaveChangesAsync();
                }

                var subsidiary4 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "111210");
                if (subsidiary4 is null)
                {
                    subsidiary4 = general2.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111210", "حساب های دریافتنی", true);
                    await context.AddAsync(subsidiary4);
                    await context.SaveChangesAsync();
                }

                var subsidiary5 = await context.Accounts.FirstOrDefaultAsync(x => x.Code == "111211");
                if (subsidiary5 is null)
                {
                    subsidiary5 = general2.AddChild((short)await context.GenerateNextSequenceAsync<Account>(cancellationToken), "111211", "اسناد دریافتنی", true);
                    await context.AddAsync(subsidiary5);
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
                var operation1 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت نقدی");
                if (operation1 is null)
                {
                    var operation1Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation1 = new Operation(operation1Id, "دریافت نقدی", OperationType.ReceiveCash, subsidiary1.Id, DetailedAccountType.CashBox, true);
                    await context.Operations.AddAsync(operation1);
                    await context.SaveChangesAsync();
                }

                var operation2 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت حواله");
                if (operation2 is null)
                {
                    var operation2Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation2 = new Operation(operation2Id, "دریافت حواله", OperationType.ReceiptBank, subsidiary2.Id, DetailedAccountType.BankAccount, true);
                    await context.Operations.AddAsync(operation2);
                    await context.SaveChangesAsync();
                }

                var operation3 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت کارت خوان");
                if (operation3 is null)
                {
                    var operation3Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation3 = new Operation(operation3Id, "دریافت کارت خوان", OperationType.ReceiptPos, subsidiary3.Id, DetailedAccountType.Pos, true);
                    await context.Operations.AddAsync(operation3);
                    await context.SaveChangesAsync();
                }

                var operation4 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "دریافت چک");
                if (operation4 is null)
                {
                    var operation4Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation4 = new Operation(operation4Id, "دریافت چک", OperationType.ReceiptCheque, subsidiary5.Id, DetailedAccountType.CashBox, true);
                    await context.Operations.AddAsync(operation4);
                    await context.SaveChangesAsync();
                }

                // حساب های معین این بخش از عملیات درست نیست
                var operation5 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "خواباندن چک دریافتی به حساب");
                if (operation5 is null)
                {
                    var operation5Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation5 = new Operation(operation5Id, "خواباندن چک دریافتی به حساب", OperationType.DepositReceivableCheque, subsidiary1.Id, DetailedAccountType.BankAccount, true);
                    await context.Operations.AddAsync(operation5);
                    await context.SaveChangesAsync();
                }

                var operation6 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "پاس کردن چک دریافتی به حساب");
                if (operation6 is null)
                {
                    var operation6Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation6 = new Operation(operation6Id, "پاس کردن چک دریافتی به حساب", OperationType.CollectReceivableCheque, subsidiary1.Id, DetailedAccountType.BankAccount, true);
                    await context.Operations.AddAsync(operation6);
                    await context.SaveChangesAsync();
                }

                var operation7 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "پاس کردن چک دریافتی به صندوق");
                if (operation7 is null)
                {
                    var operation7Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation7 = new Operation(operation7Id, "پاس کردن چک دریافتی به صندوق", OperationType.CollectReceivableCheque, subsidiary1.Id, DetailedAccountType.CashBox, true);
                    await context.Operations.AddAsync(operation7);
                    await context.SaveChangesAsync();
                }

                var operation8 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "برگشت چک دریافتی");
                if (operation8 is null)
                {
                    var operation8Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation8 = new Operation(operation8Id, "برگشت چک دریافتی", OperationType.ProtestReceivableCheque, subsidiary1.Id, DetailedAccountType.CashBox, true);
                    await context.Operations.AddAsync(operation8);
                    await context.SaveChangesAsync();
                }

                var operation9 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "استرداد چک دریافتی");
                if (operation9 is null)
                {
                    var operation9Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation9 = new Operation(operation9Id, "استرداد چک دریافتی", OperationType.ProtestReceivableCheque, subsidiary1.Id, DetailedAccountType.Party, true);
                    await context.Operations.AddAsync(operation9);
                    await context.SaveChangesAsync();
                }

                var operation10 = await context.Operations.FirstOrDefaultAsync(x => x.Title == "خرج چک دریافتی");
                if (operation10 is null)
                {
                    var operation10Id = (short)await context.GenerateNextSequenceAsync<Operation>(cancellationToken);
                    operation10 = new Operation(operation10Id, "خرج چک دریافتی", OperationType.ProtestReceivableCheque, subsidiary1.Id, DetailedAccountType.Party, true);
                    await context.Operations.AddAsync(operation10);
                    await context.SaveChangesAsync();
                }

                // reason 
                var reason = await context.Reasons.FirstOrDefaultAsync(x => x.Title == "بابت حساب های دریافتنی");
                if (reason is null)
                {
                    var reasonId = (short) await context.GenerateNextSequenceAsync<Reason>(cancellationToken);
                    reason = new Reason(reasonId, "بابت حساب های دریافتنی", subsidiary4.Id, DetailedAccountType.Party, true);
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
