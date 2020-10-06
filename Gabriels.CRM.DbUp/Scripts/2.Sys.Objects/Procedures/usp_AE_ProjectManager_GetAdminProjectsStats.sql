SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AE_ProjectManager_GetAdminProjectsStats') IS NOT NULL
	DROP PROCEDURE usp_AE_ProjectManager_GetAdminProjectsStats
GO

CREATE PROCEDURE [dbo].[usp_AE_ProjectManager_GetAdminProjectsStats] -- 874,10
	@IdAccount INT
	,@IdAccountGroup INT
	,@IdAgent VARCHAR(50) = NULL
	,@IdStatusOption INT = NULL
AS
BEGIN
	SELECT b.FirstName + ' ' + B.LastName AS DisplayName
		,Count(*) AS DisplayValue
	FROM dbo.AE_Tasks a
	INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.Assignee = b.IdAppUser AND b.DefaultContext = 1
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