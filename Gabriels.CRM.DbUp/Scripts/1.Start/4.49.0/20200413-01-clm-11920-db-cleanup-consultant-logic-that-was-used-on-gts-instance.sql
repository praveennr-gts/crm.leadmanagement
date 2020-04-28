IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact
GO

IF OBJECT_ID('usp_CRM_UploadContactBatch') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContactBatch
GO

IF EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'UploadContactTVP'
		)
DROP TYPE [dbo].[UploadContactTVP]

GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'UploadContactTVP'
		)
CREATE TYPE [dbo].[UploadContactTVP] AS TABLE(
	[FirstName] [nvarchar](100) NULL,
	[LastName] [nvarchar](100) NULL,
	[ContactEmails] [varchar](max) NULL,
	[ExtraInfo] [varchar](max) NULL,
	[Tag] [varchar](max) NULL,
	[IdParentContact] [int] NULL,
	[Title] [varchar](32) NULL,
	[AutoConvertToLead] [bit] NULL,
	[PrimaryPhone] [varchar](40) NULL,
	[MobilePhone] [varchar](40) NULL,
	[WorkPhone] [varchar](40) NULL,
	[IdContactType] [varchar](30) NULL,
	[Company] [varchar](128) NULL,
	[Address1] [varchar](150) NULL,
	[Address2] [varchar](150) NULL,
	[City] [varchar](50) NULL,
	[State] [varchar](50) NULL,
	[Zip] [varchar](20) NULL,
	[Country] [varchar](30) NULL,
	[Notes] [varchar](max) NULL,
	[SubscribedToEmails] [bit] NULL,
	[CommercialBudget] [decimal](14, 2) NULL,
	[ResidentialBudget] [decimal](14, 2) NULL,
	[RenterBudget] [decimal](14, 2) NULL,
	[IdContactStatus] [int] NULL,
	[AgentEmail] [nvarchar](150) NULL
)
GO

IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate
GO

IF EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'ContactBatchUpdateTVP'
		)
DROP TYPE [dbo].[ContactBatchUpdateTVP]

GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'ContactBatchUpdateTVP'
		)

CREATE TYPE [dbo].[ContactBatchUpdateTVP] AS TABLE(
	[IdContact] [int] NULL,
	[FirstName] [nvarchar](100) NULL,
	[LastName] [nvarchar](100) NULL,
	[Tag] [varchar](max) NULL,
	[ContactEmails] [varchar](max) NULL,
	[PrimaryPhone] [varchar](40) NULL,
	[MobilePhone] [varchar](40) NULL,
	[WorkPhone] [varchar](40) NULL,
	[CommercialBudget] [decimal](14, 2) NULL,
	[ResidentialBudget] [decimal](14, 2) NULL,
	[RenterBudget] [decimal](14, 2) NULL,
	[SubscribedToEmails] [bit] NULL
)
GO


