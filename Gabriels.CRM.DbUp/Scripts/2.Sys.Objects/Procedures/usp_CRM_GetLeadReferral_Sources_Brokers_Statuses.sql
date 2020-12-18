SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadReferral_Sources_Brokers_Statuses') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadReferral_Sources_Brokers_Statuses
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadReferral_Sources_Brokers_Statuses] @Type INT
AS
BEGIN
	SET NOCOUNT ON;

	IF @Type = 1 -----Lead Type
		SELECT a.IdLeadType
			,b.[Name]
		FROM dbo.Configuration_LeadTypes a
		INNER JOIN dbo.Configuration_Website_LeadTypes b
		ON a.IdLeadType = b.IdLeadType AND b.IdWebsite = 0
		WHERE a.IdLeadType < 100
			OR (
				a.IdLeadType >= 3200
				AND a.IdLeadType < 3300
				)
			OR a.IdLeadType = 2530
		ORDER BY a.IdLeadType ASC

	IF @Type = 2 -----Broker
		SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName
			,a.IdAccountGroup
			,a.IdAccount
		FROM dbo.Cache_ParentAccounts a
		LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
			AND a.IdAccount = c.IdAccount
		WHERE a.IdWebsite = 258
			AND EXISTS (
				SELECT *
				FROM Cache_Agent
				WHERE IdAccountGroup = a.IdAccountGroup
					AND IdAccount = a.IdAccount
				)

	IF @Type = 3 -----Status
		SELECT IdContactStatus
			,[Name]
		FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
		WHERE IdContactStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				)
			AND IdWebsite = 0
		ORDER BY CASE IdContactStatus
				WHEN 30
					THEN 40
				WHEN 40
					THEN 30
				ELSE IdContactStatus
				END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadReferral_Sources_Brokers_Statuses
	TO [crm]