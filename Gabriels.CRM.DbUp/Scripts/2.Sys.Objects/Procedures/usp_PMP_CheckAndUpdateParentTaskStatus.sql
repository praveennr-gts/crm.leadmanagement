SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_CheckAndUpdateParentTaskStatus') IS NOT NULL
    DROP PROCEDURE usp_PMP_CheckAndUpdateParentTaskStatus
GO

CREATE PROCEDURE [dbo].[usp_PMP_CheckAndUpdateParentTaskStatus]
	@IdAppUserContext INT,
	@IdTask INT 
 AS
 BEGIN

	 SET NOCOUNT ON;

	 BEGIN TRY

	 DECLARE @CreatedBy INT,
			@RecordType INT,
			@ExistingStatus INT,
			@IdParentTask INT,
			@IdStatusParentTask INT,
			@Reporter INT,
			@IdAppUser INT

		SELECT 
			@CreatedBy = CreatedBy,
			@ExistingStatus = IdStatus,
			@IdParentTask = IdParentTask,
			@Reporter = Reporter			
		FROM dbo.Project_Tasks
		WHERE IdTask = @IdTask

		SELECT 
			@RecordType = RecordType,
			@IdAppUser = IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts 
		WHERE IdAppUserContext = @IdAppUserContext

		-- Checking whether the User is the Creator of the Task or the admin
		IF @IdAppUser <> @CreatedBy AND @RecordType<3 AND @IdAppUser<>@Reporter
			RAISERROR ('You cannot update this task.', 16, 1);

		SELECT 
			@IdStatusParentTask = IdStatus 
		FROM Project_Tasks
		WHERE IdTask = @IdParentTask

		IF @IdStatusParentTask = 10
		BEGIN
			IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdParentTask = @IdParentTask AND IdStatus NOT IN(6,9,12))
				EXEC [usp_Project_TransitionTask]
					@IdTask = @IdParentTask,
					@IdTransition = 33,
					@IdAppUserContext = @IdAppUserContext
		END

		SELECT 0 AS Result ;

		END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		SELECT 1 AS Result ;
    ENd CATCH
    
END

GO

GRANT EXEC 
	ON [dbo].usp_PMP_CheckAndUpdateParentTaskStatus 
	TO [crm]
