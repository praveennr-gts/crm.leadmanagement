IF OBJECT_ID('Configuration_CalendarEventsWidget') IS NULL
	CREATE TABLE dbo.[Configuration_CalendarEventsWidget] (
		[IdWebsite] INT NOT NULL
		,[Configuration] [VARCHAR](MAX) NULL
		,[DateCreated] DATETIME NULL
		,[DateUpdated] DATETIME NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

INSERT INTO dbo.[Configuration_CalendarEventsWidget] (
	[IdWebsite]
	,[Configuration]
	,[DateCreated]
	)
VALUES (
	0
	,'{"type":"eventsWidget","title":"Calendar","viewLinkUrl":"/CalendarManager","tabs":[{"type":"upcomingEvents","title":"Upcoming Events"},{"type":"pastDueEvents","title":"Past Due Events"}],"tageSize":3}'
	,GETDATE()
	)