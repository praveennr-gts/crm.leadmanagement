IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'DripContactsTVP')
CREATE TYPE [dbo].[DripContactsTVP] AS TABLE(
	[IdContact] [int] NULL,
	[IdCampaign] [int] NULL,
	[ActivityComments] [varchar] (max) NULL,
	[ReplyToAddress] [varchar] (4000) NULL,
	[ToAddress] [varchar] (4000) NULL,
	[CCAddress] [varchar] (4000) NULL,
	[BCCAddress] [varchar] (4000) NULL,
	[IdRecords] [varchar] (max) NULL,
	[FromAddress] [varchar] (4000) NULL,
	[Subject] [varchar] (200) NULL,
	[Body] [varchar] (max) NULL,
	[BodyText] [varchar] (max) NULL,
	[MassEmail] [char] (1) NULL,
	[IdAgent] [varchar] (50) NULL,
	[IdDripEmail] [int] NULL,
	[IdAccountGroup] [int] NULL,
	[IdAccount] [int] NULL,
	[IdAccountName] [varchar] (500) NULL,
	[IdWebsite] [int] NULL,
	[PublicAccessToken] [varchar] (500) NULL,
	[ValidationGuid] [varchar] (500) NULL		
)