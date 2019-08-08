IF OBJECT_ID('Configuration_NewListingsWidget') IS NULL
	CREATE TABLE dbo.[Configuration_NewListingsWidget] (
		[IdWebsite] INT NOT NULL
		,[Configuration] [VARCHAR](MAX) NULL
		,[DateCreated] DATETIME NULL
		,[DateUpdated] DATETIME NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

INSERT INTO dbo.[Configuration_NewListingsWidget] (
	[IdWebsite]
	,[Configuration]
	,[DateCreated]
	)
VALUES (
	0
	,'{"type":"newListingsWidget","title":"New Exclusive Listings Announcements","showTotal":true,"pageSize":4}'
	,GETDATE()
	)