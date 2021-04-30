IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'SpamEmails'
			AND COLUMN_NAME IN (
				'IdAppUserContext'
				,'AccountHierarchy'
				,'IsSpam'
				)
		)
BEGIN
	ALTER TABLE SpamEmails ADD IdAppUserContext INT
		,AccountHierarchy NVARCHAR(100)
		,IsSpam BIT 
END
GO

