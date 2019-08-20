IF OBJECT_ID('Configuration_LeadSummary') IS NULL
	CREATE TABLE dbo.[Configuration_LeadSummary] (
		[IdWebsite] INT NOT NULL
		,[Configuration] [VARCHAR](MAX) NULL
		,[DateCreated] DATETIME NULL
		,[DateUpdated] DATETIME NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

INSERT INTO dbo.[Configuration_LeadSummary] (
	[IdWebsite]
	,[Configuration]
	,[DateCreated]
	)
VALUES (
	0
	,'{"type":"leadSummaryWidget","title":"Lead Summary","tabs":[{"type":"new-10","title":"New"},{"type":"engaged-20","title":"Engaged"},{"type":"cold-50","title":"Cold"},{"type":"warm-40","title":"Warm"},{"type":"closed-60","title":"Closed"}],"timeline":["Day","Week"]}'
	,GETDATE()
	)