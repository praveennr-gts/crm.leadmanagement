IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactLocation'
			AND COLUMN_NAME = 'Region'
		)
BEGIN
	UPDATE ContactLocation
	SET Region = LTRIM(RTRIM(REPLACE(SUBSTRING(Region, CHARINDEX(':', Region), LEN(Region)), ':', '')))
END
GO
IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactLocation'
			AND COLUMN_NAME = 'Region'
		)
BEGIN
	EXEC sp_rename 'ContactLocation.Region'
		,'IdRegion'
		,'COLUMN';
END
GO
IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactLocation'
			AND COLUMN_NAME = 'IdRegion'
		)
BEGIN
	ALTER TABLE ContactLocation

	ALTER COLUMN IdRegion DECIMAL(21, 0);
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_CreateContact')
DROP PROCEDURE usp_CRM_CreateContact
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_UpdateContact')
DROP PROCEDURE usp_CRM_UpdateContact
GO

IF type_id('[dbo].[ContactLocationTVP]') IS NOT NULL
	DROP TYPE [dbo].[ContactLocationTVP];

CREATE TYPE [dbo].[ContactLocationTVP] AS TABLE (
	[IdContactLocation] [int] NULL
	,[Name] [varchar](50) NULL
	,[IdRegion] [decimal] (21, 0) NULL
	,[Action] [varchar](20) NULL
	)