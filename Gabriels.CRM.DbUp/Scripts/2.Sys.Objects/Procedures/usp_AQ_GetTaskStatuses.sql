SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_GetTaskStatuses') IS NOT NULL
	DROP PROCEDURE usp_AQ_GetTaskStatuses
GO

CREATE PROCEDURE [dbo].[usp_AQ_GetTaskStatuses] @IdAppUser INT
	,@IdTaskType VARCHAR(128) = NULL -- comma separated lists  
AS
BEGIN	

	SELECT DISTINCT PTS.IdStatus
		,PTS.[Name]
	FROM Project_TaskStatuses PTS WITH (NOLOCK)
	INNER JOIN Project_Tasks PT WITH (NOLOCK) ON PTS.IdStatus = PT.IdStatus
	INNER JOIN Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
	WHERE (
			PT.Assignee = @IdAppUser
			OR PT.Reporter = @IdAppUser
			OR PT.CreatedBy = @IdAppUser
			OR PT.InitialAssignee = @IdAppUser
			OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-aq-task') = 1
			)
		AND PTT.[Name] LIKE '%Approval Queue%'
	ORDER BY PTS.[Name]
END
GO

GRANT EXEC
	ON [dbo].[usp_AQ_GetTaskStatuses]
	TO [crm]