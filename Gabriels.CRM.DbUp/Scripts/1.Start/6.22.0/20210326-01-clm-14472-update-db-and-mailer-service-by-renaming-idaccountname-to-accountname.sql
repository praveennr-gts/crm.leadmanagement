IF (OBJECT_ID('usp_Utility_PushEmailQueue') IS NOT NULL)
	DROP PROCEDURE usp_Utility_PushEmailQueue
GO

IF TYPE_ID(N'DripContactsTVP') IS NOT NULL
BEGIN
	DROP TYPE DripContactsTVP

	CREATE TYPE [dbo].[DripContactsTVP] AS TABLE (
		[IdContact] [int] NULL
		,[IdCampaign] [int] NULL
		,[ActivityComments] [varchar](max) NULL
		,[ReplyToAddress] [varchar](4000) NULL
		,[ToAddress] [varchar](4000) NULL
		,[CCAddress] [varchar](4000) NULL
		,[BCCAddress] [varchar](4000) NULL
		,[IdRecords] [varchar](max) NULL
		,[FromAddress] [varchar](4000) NULL
		,[Subject] [nvarchar](200) NULL
		,[Body] [nvarchar](max) NULL
		,[BodyText] [nvarchar](max) NULL
		,[MassEmail] [char](1) NULL
		,[IdAgent] [varchar](50) NULL
		,[IdDripEmail] [int] NULL
		,[IdAccountGroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AccountName] [varchar](500) NULL
		,[IdWebsite] [int] NULL
		,[PublicAccessToken] [varchar](500) NULL
		,[ValidationGuid] [varchar](500) NULL
		)
END