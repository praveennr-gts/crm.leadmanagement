SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_Project_DeleteFileAttachments]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_Project_DeleteFileAttachments]
END
GO 

CREATE PROCEDURE [dbo].[usp_Project_DeleteFileAttachments]
@IdTask INT,
@IdSubmission INT=NULL,
@IdAttachments VARCHAR(200)=NULL,
@DeleteType INT,------1-Task, 2-Submission, 3-File
@IdAppUser INT

AS
BEGIN

SET NOCOUNT ON;

	 BEGIN TRY

	 
DECLARE @CreatedBy INT=0,
		@TaskCreatedBy INT=0,
		@FileSubmissionBy INT=0
		
		CREATE TABLE #Submission(IdSubmission INT)

		
Declare @Query1 NVARCHAR(MAX)

Set @Query1='SELECT IdSubmission from Project_Attachments WHERE IdAttachment in('+convert(varchar,@IdAttachments)+')'


Insert Into #Submission
exec sp_executesql @Query1

SELECT @FileSubmissionBy=CreatedBy FROM Project_Submissions where IdSubmission in(select IdSubmission from #Submission)


SELECT @CreatedBy=ISNULL(CreatedBy,'') FROM dbo.Project_Submissions WHERE IdSubmission=@IdSubmission

SELECT @TaskCreatedBy=ISNULL(CreatedBy,'') FROM dbo.Project_Tasks WHERE IdTask=@IdTask

		-- Checking whether the User is the Creator of the submission or the admin
		IF(@IdAppUser <> @CreatedBy) AND (@TaskCreatedBy<>@IdAppUser) AND (@FileSubmissionBy<>@IdAppUser) AND dbo.udf_IsUserAuthorized(@IdAppUser, 'delete-project-submission') = 0
			RAISERROR ('You cannot delete the File.', 16, 1);
		
IF @DeleteType=1
BEGIN
Update Project_Attachments SET Active=0 WHERE IdTask=@IdTask

Update  Project_Submissions set Active=0 WHERE IdSubmission IN(
SELECT IdSubmission 
FROM Project_Submissions WHERE  IdTask=@IdTask AND ISNULL(Comments,'')=''
AND Active=1)

END
ELSE 
IF @DeleteType=2
BEGIN

Update Project_Attachments SET Active=0 WHERE IdTask=@IdTask AND IdSubmission=@IdSubmission
Update Project_Submissions SET Active=0 WHERE IdTask=@IdTask AND IdSubmission=@IdSubmission AND ISNULL(Comments,'')=''

END

ELSE
IF @DeleteType=3
BEGIN

Declare @Query NVARCHAR(MAX)

Set @Query='Update Project_Attachments SET Active=0 WHERE IdTask='+convert(varchar,@IdTask)+' AND IdAttachment IN('+convert(varchar,@IdAttachments)+')'

exec sp_executesql @Query

DECLARE @TempIdSubmission INT

SELECT @TempIdSubmission=IdSubmission from #Submission

IF NOT EXISTS(SELECT 1 FROM Project_Attachments WHERE IdSubmission=@TempIdSubmission AND Active=1)
UPDATE  Project_Submissions set Active=0 WHERE IdSubmission=@TempIdSubmission AND ISNULL(Comments,'')=''


END

Select 0 as Result ;
    END TRY

BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select 1 as Result ;
    END CATCH
END

GO

GRANT EXEC ON [dbo].[usp_Project_DeleteFileAttachments] TO [crm]