SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_AE_ProjectManager_GetAdminProjectsStats] @IdAppUserContext INT
	,@IdStatusOption INT = NULL
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50) = NULL

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdAgent
			END
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT b.FirstName + ' ' + B.LastName AS DisplayName
		,Count(*) AS DisplayValue
	FROM dbo.AE_Tasks a
	INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.Assignee = b.IdAppUser
		AND b.DefaultContext = 1
	WHERE IdAccountGroup = @IdAccountGroup
		AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
		AND RecordType <> 2
		AND a.STATUS = ISNULL(@IdStatusOption, a.STATUS)
		AND ISNULL(@IdAgent, '') = ''
	GROUP BY b.FirstName + ' ' + B.LastName
END
GO

GRANT EXEC
	ON [dbo].usp_AE_ProjectManager_GetAdminProjectsStats
	TO [crm]