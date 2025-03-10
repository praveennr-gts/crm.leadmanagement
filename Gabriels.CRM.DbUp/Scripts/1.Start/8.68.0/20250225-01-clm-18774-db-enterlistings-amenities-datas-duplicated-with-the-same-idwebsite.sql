IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Amenities'
			AND COLUMN_NAME = 'IdType'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_Amenities ADD IdType INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Amenities'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_Amenities ADD Title VARCHAR(300)
END
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_Configuration_GetEL_Amenities_Category'
		)
	DROP PROCEDURE usp_Configuration_GetEL_Amenities_Category
GO

IF type_id('[dbo].[AmenitiesTVP]') IS NOT NULL
	DROP TYPE [dbo].[AmenitiesTVP];

CREATE TYPE [dbo].[AmenitiesTVP] AS TABLE(
	[IdType] [int] NOT NULL,
	[IdAmenities] [int] NOT NULL,
	[Title] [varchar](300) NOT NULL
)
GO
