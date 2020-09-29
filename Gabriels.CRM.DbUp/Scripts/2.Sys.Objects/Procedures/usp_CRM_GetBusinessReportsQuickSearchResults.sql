SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessReportsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessReportsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetBusinessReportsQuickSearchResults @IdAppUserContext INT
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
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) R.ReportName AS Title
		,'' AS Subtitle
		,R.IdReport AS Id
	FROM Report_Configuration r WITH (NOLOCK)
	WHERE (
			(
				IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					)
				)
			OR (
				IdAccountGroup = 0
				AND IdAccount = 0
				)
			)
		AND Active = 'Y'
		AND R.ReportName LIKE '%' + @SearchTerm + '%'
		AND 1 = CASE 
			WHEN ISNULL(@IdAgent, '') <> ''
				AND r.AllowAgentAccess = 'Y'
				THEN 1
			WHEN ISNULL(@IdAgent, '') = ''
				THEN 1
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBusinessReportsQuickSearchResults
	TO [crm]