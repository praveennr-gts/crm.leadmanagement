SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAEProjectDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAEProjectDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAEProjectDetailsQuickSearchResults] @IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdAppuser INT

	SET @IdAppuser  = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)	

	SELECT 
		@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END		
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppuserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) T.Title AS Title
		,ISNULL(pt.NAME, '') AS Subtitle
		,t.IdTask AS Id
	FROM Project_Tasks t WITH (NOLOCK)
	INNER JOIN Project_TaskTypes pt WITH (NOLOCK) ON t.IdTaskType = pt.IdProjectTaskType
	WHERE (T.CreatedBy = @IdAppUser
			OR T.Assignee = @IdAppUser
			OR ',' + ISNULL(T.Watchers, '') + ',' LIKE '%,' + CAST(@IdAppUser AS VARCHAR(10)) + ',%')
		AND T.Active = 1
		AND T.IdWebsite = @IdWebsite
		AND (
			t.Title LIKE '%' + @SearchTerm + '%'
			OR pt.NAME LIKE '%' + @SearchTerm + '%'
			)
		AND t.IdTaskType = 1
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAEProjectDetailsQuickSearchResults
	TO [crm]