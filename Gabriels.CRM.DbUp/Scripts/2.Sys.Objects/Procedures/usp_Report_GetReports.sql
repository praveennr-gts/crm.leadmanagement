SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetReports') IS NOT NULL
    DROP PROCEDURE usp_Report_GetReports
GO

CREATE PROCEDURE [dbo].[usp_Report_GetReports] --10,1486,'1486-4016858'
	@IdAccountGroup INT = NULL,
	@IdAccount INT = NULL,
	@IdAgent VARCHAR(50) = NULL,
	@AuthenticationToken VARCHAR(200) = NULL	
AS
BEGIN
	-- Transition to AuthenticationToken
	DECLARE @IdAppUser INT
	
	IF @AuthenticationToken IS NOT NULL
		SELECT @IdAccountGroup = IdAccountGroup,
			@IdAccount = IdAccount,
			@IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END,
			@IdAppUser = IdAppUser
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE AuthenticationToken = @AuthenticationToken
		
	SELECT
		IdReport, ReportName, ReportGroupName, IdAccountGroup, IdAccount, StoredProcedureName, StoredProcedureParams
	FROM dbo.Report_Configuration WITH (NOLOCK)
	WHERE (IdAccountGroup = @IdAccountGroup OR IdAccountGroup = 0)
		AND (idaccount = dbo.udf_CRM_GetPrimaryAccount(@Idaccountgroup,@IdAccount) OR IdAccount = 0)
		AND AllowAgentAccess = CASE WHEN ISNULL(@IdAgent, '') <> '' THEN 'Y' ELSE AllowAgentAccess END
		AND Active = 'Y'
		AND 1 = CASE WHEN(@IdAccountGroup = 546 AND IdReport = 1) THEN 0 ELSE 1 END
		AND 1 = CASE WHEN IdReport=103 AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-reports') = 1 THEN 0 ELSE 1 END
	ORDER BY ReportGroupName, ReportName
END 

GO

GRANT EXEC ON [dbo].[usp_Report_GetReports] TO [crm]