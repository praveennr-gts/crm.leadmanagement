SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetWorkflowDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetWorkflowDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetWorkflowDetailsQuickSearchResults]
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) a.NAME AS Title
		,a.Description AS Subtitle
		,a.IdDripMarketingWorkflow AS Id
	FROM DripMarketingWorkflow a WITH (NOLOCK)
	WHERE (
			(
				(
					IdAccount = @IdAccount
					OR IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAgent = ISNULL(@IdAgent,IdAgent)
					OR IdAgent = ''
					)
				)
			OR (
				IdAccount = 0
				AND IdAccountGroup = 0
				)
			)
		AND a.[Status] in(10,20)
		AND (
			a.NAME LIKE '%' + @SearchTerm + '%'
			OR a.Description LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetWorkflowDetailsQuickSearchResults
	TO [crm]