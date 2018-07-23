SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAQProjectDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAQProjectDetailsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetAQProjectDetailsQuickSearchResults @IdAppUser INT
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
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) T.Title + '(' + ISNULL(pt.NAME, '') + ')' AS Title
		,'' AS Subtitle
		,t.IdTask AS Id
	FROM Project_Tasks t
	INNER JOIN Project_TaskTypes pt ON t.IdTaskType = pt.IdProjectTaskType
	WHERE (
			T.CreatedBy = @IdAppUser
			OR T.Assignee = @IdAppUser
			OR ',' + ISNULL(T.Watchers, '') + ',' LIKE '%,' + CAST(@IdAppUser AS VARCHAR(10)) + ',%'
			OR (
				T.Reporter = @IdAppUser
				AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1
				)
			OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-all-pmp-task-admin') = 1
			)
		AND T.Active = 1
		AND T.IdWebsite = @IdWebsite
		AND (
			t.Title LIKE '%' + @SearchTerm + '%'
			OR pt.NAME LIKE '%' + @SearchTerm + '%'
			)
		AND t.IdTaskType IN (
			15
			,16
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAQProjectDetailsQuickSearchResults
	TO [crm]