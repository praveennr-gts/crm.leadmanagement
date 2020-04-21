
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'IsAssignedThroughRouting'
		)
BEGIN
	ALTER TABLE Contact ADD IsAssignedThroughRouting BIT DeFAULT(0)
END

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactSecondaryOwners'
			AND COLUMN_NAME = 'DateAssigned'
		)
BEGIN
	ALTER TABLE ContactSecondaryOwners ADD DateAssigned DATETIME NOT NULL DeFAULT(Getdate())
END
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContact
GO

IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact
GO

IF OBJECT_ID('usp_CRM_UploadContactBatch') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContactBatch
GO

IF EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'SecondaryOwnerTVP')
DROP TYPE [dbo].[SecondaryOwnerTVP]
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'SecondaryOwnerTVP')
CREATE TYPE [dbo].[SecondaryOwnerTVP] AS TABLE(
	[IdAppUser] [int] NULL,
	[IdAgent] [varchar](50) NULL,
	[IdAccount] [int] NULL,
	[IdAccountGroup] [int] NULL,
	[AccountHierarchy] [nvarchar](200) NULL,	
	[AssignmentType] [varchar](200) NULL,
	[DateAssigned] [Datetime] NULL
)
GO


