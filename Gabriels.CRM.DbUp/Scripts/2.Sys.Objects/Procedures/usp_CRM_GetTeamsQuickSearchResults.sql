SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTeamsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTeamsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTeamsQuickSearchResults] 
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) t.NAME AS Title
		,'' AS Subtitle
		,t.IdTeam AS Id
	FROM Team t WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND t.NAME LIKE '%' + @SearchTerm + '%'
		AND Active = 'Y'
		AND 1 = CASE 
			WHEN ISNULL(@IdAgent, '') = ''
				THEN 1
			WHEN EXISTS (
					SELECT TOP 1 1
					FROM TeamAgentAssociation WITH (NOLOCK)
					WHERE IdAgent = @IdAgent
						AND IdTeam = t.IdTeam
					)
				THEN 1
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTeamsQuickSearchResults
	TO [crm]