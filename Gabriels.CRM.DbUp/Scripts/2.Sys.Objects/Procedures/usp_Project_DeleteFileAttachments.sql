SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_DeleteFileAttachments') IS NOT NULL
BEGIN
	DROP PROCEDURE [dbo].[usp_Project_DeleteFileAttachments]
END
GO

CREATE PROCEDURE [dbo].[usp_Project_DeleteFileAttachments] @IdTask INT
	,@IdSubmission INT = NULL
	,@IdAttachments VARCHAR(200) = NULL
	,@DeleteType INT
	,------1-Task, 2-Submission, 3-File
	@IdAppUserContext INT
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @CreatedBy INT = 0
			,@TaskCreatedBy INT = 0
			,@FileSubmissionBy INT = 0
			,@IdAppUser INT

		CREATE TABLE #Submission (IdSubmission INT)

		DECLARE @Query1 NVARCHAR(MAX)

		SELECT @IdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		SET @Query1 = 'SELECT IdSubmission from Project_Attachments WHERE IdAttachment in(' + convert(VARCHAR, @IdAttachments) + ')'

		INSERT INTO #Submission
		EXEC sp_executesql @Query1

		SELECT @FileSubmissionBy = CreatedBy
		FROM Project_Submissions
		WHERE IdSubmission IN (
				SELECT IdSubmission
				FROM #Submission
				)

		SELECT @CreatedBy = ISNULL(CreatedBy, '')
		FROM dbo.Project_Submissions
		WHERE IdSubmission = @IdSubmission

		SELECT @TaskCreatedBy = ISNULL(CreatedBy, '')
		FROM dbo.Project_Tasks
		WHERE IdTask = @IdTask

		-- Checking whether the User is the Creator of the submission or the admin
		IF (@IdAppUser <> @CreatedBy)
			AND (@TaskCreatedBy <> @IdAppUser)
			AND (@FileSubmissionBy <> @IdAppUser)
			AND dbo.udf_IsUserAuthorized(@IdAppUser, 'delete-project-submission') = 0
			RAISERROR (
					'You cannot delete the File.'
					,16
					,1
					);

		IF @DeleteType = 1
		BEGIN
			UPDATE Project_Attachments
			SET Active = 0
			WHERE IdTask = @IdTask

			UPDATE Project_Submissions
			SET Active = 0
			WHERE IdSubmission IN (
					SELECT IdSubmission
					FROM Project_Submissions
					WHERE IdTask = @IdTask
						AND ISNULL(Comments, '') = ''
						AND Active = 1
					)
		END
		ELSE IF @DeleteType = 2
		BEGIN
			UPDATE Project_Attachments
			SET Active = 0
			WHERE IdTask = @IdTask
				AND IdSubmission = @IdSubmission

			UPDATE Project_Submissions
			SET Active = 0
			WHERE IdTask = @IdTask
				AND IdSubmission = @IdSubmission
				AND ISNULL(Comments, '') = ''
		END
		ELSE IF @DeleteType = 3
		BEGIN
			DECLARE @Query NVARCHAR(MAX)

			SET @Query = 'Update Project_Attachments SET Active=0 WHERE IdTask=' + convert(VARCHAR, @IdTask) + ' AND IdAttachment IN(' + convert(VARCHAR, @IdAttachments) + ')'

			EXEC sp_executesql @Query

			DECLARE @TempIdSubmission INT

			SELECT @TempIdSubmission = IdSubmission
			FROM #Submission

			IF NOT EXISTS (
					SELECT 1
					FROM Project_Attachments
					WHERE IdSubmission = @TempIdSubmission
						AND Active = 1
					)
				UPDATE Project_Submissions
				SET Active = 0
				WHERE IdSubmission = @TempIdSubmission
					AND ISNULL(Comments, '') = ''
		END

		SELECT 0 AS Result;
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		SELECT 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].[usp_Project_DeleteFileAttachments]
	TO [crm]