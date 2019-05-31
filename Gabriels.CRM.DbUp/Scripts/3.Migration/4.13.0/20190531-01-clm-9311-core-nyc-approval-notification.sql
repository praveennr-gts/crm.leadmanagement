IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AQApprovers
		WHERE IdWebSite = 526
		)
	INSERT INTO Configuration_AQApprovers (
		IdWebSite
		,IdAppUser
		)
	SELECT 526
		,8404
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AQApprovers
		WHERE IdWebSite = 562
		)
	INSERT INTO Configuration_AQApprovers (
		IdWebSite
		,IdAppUser
		)
	SELECT 562
		,8414
GO

IF NOT EXISTS (
		SELECT 1
		FROM Project_Workflows
		WHERE NAME = 'CORE NYC Approval Queue - Eblast'
		)
	INSERT INTO Project_Workflows
	SELECT 'CORE NYC Approval Queue - Eblast'
GO

INSERT INTO Project_WorkflowTransitions
SELECT 17
	,a.IdStatus
	,a.IdTransition
	,a.IdStatusDestination
	,a.TransitionOrder
	,a.DefaultRole
	,a.DefaultAssignee
	,a.STATIC
	,a.DisplayAsShortcut
	,a.PostTransitionEmailId
	,a.PreTransitionEmailId
	,a.PreTransitionSMSId
	,a.PostTransitionSMSId
FROM Project_WorkflowTransitions a
LEFT JOIN (
	SELECT IdWorkflow
		,IdStatus
		,IdTransition
		,IdStatusDestination
		,TransitionOrder
		,DefaultRole
		,DefaultAssignee
		,STATIC
		,DisplayAsShortcut
		,PostTransitionEmailId
		,PreTransitionEmailId
		,PreTransitionSMSId
		,PostTransitionSMSId
	FROM Project_WorkflowTransitions
	WHERE IdWorkflow = 17
	) b ON isnull(a.idstatus, '') = isnull(b.IdStatus, '')
	AND a.IdTransition = b.IdTransition
	AND a.IdStatusDestination = b.IdStatusDestination
WHERE a.IdWorkflow = 16
	AND b.IdWorkflow IS NULL
GO

IF NOT EXISTS (
		SELECT 1
		FROM Project_TaskTypes
		WHERE IdWebsite = 562
			AND NAME = 'CORE NYC Approval Queue - Eblast'
		)
	INSERT INTO Project_TaskTypes (
		IdProjectTaskType
		,NAME
		,IdTaskTypeGroup
		,IdWorkFlow
		,IdWebsite
		,ClosedStatusId
		,DefaultAssignee
		)
	SELECT 17
		,'CORE NYC Approval Queue - Eblast'
		,4
		,17
		,562
		,6
		,NULL
GO

IF NOT EXISTS (
		SELECT 1
		FROM Project_Config
		WHERE IdWebsite = 562
		)
	INSERT INTO Project_Config
	SELECT 562
		,'Core'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'aq-approval-email'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebSite = 562
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enableApprovalQueue', 'true')
WHERE IdAccountGroup = 562