IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'RequestType'
		)
BEGIN
	ALTER TABLE PropertyWebsiteRequest ADD RequestType INT
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'RequestType'
		)
BEGIN
	UPDATE PropertyWebsiteRequest
	SET RequestType = 1
	WHERE Recreate = 0

	UPDATE PropertyWebsiteRequest
	SET RequestType = 2
	WHERE Recreate = 1
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'Recreate'
		)
BEGIN
	ALTER TABLE PropertyWebsiteRequest

	DROP COLUMN Recreate
END
GO

IF OBJECT_ID('Archive_Listing_PropertyWebsite') IS NULL
BEGIN
	CREATE TABLE [dbo].[Archive_Listing_PropertyWebsite] (
		[IdPropertyWebsite] [int] NULL
		,[IdListing] [varchar](50) NULL
		,[ProcessStatus] [int] NOT NULL
		,[WebsiteUrl] [varchar](500) NULL
		,[Username] [varchar](500) NULL
		,[Password] [varchar](500) NULL
		,[ResponseLog] [varchar](max) NULL
		,[DateCreated] [datetime] NOT NULL
		,[DedicatedDomain] [varchar](500) NULL
		,[DateExpired] [datetime] NULL
		,[SiteSettings] [varchar](max) NULL
		,[RenewedDate] [datetime] NULL
		,[IncludeBilling] [int] NULL
		,[IdTemplate] [int] NULL
		,[InitialDedicatedDomain] [varchar](500) NULL
		,[RedirectURL] [varchar](500) NULL
		,[DateAddedInitialDedicatedDomain] [datetime] NULL
		,[DateDeleted] [datetime] NULL
		)
END