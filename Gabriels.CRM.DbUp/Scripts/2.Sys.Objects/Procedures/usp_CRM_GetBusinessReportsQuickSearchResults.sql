SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessReportsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessReportsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetBusinessReportsQuickSearchResults @IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdRole INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdRole = c.IdRole
	FROM AppUser a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN AppUser_Context_Roles c WITH (NOLOCK) ON b.IdAppUserContext = c.IdAppUserContext
	WHERE a.IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Report_Role
			WHERE IdRole = @IdRole
			)
	BEGIN
		SELECT TOP (@ResultCount) R.ReportName AS Title
			,'' AS Subtitle
			,R.IdReport AS Id
		FROM Report_Configuration R WITH (NOLOCK)
		INNER JOIN Configuration_Report_Role C WITH (NOLOCK) ON C.IdReport = R.IdReport
		WHERE C.IdRole = @IdRole
			AND R.ReportName LIKE '%' + @SearchTerm + '%'
	END
	ELSE
	BEGIN
		SELECT TOP (@ResultCount) R.ReportName AS Title
			,'' AS Subtitle
			,R.IdReport AS Id
		FROM Report_Configuration R WITH (NOLOCK)
		LEFT JOIN Configuration_DefaultReports C WITH (NOLOCK) ON C.IdWebsite = @IdWebsite
			AND C.IdReport = R.IdReport
			AND C.HideReport = 1
		LEFT JOIN Configuration_Report_Role CR WITH (NOLOCK) ON R.IdReport = CR.IdReport
		WHERE (
				IdAccountGroup = @IdAccountGroup
				OR IdAccountGroup = 0
				)
			AND (
				Idaccount = @IdAccount
				OR IdAccount = 0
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
			AND C.IdReport IS NULL
			AND CR.IdReport IS NULL
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBusinessReportsQuickSearchResults
	TO [crm]