SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_GetPackageUploadPdfs') IS NOT NULL
	DROP PROCEDURE usp_PMP_GetPackageUploadPdfs
GO

CREATE PROCEDURE [dbo].[usp_PMP_GetPackageUploadPdfs]
@IdTask INT,
@IdAppUserContext INT

AS
BEGIN

SET NOCOUNT ON;

	BEGIN TRY

	DECLARE @IdRecordType INT,
	@IdAppUser INT

	SELECT @IdRecordType=RecordType,
		@IdAppUser = IdAppUser 
	FROM AppUser_Contexts 
	where IdAppUserContext=@IdAppUserContext

		-- Return error if you are not the valid user
		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTask = @IdTask AND  (CreatedBy=@IdAppUser OR Assignee=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1 OR (Reporter=@IdAppUser AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1)) )
			RAISERROR ('You don''t have access to this task', 16, 1);

			SELECT PA.IdAttachment,PA.FileUrl, PA.FileName, PA.PreviewImageUrl
			FROM Project_Tasks PT
				INNER JOIN Project_Submissions PS
					ON PT.IdTask=PS.IdTask AND ISNULL(PS.Active,1)=1
				INNER JOIN Project_Attachments PA
					ON PS.IdSubmission=PA.IdSubmission AND ISNULL(PA.Active,1)=1 AND RIGHT(PA.FileUrl,4)='.pdf'
			WHERE PT.IdTask=@IdTask

		END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select 1 as Result ;
    END CATCH

END

GO

GRANT EXEC
	ON [dbo].usp_PMP_GetPackageUploadPdfs
	TO [crm]