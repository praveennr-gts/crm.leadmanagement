SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_Accounts_ContactInfo') IS NOT NULL
	DROP VIEW [vw_Admin_Accounts_ContactInfo]
GO

CREATE VIEW [dbo].[vw_Admin_Accounts_ContactInfo]
AS
SELECT IdAccount
	,IdAccountGroup
	,PrimaryContactFirstName
	,PrimaryContactLastName
	,PrimaryContactPhone1
	,PrimaryContactPhone2
	,PrimaryContactEmail
	,PrimaryContactUrl
	,SecondaryContactFirstName
	,SecondaryContactLastName
	,SecondaryContactPhone1
	,SecondaryContactPhone2
	,SecondaryContactEmail
	,SecondaryContactUrl
	,FUsePrimaryContactName
	,FUsePrimaryContactPhone1
	,FUsePrimaryContactPhone2
	,FUsePrimaryContactEmail
	,FUsePrimaryContactUrl
	,FUseSecondaryContactName
	,FUseSecondaryContactPhone1
	,FUseSecondaryContactPhone2
	,FUseSecondaryContactEmail
	,FUseSecondaryContactUrl
	,CreatedBy
	,CreatedDate
	,LastUpdatedBy
	,LastUpdated
FROM [ext].[vw_Accounts_ContactInfo]
GO