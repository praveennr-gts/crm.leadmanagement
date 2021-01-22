SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Project_GetTaskTransition] @IdTask INT
	,@IdAppUserContext INT
	,@View VARCHAR(10) = 'full'
AS
BEGIN
	-- get the assignee and reporter for this task
	DECLARE @IdAssignee INT
		,@IdReporter INT
		,@Permission NVARCHAR(100) = 'pmp-task-admin'
		,@IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAssignee = Assignee
		,@IdReporter = Reporter
	FROM Project_Tasks
	WHERE IdTask = @IdTask

	SELECT @Permission = CASE 
			WHEN IdDocumentType = 2
				THEN 'aq-email-task-admin'
			ELSE 'aq-print-task-admin'
			END
	FROM ApprovalQueue_Tasks WITH (NOLOCK)
	WHERE IdTask = @IdTask

	-- store the roles of the current user
	DECLARE @UserRoles TABLE (IdUserRole INT)

	-- assignee
	IF @IdAppUser = @IdAssignee
		INSERT INTO @UserRoles
		VALUES (1)

	-- reporter
	IF @IdAppUser = @IdReporter
		INSERT INTO @UserRoles
		VALUES (2)

	-- admin
	IF (dbo.udf_IsUserAuthorized(@IdAppUser, @Permission) = 1)
		INSERT INTO @UserRoles
		VALUES (3)

	SELECT PTRT.IdTransition
		,PTRT.Name
		,PTRT.Action
		,PTRT.MetaInformation
		,MAX(PWT.TransitionOrder) AS TransitionOrder
		,PWT.STATIC
	FROM Project_Tasks PT WITH (NOLOCK)
	-- determine task type to determine the workflow to apply
	INNER JOIN Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
	-- get the workflow transitions
	INNER JOIN Project_WorkflowTransitions PWT WITH (NOLOCK) ON PTT.IdWorkFlow = PWT.IdWorkflow
	-- get the details for each transition 
	INNER JOIN Project_TransitionTypes PTRT WITH (NOLOCK) ON PWT.IdTransition = PTRT.IdTransition
	-- and the required permissions for each transition
	LEFT JOIN Project_WorkflowTransitionsUserAccess PWTU WITH (NOLOCK) ON PWT.IdWorkflowTransition = PWTU.IdWorkflowTransition
	WHERE 1 = 1
		AND PT.IdTask = @IdTask
		-- return transitions only for the current status, or transitions that are static
		AND (
			PWT.IdStatus = PT.IdStatus
			OR PWT.STATIC = 1
			)
		-- filter out transitions based on view type
		AND (
			LOWER(@View) = 'full'
			OR ISNULL(PWT.DisplayAsShortcut, 0) = 1
			)
		-- filter out transitions that the current user doesn't have access to
		AND EXISTS (
			SELECT 1
			FROM @UserRoles
			WHERE ISNULL(PWTU.IdUserRole, 1) = IdUserRole
				OR ISNULL(PWTU.IdUserRole, 3) = IdUserRole
			)
	-- remove duplicate transitions (a user can have multiple roles at once, but we want transitions to be returned once)
	GROUP BY PTRT.IdTransition
		,PTRT.Name
		,PTRT.Action
		,PTRT.MetaInformation
		,PWT.STATIC
	-- order returned transitions based on the transition order
	ORDER BY MAX(PWT.TransitionOrder)
END
GO

GRANT EXEC
	ON usp_Project_GetTaskTransition
	TO crm