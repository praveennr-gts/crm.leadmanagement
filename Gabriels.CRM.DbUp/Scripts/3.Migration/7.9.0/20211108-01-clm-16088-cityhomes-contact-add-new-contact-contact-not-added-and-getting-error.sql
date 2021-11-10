IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_CRM_CreateContact'
		)
	DROP PROCEDURE usp_CRM_CreateContact
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_CRM_UpdateContact'
		)
	DROP PROCEDURE usp_CRM_UpdateContact
GO

IF type_id('[dbo].[ContactListingTVP]') IS NOT NULL
	DROP TYPE [dbo].[ContactListingTVP];
GO

CREATE TYPE [dbo].[ContactListingTVP] AS TABLE (
	[IdListing] [varchar](300) NULL
	,[Action] [varchar](20) NULL
	)
GO

ALTER TABLE RenterListingPreference

ALTER COLUMN IdListing NVARCHAR(100)
GO

ALTER TABLE SellerListingPreference

ALTER COLUMN IdListing NVARCHAR(100)
GO

ALTER TABLE LandlordListingPreference

ALTER COLUMN IdListing NVARCHAR(100)
GO

