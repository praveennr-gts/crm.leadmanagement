IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_ProcessFollowUpNotification')
DROP PROCEDURE usp_ProcessFollowUpNotification
GO

IF type_id('[dbo].[FollowUpLeadTVP]') IS NOT NULL
	DROP TYPE [dbo].[FollowUpLeadTVP];

CREATE TYPE [dbo].[FollowUpLeadTVP] AS TABLE(
	[Name] [varchar](200) NULL,
	[Email] [varchar](200) NULL,
	[Phone] [varchar](200) NULL,
	[StatusName] [varchar](200) NULL,
	[IdContact] [int] NULL
)
GO