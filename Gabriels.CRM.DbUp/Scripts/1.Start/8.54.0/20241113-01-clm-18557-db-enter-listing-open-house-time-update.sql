IF EXISTS (
		SELECT TOP 1 1
		FROM EL_Specifications_OpenhouseTime
		WHERE Name = 'Interval'
		)
BEGIN
	UPDATE EL_Specifications_OpenhouseTime
	SET Name = 'Time'
	WHERE IdTime = 2
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_OpenHouses'
			AND COLUMN_NAME = 'OpenHouseTime'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_OpenHouses ADD OpenHouseTime NVARCHAR(MAX)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_OpenHouses'
			AND COLUMN_NAME = 'OpenHouseURL'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_OpenHouses ADD OpenHouseURL NVARCHAR(MAX)
END
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_CRM_SaveEnterListings'
		)
	DROP PROCEDURE usp_CRM_SaveEnterListings
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_CRM_SaveSpecification_EnterListings'
		)
	DROP PROCEDURE usp_CRM_SaveSpecification_EnterListings
GO

IF type_id('[dbo].[EnterListingsOpenHousesTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsOpenHousesTVP];

CREATE TYPE [dbo].[EnterListingsOpenHousesTVP] AS TABLE (
	[IdNo] [int] NULL
	,[OpenHouseDate] [datetime] NULL
	,[IdOpenHouseTime] [int] NULL
	,[IdOpenHouseType] [int] NULL
	,[OpenHouseTime] NVARCHAR(MAX) NULL
	,[OpenHouseURL] NVARCHAR(MAX) NULL
	)
GO

