DROP TRIGGER IF EXISTS Common.TR_BankTransactionHistories_IUD
DROP TRIGGER IF EXISTS Common.TR_PartyTransactionHistories_IUD
DROP TRIGGER IF EXISTS Common.TR_CashBoxTransactionHistories_IUD
GO

CREATE TRIGGER Common.TR_BankTransactionHistories_IUD
ON Common.BankTransactionHistories
AFTER INSERT, UPDATE
AS
BEGIN
	;WITH Del AS(
		SELECT BankId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM DELETED
			GROUP BY BankId, FinancialPeriodId
	)
	UPDATE BS
		SET BS.TotalCredits = BS.TotalCredits - Del.Credit,
		    BS.TotalDebits = BS.TotalDebits - Del.Debit
		FROM Common.BankAccountsummaries BS INNER JOIN Del ON(BS.FinancialPeriodId = Del.FinancialPeriodId AND BS.BankId = Del.BankId)

	;WITH Ins AS(
		SELECT BankId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM INSERTED
			GROUP BY BankId, FinancialPeriodId
	)
	UPDATE BS
		SET BS.TotalCredits = BS.TotalCredits + Ins.Credit,
		    BS.TotalDebits = BS.TotalDebits + Ins.Debit
		FROM Common.BankAccountsummaries BS INNER JOIN Ins ON(BS.FinancialPeriodId = Ins.FinancialPeriodId AND BS.BankId = Ins.BankId)
END
GO

CREATE TRIGGER Common.TR_PartyTransactionHistories_IUD
ON Common.PartyTransactionHistories
AFTER INSERT, UPDATE
AS
BEGIN
	;WITH Del AS(
		SELECT PartyId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM DELETED
			GROUP BY PartyId, FinancialPeriodId
	)
	UPDATE PS
		SET PS.TotalCredits = PS.TotalCredits - Del.Credit,
		    PS.TotalDebits = PS.TotalDebits - Del.Debit
		FROM Common.PartySummaries PS INNER JOIN Del ON(PS.FinancialPeriodId = Del.FinancialPeriodId AND PS.PartyId = Del.PartyId)

	;WITH Ins AS(
		SELECT PartyId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM INSERTED
			GROUP BY PartyId, FinancialPeriodId
	)
	UPDATE PS
		SET PS.TotalCredits = PS.TotalCredits + Ins.Credit,
		    PS.TotalDebits = PS.TotalDebits + Ins.Debit
		FROM Common.PartySummaries PS INNER JOIN Ins ON(PS.FinancialPeriodId = Ins.FinancialPeriodId AND PS.PartyId = Ins.PartyId)
END
GO

CREATE TRIGGER Common.TR_CashBoxTransactionHistories_IUD
ON Common.CashBoxTransactionHistories
AFTER INSERT, UPDATE
AS
BEGIN
	;WITH Del AS(
		SELECT CashBoxId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM DELETED
			GROUP BY CashBoxId, FinancialPeriodId
	)
	UPDATE CBS
		SET CBS.TotalCredits = CBS.TotalCredits - Del.Credit,
		    CBS.TotalDebits = CBS.TotalDebits - Del.Debit
		FROM Common.CashBoxSummaries CBS INNER JOIN Del ON(CBS.FinancialPeriodId = Del.FinancialPeriodId AND CBS.CashBoxId = Del.CashBoxId)

	;WITH Ins AS(
		SELECT CashBoxId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM INSERTED
			GROUP BY CashBoxId, FinancialPeriodId
	)
	UPDATE CBS
		SET CBS.TotalCredits = CBS.TotalCredits + Ins.Credit,
		    CBS.TotalDebits = CBS.TotalDebits + Ins.Debit
		FROM Common.CashBoxSummaries CBS INNER JOIN Ins ON(CBS.FinancialPeriodId = Ins.FinancialPeriodId AND CBS.CashBoxId = Ins.CashBoxId)
END
GO