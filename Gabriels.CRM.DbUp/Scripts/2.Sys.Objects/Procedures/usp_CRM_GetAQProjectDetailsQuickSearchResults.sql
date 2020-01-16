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
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) T.Title AS Title
		,CASE 
				WHEN  ap.OrderTitle LIKE '%' + @SearchTerm + '%'
					THEN ap.OrderTitle
				WHEN ae.TemplateName LIKE '%' + @SearchTerm + '%'
					THEN ae.TemplateName
				ELSE ISNULL(pt.NAME, '')
				END AS Subtitle
		,t.IdTask AS Id
	FROM Project_Tasks t WITH (NOLOCK)
	INNER JOIN Project_TaskTypes pt WITH (NOLOCK) ON t.IdTaskType = pt.IdProjectTaskType
	LEFT JOIN ApprovalQueue_Tasks_PrintDocumentDetails ap WITH (NOLOCK) ON t.IdTask = ap.IdTask
	LEFT JOIN ApprovalQueue_Tasks_EmailDetails ae WITH (NOLOCK) ON t.IdTask = ae.IdTask
	WHERE (
			T.CreatedBy = @IdAppUser
			OR T.Assignee = @IdAppUser
			OR ',' + ISNULL(T.Watchers, '') + ',' LIKE '%,' + CAST(@IdAppUser AS VARCHAR(10)) + ',%'
			)
		AND T.Active = 1
		AND T.IdWebsite = @IdWebsite
		AND (
			t.Title LIKE '%' + @SearchTerm + '%'
			OR pt.NAME LIKE '%' + @SearchTerm + '%'
			OR ap.OrderTitle LIKE '%' + @SearchTerm + '%'
			OR ae.TemplateName LIKE '%' + @SearchTerm + '%'
			)
		AND pt.[Name] LIKE '%Approval Queue%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAQProjectDetailsQuickSearchResults
	TO [crm]