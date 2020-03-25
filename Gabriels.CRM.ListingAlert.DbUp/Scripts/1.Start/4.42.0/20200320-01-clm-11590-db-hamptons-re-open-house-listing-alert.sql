IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'IntTVP'
		)
	CREATE TYPE [dbo].[IntTVP] AS TABLE ([Value] [int] NULL)
GO

IF OBJECT_ID('Campaign_Leads') IS NULL
BEGIN
	CREATE TABLE Campaign_Leads (
		IdCampaign INT
		,IdLead INT
		)
END
GO

IF OBJECT_ID('Log_Auto_Deactivate_ListingSearch') IS NULL
BEGIN
	CREATE TABLE [dbo].[Log_Auto_Deactivate_ListingSearch] (
		[IdLog] [int] IDENTITY(1, 1) NOT NULL
		,[IdCampaign] [int] NOT NULL
		,[DateDeActivated] [datetime] NULL
		)
END
GO

IF OBJECT_ID('Configuration_ListingSearchTemplates') IS NULL
BEGIN
	CREATE TABLE Configuration_ListingSearchTemplates (
		IdWebsite INT
		,AlertType INT
		,IdTemplate INT
		,TemplateName VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ListingAlerts'
			AND COLUMN_NAME = 'AlertType'
		)
BEGIN
	ALTER TABLE ListingAlerts ADD AlterType INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ListingAlerts'
			AND COLUMN_NAME = 'IdTemplate'
		)
BEGIN
	ALTER TABLE ListingAlerts ADD IdEmailTemplate INT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'ContactsTVP'
		)
	CREATE TYPE [dbo].[ContactsTVP] AS TABLE (
		[IdContact] [int] NULL
		,[ContactEmail] VARCHAR(200)
		,[ValidationGuid] VARCHAR(500)
		)