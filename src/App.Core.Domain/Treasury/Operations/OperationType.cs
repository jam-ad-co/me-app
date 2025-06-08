namespace App.Core.Domain.Treasury.Operations
{
    public enum OperationType
    {
        ReceiveCash = 1,
        ReceiptBank = 2,
        ReceiptPos = 3,
        ReceiptCheque = 4,
        DepositReceivableCheque = 5,
        EndorseReceivableCheque = 6,
        CollectReceivableCheque = 7,
        ProtestReceivableCheque = 8,
        ReturnReceivableCheque = 9
    }
}
