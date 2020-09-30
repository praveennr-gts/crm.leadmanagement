SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetPMPProjectDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetPMPProjectDetailsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetPMPProjectDetailsQuickSearchResults @IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdAppUser INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) T.Title AS Title
		,ISNULL(pt.NAME, '') AS Subtitle
		,t.IdTask AS Id
	FROM Project_Tasks t WITH (NOLOCK)
	INNER JOIN Project_TaskTypes pt WITH (NOLOCK) ON t.IdTaskType = pt.IdProjectTaskType
	WHERE (
			T.CreatedBy = @IdAppUser
			OR T.Assignee = @IdAppUser
			OR ',' + ISNULL(T.Watchers, '') + ',' LIKE '%,' + CAST(@IdAppUser AS VARCHAR(10)) + ',%'
			OR (
				T.Reporter = @IdAppUser
				AND dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-pmp-task') = 1
				)
			OR dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-all-pmp-task-admin') = 1
			)
		AND T.Active = 1
		AND T.IdWebsite = @IdWebsite
		AND (
			t.Title LIKE '%' + @SearchTerm + '%'
			OR pt.NAME LIKE '%' + @SearchTerm + '%'
			OR t.IdTaskRef LIKE '%' + @SearchTerm + '%'
			)
		AND t.IdTaskType IN (2,3,4,5,6,7,8,9,10,11,12,13,14)
				
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPMPProjectDetailsQuickSearchResults
	TO [crm]