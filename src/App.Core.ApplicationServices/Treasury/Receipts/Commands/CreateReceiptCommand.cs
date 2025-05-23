//using App.Core.ApplicationsServices;
//using App.Core.Domain.Treasury.Receipts;
//using App.Framework.ApplicationServices;
//using App.Framework.Exceptions;
//using App.Framework.Validation.Throw;

//namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
//{
//    public class CreateReceiptCommand : ICommand<long>
//    {
//        public CreateReceiptCommand(long number, string secondaryNumber, DateOnly transactionDate,
//            short financialPeriodId, ReceiptType type, decimal totalAmount, string description,
//            List<CreateReceiptCashDto> cashes)
//        {
//            Number = number;
//            SecondaryNumber = secondaryNumber;
//            TransactionDate = transactionDate;
//            FinancialPeriodId = financialPeriodId;
//            Type = type;
//            TotalAmount = totalAmount;
//            Description = description;
//            Cashes = cashes;
//        }

//        public long Number { get; set; }
//        public string SecondaryNumber { get; set; }
//        public DateOnly TransactionDate { get; set; }
//        public short FinancialPeriodId { get; set; }
//        public ReceiptType Type { get; set; }
//        public decimal TotalAmount { get; set; }
//        public string Description { get; set; }
//        public List<CreateReceiptCashDto> Cashes { get; set; }
//    }

//    public class CreateReceiptCashDto
//    {
//        public CreateReceiptCashDto(short predefinedAccountMappingId, short predefinedDetailedAccountId,
//            short contextualAccountMappingId, short contextualDetailedAccountId, decimal amount, string description)
//        {
//            PredefinedAccountMappingId = predefinedAccountMappingId;
//            PredefinedDetailedAccountId = predefinedDetailedAccountId;
//            ContextualAccountMappingId = contextualAccountMappingId;
//            ContextualDetailedAccountId = contextualDetailedAccountId;
//            Amount = amount;
//            Description = description;
//        }

//        public short PredefinedAccountMappingId { get; set; }
//        public short PredefinedDetailedAccountId { get; set; }

//        public short ContextualAccountMappingId { get; set; }
//        public short ContextualDetailedAccountId { get; set; }

//        public decimal Amount { get; set; }
//        public string Description { get; set; }
//    }

//    public class CreateReceiptCommandHandler : ApplicationCommandHandler<CreateReceiptCommand, long>
//    {
//        private readonly IReceiptsRepository receiptsRepository;
//        private readonly IPredefinedAccountMappingsRepository predefinedAccountMappingsRepository;
//        private readonly IContextualAccountMappingsRepository contextualAccountMappingsRepository;

//        public CreateReceiptCommandHandler(IReceiptsRepository receiptsRepository,
//            IPredefinedAccountMappingsRepository predefinedAccountMappingsRepository,
//            IContextualAccountMappingsRepository contextualAccountMappingsRepository)
//        {
//            this.receiptsRepository = receiptsRepository;
//            this.predefinedAccountMappingsRepository = predefinedAccountMappingsRepository;
//            this.contextualAccountMappingsRepository = contextualAccountMappingsRepository;
//        }

//        public override async Task<long> HandleAsync(CreateReceiptCommand command, CancellationToken cancellationToken)
//        {
//            var id = await receiptsRepository.GenerateNextIdAsync(cancellationToken);

//            var receipt = new Receipt(id, command.Number, command.SecondaryNumber, command.TransactionDate,
//                command.FinancialPeriodId, command.Type, command.TotalAmount, command.Description);

//            foreach (var item in command.Cashes)
//            {
//                var predefinedAccountMapping = await predefinedAccountMappingsRepository.GetAsync(item.PredefinedAccountMappingId, cancellationToken);
//                predefinedAccountMapping.IfNull().Throw<NotFoundException>();

//                var contextualAccountMapping = await contextualAccountMappingsRepository.GetAsync(item.ContextualAccountMappingId, cancellationToken);
//                contextualAccountMapping.IfNull().Throw<NotFoundException>();

//                receipt.AddCashItem(item.PredefinedAccountMappingId, predefinedAccountMapping.SubsidiaryAccountId, item.PredefinedDetailedAccountId,
//                    item.ContextualAccountMappingId, contextualAccountMapping.SubsidiaryAccountId, item.ContextualDetailedAccountId,
//                    item.Amount, item.Description);
//            }

//            receipt.FinalizeCreation();

//            await receiptsRepository.AddAsync(receipt, cancellationToken);

//            return id;
//        }
//    }
//}

