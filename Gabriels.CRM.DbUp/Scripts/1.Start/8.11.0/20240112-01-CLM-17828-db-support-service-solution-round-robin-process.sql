IF OBJECT_ID(N'SupportService_RoundRobinUsers', N'U') IS NULL
BEGIN
	CREATE TABLE SupportService_RoundRobinUsers (
		OrderNo INT IDENTITY NOT NULL
		,IdAppuser INT
		,UserName VARCHAR(600)
		,IsAvailable BIT
		,AwayFrom DATETIME
		,AwayTo DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'SupportserviceRoundRobinTVP'
		)
BEGIN
	CREATE TYPE [dbo].[SupportserviceRoundRobinTVP] AS TABLE (
		[IdAppuser] [INT] NULL
		,[UserName] [VARCHAR](600) NULL
		,[IsAvailable] [BIT] NULL
		,[AwayFrom] [DATETIME] NULL
		,[AwayTo] [DATETIME] NULL
		)
END