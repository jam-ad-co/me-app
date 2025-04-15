DROP TRIGGER IF EXISTS Common.TR_BankAccountTransactions_IUD
GO

CREATE TRIGGER Common.TR_BankAccountTransactions_IUD
ON Common.BankAccountTransactions
AFTER INSERT, UPDATE, DELETE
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
		FROM Del INNER JOIN Common.BankAccounts BA ON(BA.Id = Del.BankAccountId)

	;WITH Ins AS(
		SELECT BankAccountId, 
			   SUM(IncreaseAmount) - SUM(DecreaseAmount) Amount
			FROM INSERTED
			GROUP BY BankAccountId	
	)
	UPDATE BA
		SET BA.Balance = BA.Balance + Ins.Amount
		FROM Ins INNER JOIN Common.BankAccounts BA ON(BA.Id = Ins.BankAccountId)
END;