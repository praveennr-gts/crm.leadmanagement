IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'ContactChangeLogs'
		)
BEGIN
	CREATE TABLE dbo.ContactChangeLogs (
		IdContactChangeLog INT NOT NULL IDENTITY(1, 1)
		,IdContact INT NOT NULL
		,Action VARCHAR(50) NOT NULL
		,IsProcessed BIT NOT NULL
		,Source VARCHAR(50) NOT NULL
		,DateCreated DATETIME NOT NULL
		) ON [PRIMARY]

	--GO
	ALTER TABLE dbo.ContactChangeLogs ADD CONSTRAINT DF_ContactChangeLogs_IsProcessed DEFAULT 0
	FOR IsProcessed

	ALTER TABLE dbo.ContactChangeLogs ADD CONSTRAINT DF_ContactChangeLogs_DateCreated DEFAULT getdate ()
	FOR DateCreated

	--GO
	ALTER TABLE dbo.ContactChangeLogs ADD CONSTRAINT PK_ContactChangeLogs PRIMARY KEY CLUSTERED (IdContactChangeLog)
		WITH (
				STATISTICS_NORECOMPUTE = OFF
				,IGNORE_DUP_KEY = OFF
				,ALLOW_ROW_LOCKS = ON
				,ALLOW_PAGE_LOCKS = ON
				) ON [PRIMARY]
			--GO
END