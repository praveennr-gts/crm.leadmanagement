SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetTaskStatuses') IS NOT NULL
	DROP PROCEDURE usp_Project_GetTaskStatuses
GO

CREATE PROCEDURE [dbo].[usp_Project_GetTaskStatuses] @IdAppUser INT
	,@IdTaskType VARCHAR(128) = NULL -- comma separated lists  
AS
BEGIN
	SELECT IdStatus
		,Name
	FROM Project_TaskStatuses
	WHERE @IdTaskType IS NULL
		OR IdStatus IN (
			SELECT DISTINCT IdStatus
			FROM Project_Tasks WITH (NOLOCK)
			WHERE (
					Assignee = @IdAppUser
					OR Reporter = @IdAppUser
					OR CreatedBy = @IdAppUser
					OR InitialAssignee = @IdAppUser
					OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1
					)
				AND (
					@IdTaskType IS NULL
					OR IdTaskType IN (
						SELECT [value]
						FROM fn_split(@IdTaskType, ',')
						)
					)
			)
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_Project_GetTaskStatuses
	TO [crm]