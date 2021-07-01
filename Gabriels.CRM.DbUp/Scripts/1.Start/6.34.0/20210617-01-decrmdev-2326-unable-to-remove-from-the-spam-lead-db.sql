IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_AddUpdateContactListingPreference')
DROP PROCEDURE usp_CRM_AddUpdateContactListingPreference
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_CreateContact')
DROP PROCEDURE usp_CRM_CreateContact
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_UpdateContact')
DROP PROCEDURE usp_CRM_UpdateContact
GO

IF type_id('[dbo].[ContactListingPreferenceTVP]') IS NOT NULL
	DROP TYPE [dbo].[ContactListingPreferenceTVP];

CREATE TYPE [dbo].[ContactListingPreferenceTVP] AS TABLE(
	[IdListingPreference] [int] NULL,
	[IdListing] [nvarchar](200) NULL,
	[Address1] [nvarchar](150) NULL,
	[Address2] [nvarchar](150) NULL,
	[Country] [nvarchar](30) NULL,
	[State] [nvarchar](50) NULL,
	[City] [nvarchar](50) NULL,
	[Zip] [nvarchar](20) NULL,
	[Bedrooms] [int] NULL,
	[Bathrooms] [int] NULL,
	[MinPrice] [decimal](18, 0) NULL,
	[MaxPrice] [decimal](18, 0) NULL
	)


	

