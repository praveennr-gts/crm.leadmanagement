IF OBJECT_ID('Configuration_PropertyPurposes') IS NULL
	CREATE TABLE dbo.[Configuration_PropertyPurposes] (
		[IdPropertyPurpose] INT IDENTITY(1, 1)
		,[IdWebsite] INT NOT NULL
		,[Name] VARCHAR(500)
		,[Key] VARCHAR(500) CONSTRAINT [PK_Configuration_PropertyPurposes] PRIMARY KEY CLUSTERED (IdPropertyPurpose ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
GO

INSERT INTO dbo.[Configuration_PropertyPurposes] (
	[IdWebsite]
	,[Name]
	)
VALUES (
	0
	,'Primary'
	)
	,(
	0
	,'Secondary'
	)
	,(
	0
	,'Pied-a-Terre'
	)
	,(
	0
	,'Investment'
	)
	,(
	0
	,'NY Upgrade'
	)
	,(
	0
	,'Downgrade '
	)
GO

UPDATE dbo.[Configuration_PropertyPurposes]
SET [Key] = LOWER(dbo.[fn_GenerateSlug]([Name]) + '-' + CONVERT(VARCHAR, [IdPropertyPurpose]))
WHERE [Key] IS NULL
GO
