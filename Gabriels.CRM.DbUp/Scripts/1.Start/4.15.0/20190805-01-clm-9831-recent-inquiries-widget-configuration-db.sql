IF OBJECT_ID('Configuration_RecentInquiriesWidget') IS NULL
	CREATE TABLE dbo.[Configuration_RecentInquiriesWidget] (
		[IdWebsite] INT NOT NULL
		,[Configuration] [VARCHAR](MAX) NULL
		,[DateCreated] DATETIME NULL
		,[DateUpdated] DATETIME NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

INSERT INTO dbo.[Configuration_RecentInquiriesWidget] (
	[IdWebsite]
	,[Configuration]
	,[DateCreated]
	)
VALUES (
	0
	,'{"type":"recentInquiriesWidget","title":"Recent Inquiries","showTotal":true,"pageSize":4}'
	,GETDATE()
	)