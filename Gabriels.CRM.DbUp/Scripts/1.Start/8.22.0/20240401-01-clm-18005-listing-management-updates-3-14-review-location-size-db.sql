IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'SqFootAveragePrice'
		)
BEGIN
	EXEC sp_RENAME 'EnterListings_ManuallyEntered.SqFootAveragePrice'
		,'SqFeetInterior'
		,'COLUMN'
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'SqFeetInterior'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered

	ALTER COLUMN SqFeetInterior INT
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'LotAcreage'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered

	ALTER COLUMN LotAcreage [decimal] (
		18
		,2
		)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'LotSize'
		)
BEGIN
	EXEC sp_RENAME 'EnterListings_ManuallyEntered.LotSize'
		,'SqMeterLotSize'
		,'COLUMN'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EnterListings_ManuallyEntered
		WHERE SqMeterLotSize LIKE '%.%'
		)
BEGIN
	UPDATE EnterListings_ManuallyEntered
	SET SqMeterLotSize = CASE 
			WHEN Isnumeric(SqMeterLotSize) = 1
				THEN CONVERT(DECIMAL(18, 2), SqMeterLotSize)
			ELSE 0
			END
	FROM EnterListings_ManuallyEntered
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'SqMeterLotSize'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered

	ALTER COLUMN SqMeterLotSize [decimal] (
		18
		,2
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Agents'
			AND COLUMN_NAME = 'Primary'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_Agents ADD [Primary] INT
END
GO

IF EXISTS (
		SELECT *
		FROM EnterListings_ManuallyEntered_Agents
		WHERE ISNULL([Primary], '') = ''
		)
BEGIN
		;WITH cte
	AS (
		SELECT Idno
			,Idlisting
			,ROW_NUMBER() OVER (
				PARTITION BY Idlisting ORDER BY idno ASC
				) AS [Primary]
		FROM EnterListings_ManuallyEntered_Agents
		)
	UPDATE EnterListings_ManuallyEntered_Agents
	SET [Primary] = b.[Primary]
	FROM EnterListings_ManuallyEntered_Agents a
	INNER JOIN cte b ON a.IdNo = b.Idno
		AND a.Idlisting = b.IdListing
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

IF type_id('[dbo].[EnterListingsAgentsTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsAgentsTVP];

CREATE TYPE [dbo].[EnterListingsAgentsTVP] AS TABLE (
	[IdNo] [int] NULL
	,[IdAgent] [nvarchar](100) NULL
	,[AgentName] [nvarchar](300) NULL
	,[Phone1] [nvarchar](200) NULL
	,[Phone2] [nvarchar](200) NULL
	,[IdPhone1Type] [int] NULL
	,[IdPhone2Type] [int] NULL
	,[Email] [nvarchar](300) NULL
	,[IdRepresentation] [int] NULL
	,[Primary] INT NULL
	)
GO

