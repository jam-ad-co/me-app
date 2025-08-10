IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'IndexedViews')
    EXEC('CREATE SCHEMA IndexedViews');
GO

DROP VIEW IF EXISTS IndexedViews.ItemWarehouseSummaries;
DROP VIEW IF EXISTS IndexedViews.ItemWarehouseHistories;
DROP VIEW IF EXISTS IndexedViews.PartySummaries;
DROP VIEW IF EXISTS IndexedViews.PartyHistories;
GO

CREATE VIEW IndexedViews.ItemWarehouseHistories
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
		INNER JOIN Sales.SalesInvoices I ON(II.InvoiceId = I.Id);
GO

CREATE VIEW IndexedViews.ItemWarehouseSummaries
WITH SCHEMABINDING
AS
SELECT FiscalPeriodId,
	   WarehouseId, 
	   ItemId, 
	   SUM(InQuantity) InQuantity, 
	   SUM(OutQuantity) OutQuantity, 
	   SUM(InQuantity) - SUM(OutQuantity) Quantity
	FROM IndexedViews.ItemWarehouseHistories
	GROUP BY FiscalPeriodId, WarehouseId, ItemId;
GO

CREATE VIEW IndexedViews.PartyHistories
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
	FROM Sales.SalesInvoices I;
GO

CREATE VIEW IndexedViews.PartySummaries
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
	GROUP BY FiscalPeriodId, PartyId;
GO