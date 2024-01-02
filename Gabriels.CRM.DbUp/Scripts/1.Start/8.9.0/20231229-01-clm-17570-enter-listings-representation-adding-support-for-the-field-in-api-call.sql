IF EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'IdRepresentation'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered

	DROP COLUMN IdRepresentation
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Agents'
			AND COLUMN_NAME = 'IdRepresentation'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered_Agents ADD IdRepresentation INT
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveSpecification_EnterListings')
DROP PROCEDURE usp_CRM_SaveSpecification_EnterListings
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveEnterListings')
DROP PROCEDURE usp_CRM_SaveEnterListings
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveEnterListings_TempTest')
DROP PROCEDURE usp_CRM_SaveEnterListings_TempTest
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveSpecification_EnterListings_TempTest')
DROP PROCEDURE usp_CRM_SaveSpecification_EnterListings_TempTest
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveSpecification_EnterListings_LogTableTest')
DROP PROCEDURE usp_CRM_SaveSpecification_EnterListings_LogTableTest
GO

IF type_id('[dbo].[EnterListingsAgentsTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsAgentsTVP];

CREATE TYPE [dbo].[EnterListingsAgentsTVP] AS TABLE(
	[IdNo] [int] NULL,
	[IdAgent] [nvarchar](100) NULL,
	[AgentName] [nvarchar](300) NULL,
	[Phone1] [nvarchar](200) NULL,
	[Phone2] [nvarchar](200) NULL,
	[IdPhone1Type] [int] NULL,
	[IdPhone2Type] [int] NULL,
	[Email] [nvarchar](300) NULL,
	[IdRepresentation] [int] NULL
)



