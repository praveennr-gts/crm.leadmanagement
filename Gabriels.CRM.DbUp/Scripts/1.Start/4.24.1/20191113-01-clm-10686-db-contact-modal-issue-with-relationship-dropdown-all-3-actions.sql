IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContact
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

IF EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactFamilyMemberTVP')
DROP TYPE ContactFamilyMemberTVP

GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactFamilyMemberTVP')
CREATE TYPE [dbo].[ContactFamilyMemberTVP] AS TABLE(
	[IdContactFamilyMember] [int] NULL,
	[FirstName] [varchar](32) NULL,
	[LastName] [varchar](32) NULL,
	[IdContactRelationshipType] [int] NULL,
	[Birthday] [date] NULL,
	[Notes] [varchar](max) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactFamilyMembers'
			AND COLUMN_NAME = 'FirstName'
		)
	ALTER TABLE ContactFamilyMembers ADD FirstName NVARCHAR(200)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactFamilyMembers'
			AND COLUMN_NAME = 'LastName'
		)
	ALTER TABLE ContactFamilyMembers ADD LastName NVARCHAR(200)
	
GO


