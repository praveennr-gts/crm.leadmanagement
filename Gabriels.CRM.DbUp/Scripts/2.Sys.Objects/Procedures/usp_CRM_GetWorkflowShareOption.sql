SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetWorkflowShareOption] @IdAppUserContext INT
	,@IdWorkflow INT
AS
BEGIN
	DECLARE @IsShared BIT

	SELECT @IsShared = IsShared
	FROM DripMarketingWorkflow
	WHERE IdDripMarketingWorkflow = @IdWorkflow

	IF @IsShared = 1
		SELECT 0 AS ShareType
	ELSE IF @IsShared = 0
		AND EXISTS (
			SELECT TOP 1 1
			FROM Workflow_Users WITH (NOLOCK)
			WHERE IdWorkflow = @IdWorkflow
			)
		SELECT 2 AS ShareType
	ELSE
		SELECT 1 AS ShareType

	SELECT a.IdAppUser
		,FirstName + ' ' + LastName AS NAME
		,b.IdAgent As 'IdAgent'
	FROM Workflow_Users a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdWorkflow = @IdWorkflow
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetWorkflowShareOption
	TO [crm]