DECLARE @IdTransition_Cancel INT
	,@IdStatus_Approve INT
	,@IdWorkFlow_DE INT
	,@IdWorkflowTransition INT

SELECT @IdWorkFlow_DE = IdWorkflow
FROM Project_Workflows
WHERE [Name] = 'DE - Approval Queue - Print Document'

SELECT @IdStatus_Approve = IdStatus
FROM Project_TaskStatuses
WHERE [Name] = 'Ready for Review'

SELECT @IdTransition_Cancel = IdTransition
FROM Project_TransitionTypes
WHERE [Name] = 'Cancel'

SELECT @IdWorkflowTransition = IdWorkflowTransition
FROM Project_WorkflowTransitions
WHERE IdWorkflow = @IdWorkFlow_DE
	AND IdStatus = @IdStatus_Approve
	AND IdTransition = @IdTransition_Cancel

DELETE
FROM Project_WorkflowTransitionsUserAccess
WHERE IdWorkflowTransition = @IdWorkflowTransition

DELETE
FROM Project_WorkflowTransitions
WHERE IdWorkflowTransition = @IdWorkflowTransition
GO