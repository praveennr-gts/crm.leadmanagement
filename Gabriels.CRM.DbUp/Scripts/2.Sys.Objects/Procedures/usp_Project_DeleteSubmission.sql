SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_Project_DeleteSubmission]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_Project_DeleteSubmission]
END
GO 

CREATE PROCEDURE [dbo].[usp_Project_DeleteSubmission]
@IdSubmission INT,
@DeletedBy VARCHAR(500)

AS
BEGIN

	SET NOCOUNT ON;

	 BEGIN TRY

DECLARE @CreatedBy INT,
		@IdTask INT
		
SELECT @CreatedBy=CreatedBy,@IdTask=IdTask FROM dbo.Project_Submissions WHERE IdSubmission=@IdSubmission

-- Checking whether the User is the Creator of the submission or the admin
		IF(@DeletedBy <> @CreatedBy) AND dbo.udf_IsUserAuthorized(@DeletedBy, 'delete-project-submission') = 0
			RAISERROR ('You cannot delete the submission.', 16, 1);


UPDATE dbo.Project_Submissions
SET Active=0
WHERE IdSubmission=@IdSubmission
AND CreatedBy=@DeletedBy

UPDATE Project_Tasks SET DateUpdated=GETDATE()
WHERE IdTask=@IdTask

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

GRANT EXEC ON [dbo].[usp_Project_DeleteSubmission] TO [crm]