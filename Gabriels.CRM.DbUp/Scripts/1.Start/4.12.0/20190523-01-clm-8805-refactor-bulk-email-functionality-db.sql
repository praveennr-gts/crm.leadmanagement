IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND NAME = 'usp_Utility_ProcessCampaignEmailStatsAndActivity'
		)
	DROP PROCEDURE usp_Utility_ProcessCampaignEmailStatsAndActivity
GO

IF EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND NAME = 'CampaignEmailTVP'
		)
	DROP TYPE [dbo].[CampaignEmailTVP]
GO

CREATE TYPE [dbo].[CampaignEmailTVP] AS TABLE (
	[IdContact] [int] NULL
	,[ActivityType] [int] NULL
	,[IdAgentDrip] [varchar](30) NULL
	,[IdRecord] [varchar](max) NULL
	,[Comments] [varchar](max) NULL
	,[IdAccountGroup] [int] NULL
	,[IdAccount] [int] NULL
	,[ValidationGuid] [varchar](500) NULL
	,[ValidationStatus] [int] NULL
	,[ContactName] [varchar](200) NULL
	,[ContactEmail] [varchar](200) NULL
	,[ContactPhone] [varchar](30) NULL
	,[IdAgent] [varchar](30) NULL
	,[IdMessage] [varchar](200) NULL
	,[IdWebsite] [int] NULL
	,[IdCampaign] [int] NULL
	,[IdDripEmail] [int] NULL
	)
GO

