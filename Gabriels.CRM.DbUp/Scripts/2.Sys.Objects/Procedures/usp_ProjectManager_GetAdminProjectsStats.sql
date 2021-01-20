SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_ProjectManager_GetAdminProjectsStats] @IdAppUserContext INT
	,@IdStatusOption INT = NULL
	,@IdTaskType VARCHAR(128) = NULL
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50) = NULL
		,@IdAppUser INT = NULL

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdAgent
			END
		,@IdAppUser = IdAppUser
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdAccountGroup = 10
		AND @IdAccount = 948
	BEGIN
		SELECT c.Name AS 'DisplayName'
			,count(*) AS 'DisplayValue'
		FROM dbo.Project_Tasks a WITH (NOLOCK)
		INNER JOIN Appuser b WITH (NOLOCK) ON a.Assignee = b.IdAppUser
		INNER JOIN Project_TaskStatuses c WITH (NOLOCK) ON a.IdStatus = c.IdStatus
		WHERE (
				a.Assignee = @IdAppUser
				OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-all-pmp-task-admin') = 1
				)
			AND 1 = CASE 
				WHEN a.IdStatus = 9
					AND DATEDIFF(mm, a.DateUpdated, getdate()) = 0
					THEN 1
				WHEN a.IdStatus <> 9
					THEN 1
				ELSE 0
				END
			AND (
				@IdTaskType IS NULL
				OR a.IdTaskType IN (
					SELECT [value]
					FROM fn_split(@IdTaskType, ',')
					)
				)
		GROUP BY c.Name
	END
	ELSE
		SELECT b.FirstName + ' ' + B.LastName AS DisplayName
			,Count(*) AS DisplayValue
		FROM dbo.Project_Tasks a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.Assignee = b.IdAppUser
			AND b.DefaultContext = 1
		WHERE IdAccountGroup = @IdAccountGroup
			AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
			AND RecordType <> 2
			AND a.IdStatus = ISNULL(@IdStatusOption, a.IdStatus)
			AND ISNULL(@IdAgent, '') = ''
			AND 1 = CASE 
				WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) = 948
					AND @IdAccountGroup = 10
					AND a.IdStatus <> 9
					THEN 0
				ELSE 1
				END
			AND (
				@IdTaskType IS NULL
				OR a.IdTaskType IN (
					SELECT [value]
					FROM fn_split(@IdTaskType, ',')
					)
				)
		GROUP BY b.FirstName + ' ' + B.LastName
END
GO

GRANT EXEC
	ON [dbo].[usp_ProjectManager_GetAdminProjectsStats]
	TO [crm]