using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Treasury.ReceivableCheckBankings;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Domain.Exceptions;

namespace App.Core.ApplicationServices.Treasury.ReceivableCheckTransactions.Commands
{

    public class CreateReceivableCheckTransactionCommand : ICommand<long>
    {
        public CreateReceivableCheckTransactionCommand(long number, string secondaryNumber, long receivableCheckId,
            ReceivableCheckTransactionType type, int debtorNodeId, DateOnly issueDate, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            ReceivableCheckId = receivableCheckId;
            Type = type;
            DebtorNodeId = debtorNodeId;
            IssueDate = issueDate;
            Description = description;
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public long ReceivableCheckId { get; set; }
        public ReceivableCheckTransactionType Type { get; private set; }
        public int DebtorNodeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
    }

    //public class CreateReceivableCheckTransactionCommandHandler : ApplicationCommandHandler<CreateReceivableCheckTransactionCommand, long>
    //{
    //    private readonly IReceivableCheckTransactionsRepository receivableCheckTransactionsRepository;
    //    private readonly IReceivableChecksRepository receivableCheckRepository;
    //    private readonly IDetailAccountRepository detailAccountRepository;

    //    public CreateReceivableCheckTransactionCommandHandler(IReceivableCheckTransactionsRepository receivableCheckTransactionsRepository,
    //        IReceivableChecksRepository receivableCheckRepository,
    //        IDetailAccountRepository detailAccountRepository)
    //    {
    //        this.receivableCheckTransactionsRepository = receivableCheckTransactionsRepository;
    //        this.receivableCheckRepository = receivableCheckRepository;
    //        this.detailAccountRepository = detailAccountRepository;
    //    }

    //    public override async Task<long> HandleAsync(CreateReceivableCheckTransactionCommand command, CancellationToken cancellationToken = default)
    //    {
    //        if (command.Number > 0)
    //        {
    //            var numberExists = await receivableCheckTransactionsRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
    //            numberExists.IfTrue().Throw(ReceivableCheckTransactionExceptions.NumberConflictException);
    //        }
    //        else
    //            command.Number = await receivableCheckTransactionsRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

    //        var receivableCheck = await receivableCheckRepository.GetByIdAsync(command.ReceivableCheckId, cancellationToken);
    //        var debtorNode = await detailAccountRepository.GetByIdAsync(command.DebtorNodeId, cancellationToken);

    //        var id = await receivableCheckTransactionsRepository.GenerateNextIdAsync(cancellationToken);
    //        var creditorNodeId = receivableCheck.StateNodeId;

    //        if (command.Type == ReceivableCheckTransactionType.Deposit)
    //            Deposit(command, receivableCheck, debtorNode, id);
    //        else if (command.Type == ReceivableCheckTransactionType.Clear)
    //            Clear(command, receivableCheck, debtorNode, id);
    //        else if (command.Type == ReceivableCheckTransactionType.Dishonor)
    //            Dishonor(command, receivableCheck, debtorNode, id);
    //        else if (command.Type == ReceivableCheckTransactionType.Endorse)
    //            Endorse(command, receivableCheck, debtorNode, id);
    //        else if (command.Type == ReceivableCheckTransactionType.Return)
    //            Return(command, receivableCheck, debtorNode, id);
    //        else if (command.Type == ReceivableCheckTransactionType.ReturnEndorsement)
    //            ReturnEndorsement(command, receivableCheck, debtorNode, id);
    //        else
    //            throw BusinessException.Create("عملیات انتخاب شده پیاده سازی نشده است.");

    //        var receivableCheckTransaction = new ReceivableCheckTransaction(id, command.Number, command.SecondaryNumber,
    //            command.ReceivableCheckId, command.Type, command.DebtorNodeId, creditorNodeId, command.IssueDate,
    //            command.Description, FiscalPeriodId);

    //        await receivableCheckTransactionsRepository.AddAsync(receivableCheckTransaction, cancellationToken);

    //        return id;
    //    }

    //    private static void Deposit(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (debtorNode.Type is not DetailAccountType.BankAccount)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Deposit, NodeType.BankAccount);

    //        receivableCheck.Deposit(id, command.DebtorNodeId, command.IssueDate);
    //    }

    //    private static void Clear(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (receivableCheck.State is ReceivableCheckState.Deposited && debtorNode.Type is not NodeType.BankAccount)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Clear, NodeType.BankAccount);
    //        else if (debtorNode.Type is not NodeType.BankAccount or NodeType.CashDesk)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Clear, NodeType.BankAccount, NodeType.CashDesk);

    //        receivableCheck.Clear(id, command.DebtorNodeId, command.IssueDate);
    //    }

    //    private static void Dishonor(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (debtorNode.Type is not NodeType.CashDesk)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Dishonor, NodeType.CashDesk);

    //        receivableCheck.Dishonor(id, command.DebtorNodeId, command.IssueDate);
    //    }

    //    private static void Endorse(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (debtorNode.Type is not NodeType.Party)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Endorse, NodeType.Party);

    //        receivableCheck.Endorse(id, command.DebtorNodeId, command.IssueDate);
    //    }

    //    private static void Return(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (debtorNode.Type is not NodeType.Party)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.Return, NodeType.Party);

    //        receivableCheck.Return(id, command.IssueDate);
    //    }

    //    private static void ReturnEndorsement(CreateReceivableCheckTransactionCommand command, ReceivableCheck receivableCheck, Node debtorNode, long id)
    //    {
    //        if (debtorNode.Type is not NodeType.CashDesk)
    //            throw ReceivableCheckTransactionExceptions.InvalidDebtorNodeException(ReceivableCheckTransactionType.ReturnEndorsement, NodeType.CashDesk);

    //        receivableCheck.ReturnEndorsement(id, command.DebtorNodeId, command.IssueDate);
    //    }
    //}
}
