IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'IndexedViews')
    EXEC('CREATE SCHEMA IndexedViews');
GO

DROP VIEW IF EXISTS IndexedViews.NodeSummaries;
DROP VIEW IF EXISTS IndexedViews.NodeHistories;
GO

CREATE OR ALTER VIEW IndexedViews.NodeHistories
WITH SCHEMABINDING
AS
SELECT PartyId NodeId, 
		8 NodeType,
		IssueDate,
		PayableAmount Debit,
		CAST(0 AS DECIMAL(19, 4)) Credit,
		FiscalPeriodId FiscalPeriodId,
		Description Description,
		N'SalesInvoice' EntryType,
		N'SalesInvoice' ReferenceType,
		Id ReferenceId,
		Number ReferenceNumber
	FROM Sales.SalesInvoices

UNION ALL

SELECT PartyId NodeId, 
		8 NodeType,
		IssueDate,
		PayableAmount Debit,
		CAST(0 AS DECIMAL(19, 4)) Credit,
		FiscalPeriodId FiscalPeriodId,
		Description Description,
		N'PurchaseInvoice' EntryType,
		N'PurchaseInvoice' ReferenceType,
		Id ReferenceId,
		Number ReferenceNumber
	FROM Purchasing.PurchaseInvoices

UNION ALL

SELECT PartyId NodeId, 
		8 NodeType,
		IssueDate,
		CAST(0 AS DECIMAL(19, 4)) Debit,
		TotalAmount Credit,
		FiscalPeriodId FiscalPeriodId,
		Description Description,
		N'Receipt' EntryType,
		N'Receipt' ReferenceType,
		Id ReferenceId,
		Number ReferenceNumber
	FROM Treasury.Receipts R

UNION ALL

SELECT RC.CashDeskId NodeId,
		1 NodeType,
		R.IssueDate,
		RC.Amount Debit,
		CAST(0 AS DECIMAL(19, 4)) Credit,
		R.FiscalPeriodId FiscalPeriodId,
		RC.Description Description,
		N'ReceiptCash' EntryType,
		N'Receipt' ReferenceType,
		R.Id ReferenceId,
		R.Number ReferenceNumber
	FROM Treasury.ReceiptCashes RC
		INNER JOIN Treasury.Receipts R ON(R.Id = RC.ReceiptId)

UNION ALL

SELECT RP.PosId NodeId, 
		4 NodeType,
		R.IssueDate,
		RP.Amount Debit,
		CAST(0 AS DECIMAL(19, 4)) Credit,
		R.FiscalPeriodId FiscalPeriodId,
		RP.Description Description,
		N'ReceiptPosTransaction' EntryType,
		N'Receipt' ReferenceType,
		R.Id ReferenceId,
		R.Number ReferenceNumber
	FROM Treasury.ReceiptPosTransactions RP
		INNER JOIN Treasury.Receipts R ON(R.Id = RP.ReceiptId)

UNION ALL

SELECT RB.BankAccountId NodeId, 
		2 NodeType,
		R.IssueDate,
		RB.Amount Debit,
		CAST(0 AS DECIMAL(19, 4)) Credit,
		R.FiscalPeriodId FiscalPeriodId,
		RB.Description Description,
		N'ReceiptBankTransfer' EntryType,
		N'Receipt' ReferenceType,
		R.Id ReferenceId,
		R.Number ReferenceNumber
	FROM Treasury.ReceiptBankTransfers RB
		INNER JOIN Treasury.Receipts R ON(R.Id = RB.ReceiptId)

UNION ALL

SELECT RCT.DebtorNodeId NodeId,
		N.Type NodeType,
		RCT.IssueDate IssueDate,
		RC.Amount Debit,
		0 Credit,
		RCT.FiscalPeriodId FiscalPeriodId,
		RCT.Description Description,
		N'ReceivableCheckClear' EntryType,
		N'ReceivableCheckTransaction' ReferenceType,
		RCT.Id ReferenceId,
		RCT.Number ReferenceNumber
	FROM Treasury.ReceivableCheckTransactions RCT
		INNER JOIN Treasury.ReceivableChecks RC ON(RC.Id = RCT.ReceivableCheckId)
		INNER JOIN Common.Nodes N ON(N.Id = RCT.DebtorNodeId)
	WHERE RCT.Type = 3 --Clear

UNION ALL

SELECT RCT.DebtorNodeId NodeId,
		N.Type NodeType,
		RCT.IssueDate IssueDate,
		RC.Amount Debit,
		0 Credit,
		RCT.FiscalPeriodId FiscalPeriodId,
		RCT.Description Description,
		N'ReceivableCheckEndorse' EntryType,
		N'ReceivableCheckTransaction' ReferenceType,
		RCT.Id ReferenceId,
		RCT.Number ReferenceNumber
	FROM Treasury.ReceivableCheckTransactions RCT
		INNER JOIN Treasury.ReceivableChecks RC ON(RC.Id = RCT.ReceivableCheckId)
		INNER JOIN Common.Nodes N ON(N.Id = RCT.DebtorNodeId)
	WHERE RCT.Type = 4 --Endorse

UNION ALL

SELECT RCT.DebtorNodeId NodeId,
		N.Type NodeType,
		RCT.IssueDate IssueDate,
		RC.Amount Debit,
		0 Credit,
		RCT.FiscalPeriodId FiscalPeriodId,
		RCT.Description Description,
		N'ReceivableCheckReturn' EntryType,
		N'ReceivableCheckTransaction' ReferenceType,
		RCT.Id ReferenceId,
		RCT.Number ReferenceNumber
	FROM Treasury.ReceivableCheckTransactions RCT
		INNER JOIN Treasury.ReceivableChecks RC ON(RC.Id = RCT.ReceivableCheckId)
		INNER JOIN Common.Nodes N ON(N.Id = RCT.DebtorNodeId)
	WHERE RCT.Type = 5 --Return

UNION ALL

SELECT RCT.DebtorNodeId NodeId,
		N.Type NodeType,
		RCT.IssueDate IssueDate,
		0 Debit,
		RC.Amount Credit,
		RCT.FiscalPeriodId FiscalPeriodId,
		RCT.Description Description,
		N'ReceivableCheckReturnEndorsement' EntryType,
		N'ReceivableCheckTransaction' ReferenceType,
		RCT.Id ReferenceId,
		RCT.Number ReferenceNumber
	FROM Treasury.ReceivableCheckTransactions RCT
		INNER JOIN Treasury.ReceivableChecks RC ON(RC.Id = RCT.ReceivableCheckId)
		INNER JOIN Common.Nodes N ON(N.Id = RCT.DebtorNodeId)
	WHERE RCT.Type = 6 --ReturnEndorsement
GO

CREATE OR ALTER VIEW IndexedViews.NodeSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
		NodeId, 
		SUM(Debit) TotalDebit, 
		SUM(Credit) TotalCredit, 
		SUM(Debit) - SUM(Credit) CurrentBalance,
		CASE 
			WHEN SUM(Debit) - SUM(Credit) > 0 THEN 'Debtor'
			WHEN SUM(Debit) - SUM(Credit) < 0 THEN 'Creditor'
			ELSE 'Neutral'
		END AS CurrentBalanceStatus
	FROM IndexedViews.NodeHistories
	GROUP BY FiscalPeriodId, NodeId
GO