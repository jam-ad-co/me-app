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
		FROM Common.BankSummeries BS INNER JOIN Del ON(BS.FinancialPeriodId = Del.FinancialPeriodId AND BS.BankId = Del.BankId)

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
		FROM Common.BankSummeries BS INNER JOIN Ins ON(BS.FinancialPeriodId = Ins.FinancialPeriodId AND BS.BankId = Ins.BankId)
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
	UPDATE PBS
		SET PBS.TotalCredits = PBS.TotalCredits - Del.Credit,
		    PBS.TotalDebits = PBS.TotalDebits - Del.Debit
		FROM Common.PartyBalanceSnapshots PBS INNER JOIN Del ON(PBS.FinancialPeriodId = Del.FinancialPeriodId AND PBS.PartyId = Del.PartyId)

	;WITH Ins AS(
		SELECT PartyId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM INSERTED
			GROUP BY PartyId, FinancialPeriodId
	)
	UPDATE PBS
		SET PBS.TotalCredits = PBS.TotalCredits + Ins.Credit,
		    PBS.TotalDebits = PBS.TotalDebits + Ins.Debit
		FROM Common.PartyBalanceSnapshots PBS INNER JOIN Ins ON(PBS.FinancialPeriodId = Ins.FinancialPeriodId AND PBS.PartyId = Ins.PartyId)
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
	UPDATE PBS
		SET PBS.TotalCredits = PBS.TotalCredits - Del.Credit,
		    PBS.TotalDebits = PBS.TotalDebits - Del.Debit
		FROM Common.CashBoxBalanceSnapshots PBS INNER JOIN Del ON(PBS.FinancialPeriodId = Del.FinancialPeriodId AND PBS.CashBoxId = Del.CashBoxId)

	;WITH Ins AS(
		SELECT CashBoxId, 
			   FinancialPeriodId,
			   SUM(Credit) Credit,
			   SUM(Debit) Debit
			FROM INSERTED
			GROUP BY CashBoxId, FinancialPeriodId
	)
	UPDATE PBS
		SET PBS.TotalCredits = PBS.TotalCredits + Ins.Credit,
		    PBS.TotalDebits = PBS.TotalDebits + Ins.Debit
		FROM Common.CashBoxBalanceSnapshots PBS INNER JOIN Ins ON(PBS.FinancialPeriodId = Ins.FinancialPeriodId AND PBS.CashBoxId = Ins.CashBoxId)
END
GO