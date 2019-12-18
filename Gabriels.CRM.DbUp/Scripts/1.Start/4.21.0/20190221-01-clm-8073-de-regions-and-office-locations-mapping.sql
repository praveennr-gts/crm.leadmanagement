IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Campaign'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Campaign ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Campaign'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Campaign Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE AppUser ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE AppUser Drop Column IdAccountHierarchy 
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Contact ADD AccountHierarchy NVARCHAR(200)
END
GO

IF  EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Contact Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CalendarEvent'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE CalendarEvent ADD AccountHierarchy NVARCHAR(200)
END
GO

IF  EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CalendarEvent'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE CalendarEvent Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Cache_Agent ADD AccountHierarchy NVARCHAR(200)
END
GO

IF  EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Cache_Agent Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'InternalProcessing_Cache_Agent'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE InternalProcessing_Cache_Agent ADD AccountHierarchy NVARCHAR(200)
END
GO

IF  EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'InternalProcessing_Cache_Agent'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE InternalProcessing_Cache_Agent Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Tags'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Configuration_Tags ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Tags'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Configuration_Tags Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Deal'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Deal ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Deal'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Deal Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'File_Public'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE File_Public ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'File_Public'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE File_Public Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EmailTemplate'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE EmailTemplate ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EmailTemplate'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE EmailTemplate Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE Listing_PocketListing Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RSVPEvent'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE RSVPEvent ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RSVPEvent'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE RSVPEvent Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ServiceProvider'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE ServiceProvider ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ServiceProvider'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE ServiceProvider Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'File_Protected'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE File_Protected ADD AccountHierarchy NVARCHAR(200)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'File_Protected'
			AND COLUMN_NAME = 'IdAccountHierarchy'
		)
BEGIN
	ALTER TABLE File_Protected Drop Column IdAccountHierarchy
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_ParentAccounts'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Cache_ParentAccounts ADD AccountHierarchy NVARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_ParentAccounts_Process'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE Cache_ParentAccounts_Process ADD AccountHierarchy NVARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactSecondaryOwners'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE ContactSecondaryOwners ADD AccountHierarchy NVARCHAR(200)
END
GO

IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContact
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
	[AssignmentType] [varchar](200) NULL
)
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_FollowUpLead'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_FollowUpLead ADD [AccountHierarchy] NVARCHAR (200)
END
GO