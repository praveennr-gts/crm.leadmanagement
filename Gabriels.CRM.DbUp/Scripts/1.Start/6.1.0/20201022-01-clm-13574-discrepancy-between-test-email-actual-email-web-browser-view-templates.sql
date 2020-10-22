IF EXISTS(SELECT 1 FROM sys.types WHERE NAME = 'DripContactsTVP')
BEGIN
	DROP PROCEDURE IF EXISTS [dbo].[usp_Utility_PushEmailQueue];
	DROP TYPE [dbo].[DripContactsTVP];	
END
GO

CREATE TYPE [dbo].[DripContactsTVP] AS TABLE(
	[IdContact] [int] NULL,
	[IdCampaign] [int] NULL,
	[ActivityComments] [varchar](max) NULL,
	[ReplyToAddress] [varchar](4000) NULL,
	[ToAddress] [varchar](4000) NULL,
	[CCAddress] [varchar](4000) NULL,
	[BCCAddress] [varchar](4000) NULL,
	[IdRecords] [varchar](max) NULL,
	[FromAddress] [varchar](4000) NULL,
	[Subject] [nvarchar](200) NULL,
	[Body] [nvarchar](max) NULL,
	[BodyText] [nvarchar](max) NULL,
	[MassEmail] [char](1) NULL,
	[IdAgent] [varchar](50) NULL,
	[IdDripEmail] [int] NULL,
	[IdAccountGroup] [int] NULL,
	[IdAccount] [int] NULL,
	[IdAccountName] [varchar](500) NULL,
	[IdWebsite] [int] NULL,
	[PublicAccessToken] [varchar](500) NULL,
	[ValidationGuid] [varchar](500) NULL
)
GO

ALTER TABLE Queue_DripEmail ALTER COLUMN [Subject] NVARCHAR(200);
GO

ALTER TABLE Queue_Email ALTER COLUMN [Subject] NVARCHAR(200);
GO

ALTER TABLE Queue_Email_GGSIR ALTER COLUMN [Subject] NVARCHAR(200);
GO

ALTER TABLE Queue_Email_ListSIR ALTER COLUMN [Subject] NVARCHAR(200);
GO