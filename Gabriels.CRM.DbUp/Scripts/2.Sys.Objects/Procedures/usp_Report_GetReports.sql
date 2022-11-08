SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetReports] @IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@IdAppUserContext VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdAccountPrimary INT
		,@IdWebsite INT
		,@IdRole INT
		,@RoleName VARCHAR(255)

	IF @IdAppUserContext IS NOT NULL
		SELECT @IdAccountGroup = c.IdAccountGroup
			,@IdAccount = c.IdAccount
			,@IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdAgent
				ELSE NULL
				END
			,@IdRole = a.IdRole
			,@RoleName = a.RoleName
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
		INNER JOIN dbo.vw_AppUser_AppUserContexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE c.IdAppUserContext = @IdAppUserContext

	SELECT @IdAccountPrimary = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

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
		SELECT R.IdReport
			,R.ReportName
			,R.ReportGroupName
			,R.IdAccountGroup
			,R.IdAccount
			,R.StoredProcedureName
			,R.StoredProcedureParams
			,R.AutoPopulate
			,R.IsDisplay
			,R.IsPrint
			,R.IsSendNotification
		FROM dbo.Report_Configuration R WITH (NOLOCK)
		INNER JOIN Configuration_Report_Role C WITH (NOLOCK) ON C.IdReport = R.IdReport
		WHERE C.IdRole = @IdRole
		ORDER BY ReportGroupName
			,ReportName
	END
	ELSE
	BEGIN
		SELECT R.IdReport
			,R.ReportName
			,R.ReportGroupName
			,R.IdAccountGroup
			,R.IdAccount
			,R.StoredProcedureName
			,R.StoredProcedureParams
			,R.AutoPopulate
			,R.IsDisplay
			,R.IsPrint
			,R.IsSendNotification
		FROM dbo.Report_Configuration R WITH (NOLOCK)
		LEFT JOIN Configuration_DefaultReports C WITH (NOLOCK) ON C.IdWebsite = @IdWebsite
			AND C.IdReport = R.IdReport
			AND C.HideReport = 1
		LEFT JOIN Configuration_Report_Role CR WITH (NOLOCK) ON R.IdReport = CR.IdReport
		WHERE (
				IdAccountGroup = @IdAccountGroup
				OR IdAccountGroup = 0
				)
			AND (
				Idaccount = @IdAccountPrimary
				OR IdAccount = 0
				)
			AND AllowAgentAccess = CASE 
				WHEN ISNULL(@IdAgent, '') <> ''
					THEN 'Y'
				ELSE AllowAgentAccess
				END
			AND Active = 'Y'
			AND C.IdReport IS NULL
			AND CR.IdReport IS NULL
			AND 1 = CASE 
				WHEN (
						R.ReportName = 'Property Website Report'
						AND @RoleName = 'Clearing Center Manager'
						)
					THEN 0
				ELSE 1
				END
		ORDER BY ReportGroupName
			,ReportName
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_Report_GetReports]
	TO [crm]