IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Cache_ParentAccounts_IN_Accounts'
		)
BEGIN
	CREATE TABLE Cache_ParentAccounts_IN_Accounts (
		Id INT IDENTITY
		,IdAccountGroup INT
		,IdAccount INT
		)
END
GO
