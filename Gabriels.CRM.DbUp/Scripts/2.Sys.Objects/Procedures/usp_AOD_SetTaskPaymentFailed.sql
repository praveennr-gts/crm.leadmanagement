SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[usp_AOD_SetTaskPaymentFailed] 
	@IdAppUser INT,
	@IdTask INT
AS 
BEGIN

	SET NOCOUNT ON;

	-- Return error if you are not the valid user
	IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTask = @IdTask AND (CreatedBy = @IdAppUser OR Assignee = @IdAppUser OR InitialAssignee = @IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'aod-task-admin') = 1 OR (Reporter = @IdAppUser AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-aod-task') = 1)))
		RAISERROR ('You don''t have access to this task', 16, 1);

	-- update the task to status payment required, and assign to reporter
	UPDATE Project_Tasks 
		SET IdStatus = (SELECT IdStatus FROM Project_TaskStatuses WHERE Name='Payment Required'), 
			Assignee = Reporter
		WHERE IdTask = @IdTask

END





GO
