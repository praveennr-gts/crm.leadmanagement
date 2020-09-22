SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMassEmailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMassEmailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMassEmailsQuickSearchResults] 
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) c.NAME AS Title
		,ISNULL(qd.Subject, '') AS Subtitle
		,c.IdCampaign AS Id
	FROM Campaign c WITH (NOLOCK)
	INNER JOIN Queue_DripEmail qd WITH (NOLOCK) ON c.IdCampaign = qd.IdCampaign
	WHERE c.IdCampaignType = 1000
		AND c.Active = 'Y'
		AND (
			c.CreatedBy = @IdAgent
			OR @IdAgent IS NULL
			)
		AND (
			c.NAME LIKE '%' + @SearchTerm + '%'
			OR qd.Subject LIKE '%' + @SearchTerm + '%'
			)
		AND c.IdAccountGroup = @IdAccountGroup
		AND (
			c.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR c.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMassEmailsQuickSearchResults
	TO [crm]