SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveTask] @IdAppUserContext INT
	,@Subject VARCHAR(500) = NULL
	,@Notes VARCHAR(MAX) = NULL
	,@IdContact INT = NULL
	,@DueDate DATETIME = NULL
	,@IdTaskPriority INT = NULL
	,@IdTaskStatus INT = NULL
	,@IdTask INT = NULL
	,@Action VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @TaskCompletedDate DATETIME = NULL
		,@CompletedStatus INT = NULL
		,@DeletedStatus INT = NULL

	SELECT @CompletedStatus = IdTaskStatus
	FROM Configuration_TaskStatus
	WHERE Name = 'Done'

	SELECT @DeletedStatus = IdTaskStatus
	FROM Configuration_TaskStatus
	WHERE Name = 'Delete'

	IF @IdTaskStatus = @CompletedStatus
	BEGIN
		SET @TaskCompletedDate = GETDATE()
	END

	IF @Action = 'add'
	BEGIN
		INSERT INTO Task (
			Subject
			,Notes
			,IdContact
			,IdAppUserContext
			,DueDate
			,IdTaskPriority
			,IdTaskStatus
			,TaskCreatedDate
			,TaskCompletedDate
			)
		SELECT @Subject
			,@Notes
			,@IdContact
			,@IdAppUserContext
			,@DueDate
			,@IdTaskPriority
			,@IdTaskStatus
			,GETDATE()
			,@TaskCompletedDate
	END

	IF @Action = 'edit'
	BEGIN
		UPDATE Task
		SET Subject = ISNULL(@Subject, Subject)
			,Notes = ISNULL(@Notes, Notes)
			,IdContact = ISNULL(@IdContact, IdContact)
			,DueDate = ISNULL(@DueDate, DueDate)
			,IdTaskPriority = ISNULL(@IdTaskPriority, IdTaskPriority)
			,IdTaskStatus = ISNULL(@IdTaskStatus, IdTaskStatus)
			,TaskCompletedDate = ISNULL(@TaskCompletedDate, TaskCompletedDate)
		WHERE IdTask = @IdTask
	END

	IF @Action = 'delete'
	BEGIN
		UPDATE Task
		SET IdTaskStatus = @DeletedStatus
		WHERE IdTask = @IdTask
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveTask
	TO [crm]