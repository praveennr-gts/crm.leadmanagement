SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_AssignForReview') IS NOT NULL
	DROP PROCEDURE usp_AQ_AssignForReview
GO

CREATE PROCEDURE [dbo].[usp_AQ_AssignForReview] @IdAppUserContext INT
	,@IdTask INT
	,@IdTransition INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAssignee INT
		,@IdDocumentType INT = NULL
		,@IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdDocumentType = CASE 
			WHEN PTT.[Name] LIKE '%Print Document%'
				THEN 1
			WHEN PTT.[Name] LIKE '%Eblast%'
				THEN 2
			END
	FROM Project_Tasks PT WITH (NOLOCK)
	INNER JOIN Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
	WHERE PT.IdTask = @IdTask

	EXEC @IdAssignee = [usp_AQ_GetApproverIdAppUser] @IdAppuser = @IdAppUser
		,@IdDocumentType = @IdDocumentType

	EXEC [usp_Project_TransitionTask] @IdTask = @IdTask
		,@IdTransition = @IdTransition
		,@IdAppUser = @IdAppUser
		,@IdAssignee = @IdAssignee
END
GO

GRANT EXEC
	ON [dbo].usp_AQ_AssignForReview
	TO [crm]