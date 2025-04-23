DROP TRIGGER IF EXISTS Common.TR_BankAccountTransactionHistories_IUD
DROP TRIGGER IF EXISTS Common.TR_PartyTransactionHistories_IUD
DROP TRIGGER IF EXISTS Common.TR_CashBoxTransactionHistories_IUD
GO

CREATE TRIGGER Common.TR_BankAccountTransactionHistories_IUD
ON Common.BankAccountTransactionHistories
AFTER INSERT, UPDATE
AS
BEGIN
	;WITH Del AS(
		SELECT BankAccountId, 
			   SUM(IncreaseAmount) - SUM(DecreaseAmount) Amount
			FROM DELETED
			GROUP BY BankAccountId	
	)
	UPDATE BA
		SET BA.Balance = BA.Balance - Del.Amount
		FROM Common.BankAccounts BA INNER JOIN Del ON(BA.Id = Del.BankAccountId)

	;WITH Ins AS(
		SELECT BankAccountId, 
			   SUM(IncreaseAmount) - SUM(DecreaseAmount) Amount
			FROM INSERTED
			GROUP BY BankAccountId	
	)
	UPDATE BA
		SET BA.Balance = BA.Balance + Ins.Amount
		FROM Common.BankAccounts BA INNER JOIN Ins ON(BA.Id = Ins.BankAccountId)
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