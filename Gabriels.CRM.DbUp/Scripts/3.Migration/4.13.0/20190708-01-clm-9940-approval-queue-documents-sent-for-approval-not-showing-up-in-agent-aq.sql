DECLARE @IdWorkFlow INT
	,@IdWorkFlow_DE INT
	,@WorkFlow_Name VARCHAR

IF DB_NAME() = 'CRM_DEV'
	SET @WorkFlow_Name = 'DE Approval Queue - Print Document'
ELSE
	SET @WorkFlow_Name = 'DE - Approval Queue - Print Document'

SELECT @IdWorkFlow = IdWorkFlow
FROM Project_Workflows
WHERE [Name] = 'CORE NYC Approval Queue - Print Document'

SELECT @IdWorkFlow_DE = IdWorkFlow
FROM Project_Workflows
WHERE [Name] = @WorkFlow_Name

INSERT INTO Project_WorkflowTransitions
SELECT @IdWorkFlow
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
	WHERE IdWorkflow = @IdWorkFlow
	) b ON isnull(a.idstatus, '') = isnull(b.IdStatus, '')
	AND a.IdTransition = b.IdTransition
	AND a.IdStatusDestination = b.IdStatusDestination
WHERE a.IdWorkflow = @IdWorkFlow_DE
	AND b.IdWorkflow IS NULL