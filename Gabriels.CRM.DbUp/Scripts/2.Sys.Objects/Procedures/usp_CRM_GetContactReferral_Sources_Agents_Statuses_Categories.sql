SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactReferral_Sources_Agents_Statuses_Categories') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactReferral_Sources_Agents_Statuses_Categories
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactReferral_Sources_Agents_Statuses_Categories] @Type INT AS

BEGIN
	SET NOCOUNT ON;

	IF @Type = 1 -----Lead Source
		SELECT IdSource
			,Name
		FROM dbo.Lead_Referralsources

	IF @Type = 2 -----Broker
		SELECT Idagent
			,AgentNameFirst + ' ' + AgentNameLast AS Name
		FROM Cache_Agent
		WHERE IdWebsite = 258

	--SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName, a.IdAccountGroup,a.IdAccount
	--FROM dbo.Cache_ParentAccounts a
	--LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c 
	--	ON a.IdAccountGroup = c.IdAccountGroup and a.IdAccount = c.IdAccount
	--WHERE a.IdWebsite=258 AND EXISTS (Select * from Cache_Agent where IdAccountGroup = a.IdAccountGroup and IdAccount = a.IdAccount)
	IF @Type = 3 -----Status
		SELECT IdStatus AS IdContactStatus
			,Name
		FROM dbo.Lead_ReferralStatuses

	IF @Type = 4 -----Lead Category
		SELECT IdCategory
			,Name
		FROM dbo.Lead_ReferralCategory
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactReferral_Sources_Agents_Statuses_Categories
	TO [crm]