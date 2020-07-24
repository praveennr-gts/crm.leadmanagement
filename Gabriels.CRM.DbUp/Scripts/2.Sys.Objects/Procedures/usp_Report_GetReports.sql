SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetReports') IS NOT NULL
	DROP PROCEDURE usp_Report_GetReports
GO

CREATE PROCEDURE [dbo].[usp_Report_GetReports] @IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@AuthenticationToken VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdAccountPrimary INT
		,@IdWebsite INT
		,@IdRole INT

	IF @AuthenticationToken IS NOT NULL
		SELECT @IdAccountGroup = d.IdAccountGroup
			,@IdAccount = d.IdAccount
			,@IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdRecord
				ELSE NULL
				END
			,@IdRole = a.IdRole
		FROM Roles a
				INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
				INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext AND c.IsDefault  = 1
				INNER JOIN AppUser d ON c.IdAppUser = d.IdAppUser
				WHERE d.AuthenticationToken = @AuthenticationToken
					

	SELECT @IdAccountPrimary = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

		

	IF EXISTS(Select Top 1 1 FROM Configuration_Report_Role WHERE IdRole=@IdRole)
	Begin


	SELECT R.IdReport
		,R.ReportName
		,R.ReportGroupName
		,R.IdAccountGroup
		,R.IdAccount
		,R.StoredProcedureName
		,R.StoredProcedureParams
		,R.AutoPopulate
	FROM dbo.Report_Configuration R WITH (NOLOCK)
	INNER  JOIN Configuration_Report_Role C WITH (NOLOCK) ON C.IdReport = R.IdReport
	WHERE C.IdRole=@IdRole
	ORDER BY ReportGroupName
		,ReportName
	END

	ELSE
	Begin

	SELECT R.IdReport
		,R.ReportName
		,R.ReportGroupName
		,R.IdAccountGroup
		,R.IdAccount
		,R.StoredProcedureName
		,R.StoredProcedureParams
		,R.AutoPopulate
	FROM dbo.Report_Configuration R WITH (NOLOCK)
	LEFT JOIN Configuration_DefaultReports C WITH (NOLOCK) ON C.IdWebsite = @IdWebsite
		AND C.IdReport = R.IdReport
		AND C.HideReport = 1
	LEFT JOIN Configuration_Report_Role CR WITH (NOLOCK) ON R.IdReport=CR.IdReport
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
	ORDER BY ReportGroupName
		,ReportName
END

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetReports
	TO [crm]