SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveWorkflowShareOption] @IdAppUserContext INT
	,@IdWorkflow INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@WorkflowShare ShareTVP READONLY
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL

	SELECT @IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdAgent
			END
	FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppUserContext

	EXEC [usp_CRM_AddEditWorkflowShare] @IdAppUserContext = @IdAppUserContext
		,@IdWorkflow = @IdWorkflow
		,@WorkflowShare = @WorkflowShare

	IF EXISTS (
			SELECT 1
			FROM dbo.DripMarketingWorkflow
			WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		UPDATE dbo.DripMarketingWorkflow
		SET IsShared = @IsShared
		WHERE IdDripMarketingWorkflow = @IdWorkflow

		DELETE
		FROM [Workflow_Users]
		WHERE [IdWorkflow] = @IdWorkflow

		IF @IsShared = 0
			INSERT INTO [Workflow_Users] (
				[IdWorkflow]
				,IdAppUser
				)
			SELECT @IdWorkflow
				,Value
			FROM @IdAppUsers
			WHERE Value IS NOT NULL

		SELECT 1 AS Result
	END
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveWorkflowShareOption
	TO [crm]