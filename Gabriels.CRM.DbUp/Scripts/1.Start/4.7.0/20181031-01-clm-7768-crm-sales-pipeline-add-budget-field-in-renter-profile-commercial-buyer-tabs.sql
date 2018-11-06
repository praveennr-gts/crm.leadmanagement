IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPreference'
			AND COLUMN_NAME = 'ResidentialBudget'
		)
	ALTER TABLE ContactPreference ADD ResidentialBudget DECIMAL(14, 2)

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPreference'
			AND COLUMN_NAME = 'CommercialBudget'
		)
	ALTER TABLE ContactPreference ADD CommercialBudget DECIMAL(14, 2)

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RenterPreference'
			AND COLUMN_NAME = 'Budget'
		)
	ALTER TABLE RenterPreference ADD Budget DECIMAL(14, 2)

GO

UPDATE b
SET b.ResidentialBudget = a.Budget
FROM Contact a
INNER JOIN ContactPreference b ON a.idcontact = b.idcontact

IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE NAME = 'IX_Contact_IdContact_IdAccountGroup_IdAccount_Active_Budget'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
	DROP INDEX IX_Contact_IdContact_IdAccountGroup_IdAccount_Active_Budget ON dbo.Contact

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.objects o
		INNER JOIN sys.columns c ON o.object_id = c.object_id
		WHERE o.NAME = 'Contact'
			AND c.NAME = 'Budget'
		)
	ALTER TABLE dbo.Contact DROP COLUMN Budget