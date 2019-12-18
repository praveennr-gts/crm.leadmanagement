IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'FollowUpLeadTVP')
CREATE TYPE [dbo].[FollowUpLeadTVP] AS TABLE(
	[Name] [varchar](200) NULL,
	[StatusName] [varchar](200) NULL,
	[Email] [varchar](200) NULL,
	[Phone] [varchar](200) NULL,
	[IdContact] INT NULL
)

