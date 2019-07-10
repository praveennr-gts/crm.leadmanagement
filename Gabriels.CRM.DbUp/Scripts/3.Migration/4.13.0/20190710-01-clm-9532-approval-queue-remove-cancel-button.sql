DECLARE @IdTransition_Cancel INT
	,@IdStatus_Approve INT
	,@IdWorkFlow_DE_Print INT
	,@IdWorkFlow_DE_Email INT
	,@IdWorkflowTransition_Print INT
	,@IdWorkflowTransition_Email INT

SELECT @IdWorkFlow_DE_Print = IdWorkflow
FROM Project_Workflows
WHERE [Name] = 'DE - Approval Queue - Print Document'

SELECT @IdStatus_Approve = IdStatus
FROM Project_TaskStatuses
WHERE [Name] = 'Ready for Review'

SELECT @IdTransition_Cancel = IdTransition
FROM Project_TransitionTypes
WHERE [Name] = 'Cancel'

SELECT @IdWorkflowTransition_Print = IdWorkflowTransition
FROM Project_WorkflowTransitions
WHERE IdWorkflow = @IdWorkFlow_DE_Print
	AND IdStatus = @IdStatus_Approve
	AND IdTransition = @IdTransition_Cancel

DELETE
FROM Project_WorkflowTransitionsUserAccess
WHERE IdWorkflowTransition = @IdWorkflowTransition_Print

DELETE
FROM Project_WorkflowTransitions
WHERE IdWorkflowTransition = @IdWorkflowTransition_Print

SELECT @IdWorkFlow_DE_Email = IdWorkflow
FROM Project_Workflows
WHERE [Name] = 'DE - Approval Queue - Eblast'

SELECT @IdWorkflowTransition_Email = IdWorkflowTransition
FROM Project_WorkflowTransitions
WHERE IdWorkflow = @IdWorkFlow_DE_Email
	AND IdStatus = @IdStatus_Approve
	AND IdTransition = @IdTransition_Cancel

DELETE
FROM Project_WorkflowTransitionsUserAccess
WHERE IdWorkflowTransition = @IdWorkflowTransition_Email

DELETE
FROM Project_WorkflowTransitions
WHERE IdWorkflowTransition = @IdWorkflowTransition_Email
GO