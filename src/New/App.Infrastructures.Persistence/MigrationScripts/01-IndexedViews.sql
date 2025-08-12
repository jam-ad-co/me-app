IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'IndexedViews')
    EXEC('CREATE SCHEMA IndexedViews');
GO

DROP VIEW IF EXISTS IndexedViews.ItemWarehouseSummaries;
DROP VIEW IF EXISTS IndexedViews.PartySummaries;
DROP VIEW IF EXISTS IndexedViews.CashDeskSummaries;
DROP VIEW IF EXISTS IndexedViews.PosSummaries;
DROP VIEW IF EXISTS IndexedViews.BankAccountSummaries
DROP VIEW IF EXISTS IndexedViews.ItemWarehouseHistories;
DROP VIEW IF EXISTS IndexedViews.PartyHistories;
DROP VIEW IF EXISTS IndexedViews.CashDeskHistories;
DROP VIEW IF EXISTS IndexedViews.PosHistories;
DROP VIEW IF EXISTS IndexedViews.BankAccountHistories;
GO

CREATE OR ALTER VIEW IndexedViews.ItemWarehouseHistories
WITH SCHEMABINDING
AS
SELECT II.ItemId, 
		II.WarehouseId, 
		I.FiscalPeriodId FiscalPeriodId,
		I.IssueDate,
		CAST(0 AS DECIMAL(19, 4)) InQuantity, 
		BaseUnitQuantity OutQuantity,
		N'Sales.SalesInvoice' EntryType,
		I.Id EntryReferenceId,  
		I.Number EntryReferenceNumber
	FROM Sales.SalesInvoiceItems II
		INNER JOIN Sales.SalesInvoices I ON(II.SalesInvoiceId = I.Id)

UNION ALL

SELECT II.ItemId, 
		II.WarehouseId, 
		I.FiscalPeriodId,
		I.IssueDate,
		BaseUnitQuantity InQuantity,
		CAST(0 AS DECIMAL(19, 4)) OutQuantity, 
		N'Purchasing.PurchaseInvoice' EntryType,
		I.Id EntryReferenceId, 
		I.Number EntryReferenceNumber
	FROM Purchasing.PurchaseInvoiceItems II
		INNER JOIN Purchasing.PurchaseInvoices I ON(II.PurchaseInvoiceId = I.Id)
GO

CREATE OR ALTER VIEW IndexedViews.ItemWarehouseSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
	   WarehouseId, 
	   ItemId, 
	   SUM(InQuantity) InQuantity, 
	   SUM(OutQuantity) OutQuantity, 
	   SUM(InQuantity) - SUM(OutQuantity) Quantity
	FROM IndexedViews.ItemWarehouseHistories
	GROUP BY FiscalPeriodId, WarehouseId, ItemId
GO

CREATE OR ALTER VIEW IndexedViews.PartyHistories
WITH SCHEMABINDING
AS
SELECT PartyId, 
	   FiscalPeriodId FiscalPeriodId,
	   IssueDate,
	   PayableAmount Debit,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   N'Sales.SalesInvoice' EntryType,
	   Id EntryReferenceId,  
	   Number EntryReferenceNumber 
	FROM Sales.SalesInvoices

UNION ALL

SELECT PartyId, 
	   FiscalPeriodId FiscalPeriodId,
	   IssueDate,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   PayableAmount Debit,
	   N'Purchasing.PurchaseInvoice' EntryType,
	   Id EntryReferenceId,  
	   Number EntryReferenceNumber 
	FROM Purchasing.PurchaseInvoices

UNION ALL

SELECT R.PartyId, 
	   R.FiscalPeriodId FiscalPeriodId,
	   R.IssueDate,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   R.TotalAmount Debit,
	   N'Treasury.Receipt' EntryType,
	   Id EntryReferenceId,  
	   Number EntryReferenceNumber 
	FROM Treasury.Receipts R
GO

CREATE OR ALTER VIEW IndexedViews.PartySummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
		PartyId, 
		SUM(Debit) TotalDebit, 
		SUM(Credit) TotalCredit, 
		SUM(Debit) - SUM(Credit) CurrentBalance,
		CASE 
			WHEN SUM(Debit) - SUM(Credit) > 0 THEN 'Debtor'
			WHEN SUM(Debit) - SUM(Credit) < 0 THEN 'Creditor'
			ELSE 'Neutral'
		END AS CurrentBalanceStatus
	FROM IndexedViews.PartyHistories
	GROUP BY FiscalPeriodId, PartyId
GO

CREATE OR ALTER VIEW IndexedViews.CashDeskHistories
WITH SCHEMABINDING
AS
SELECT RCL.CashDeskId, 
	   R.FiscalPeriodId FiscalPeriodId,
	   R.IssueDate,
	   RCL.Amount Debit,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   N'Treasury.Receipt' EntryType,
	   R.Id EntryReferenceId,  
	   R.Number EntryReferenceNumber
	FROM Treasury.ReceiptCashLines RCL
		INNER JOIN Treasury.Receipts R ON(R.Id = RCL.ReceiptId)
GO

CREATE OR ALTER VIEW IndexedViews.CashDeskSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
		CashDeskId, 
		SUM(Debit) TotalDebit, 
		SUM(Credit) TotalCredit, 
		SUM(Debit) - SUM(Credit) CurrentBalance
	FROM IndexedViews.CashDeskHistories
	GROUP BY FiscalPeriodId, CashDeskId
GO

CREATE OR ALTER VIEW IndexedViews.PosHistories
WITH SCHEMABINDING
AS
SELECT RPL.PosId, 
	   R.FiscalPeriodId FiscalPeriodId,
	   R.IssueDate,
	   RPL.Amount Debit,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   N'Treasury.Receipt' EntryType,
	   R.Id EntryReferenceId,  
	   R.Number EntryReferenceNumber
	FROM Treasury.ReceiptPosLines RPL
		INNER JOIN Treasury.Receipts R ON(R.Id = RPL.ReceiptId)
GO

CREATE OR ALTER VIEW IndexedViews.PosSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
		PosId, 
		SUM(Debit) TotalDebit, 
		SUM(Credit) TotalCredit, 
		SUM(Debit) - SUM(Credit) CurrentBalance
	FROM IndexedViews.PosHistories
	GROUP BY FiscalPeriodId, PosId
GO

CREATE OR ALTER VIEW IndexedViews.BankAccountHistories
WITH SCHEMABINDING
AS
SELECT RBL.BankAccountId, 
	   R.FiscalPeriodId FiscalPeriodId,
	   R.IssueDate,
	   RBL.Amount Debit,
	   CAST(0 AS DECIMAL(19, 4)) Credit,
	   N'Treasury.Receipt' EntryType,
	   R.Id EntryReferenceId,  
	   R.Number EntryReferenceNumber
	FROM Treasury.ReceiptBankTransferLines RBL
		INNER JOIN Treasury.Receipts R ON(R.Id = RBL.ReceiptId)
GO

CREATE OR ALTER VIEW IndexedViews.BankAccountSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
		BankAccountId, 
		SUM(Debit) TotalDebit, 
		SUM(Credit) TotalCredit, 
		SUM(Debit) - SUM(Credit) CurrentBalance
	FROM IndexedViews.BankAccountHistories
	GROUP BY FiscalPeriodId, BankAccountId
GO