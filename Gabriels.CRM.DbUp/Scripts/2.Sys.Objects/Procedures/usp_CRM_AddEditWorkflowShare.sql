SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AddEditWorkflowShare] @IdAppUserContext INT
	,@IdWorkflow INT
	,@WorkflowShare ShareTVP READONLY
AS
BEGIN
	DELETE
	FROM WorkflowShare
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdWorkflow = @IdWorkflow

	IF EXISTS (
			SELECT TOP 1 1
			FROM @WorkflowShare
			)
	BEGIN
		INSERT INTO WorkflowShare (
			IdAppUserContext
			,[IdWorkflow]
			,IdRegion
			,IdAccount
			,IdRole
			)
		SELECT @IdAppUserContext
			,@IdWorkflow
			,CASE 
				WHEN IdRegion = 0
					THEN NULL
				ELSE IdRegion
				END
			,CASE 
				WHEN IdAccount = 0
					THEN NULL
				ELSE IdAccount
				END
			,CASE 
				WHEN IdRole = 0
					THEN NULL
				ELSE IdRole
				END
		FROM @WorkflowShare
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEditWorkflowShare
	TO [crm]