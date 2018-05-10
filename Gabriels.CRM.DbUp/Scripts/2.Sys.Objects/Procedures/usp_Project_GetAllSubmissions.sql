SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetAllSubmissions') IS NOT NULL
    DROP PROCEDURE usp_Project_GetAllSubmissions
GO

CREATE PROCEDURE [dbo].[usp_Project_GetAllSubmissions]--- 1106,4269
	@IdTask INT,
	@IdAppUser INT,
	@ISFinal BIT=0	
AS
BEGIN
	
	SET NOCOUNT ON;

    BEGIN TRY
    
    DECLARE @IdRecordType INT
    
    SELECT @IdRecordType=RecordType FROM AppUser where IdAppUser=@IdAppUser
    
		-- Return error if no task found
		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTask = @IdTask)
			RAISERROR ('No Task found!', 16, 1);

			-- Return error if you are not the valid user
		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTask = @IdTask AND  (CreatedBy=@IdAppUser OR Assignee=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1 OR (Reporter=@IdAppUser AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1)))
			RAISERROR ('You don''t have access to this task', 16, 1);
		
		-- Get Submission Details
		;WITH Attachments AS(
			SELECT 
				IdTask
				,IdSubmission
				,STUFF( (SELECT ',' + ISNULL(FileUrl,'') FROM Project_Attachments WHERE IdTask = a.IdTask AND IdSubmission = a.IdSubmission FOR XML PATH ('')), 1, 1, '') AS AttachmentURL
				,STUFF( (SELECT ',' + ISNULL(PreviewImageUrl,'') FROM Project_Attachments WHERE IdTask = a.IdTask AND IdSubmission = a.IdSubmission FOR XML PATH ('')), 1, 1, '') AS PreviewImageUrl
				,STUFF( (SELECT ',' + ISNULL(FileName,'') FROM Project_Attachments WHERE IdTask = a.IdTask AND IdSubmission = a.IdSubmission FOR XML PATH ('')), 1, 1, '') AS AttachmentName
				,STUFF( (SELECT ',' + ISNULL(convert(varchar,IdAttachment),'') FROM Project_Attachments WHERE IdTask = a.IdTask AND IdSubmission = a.IdSubmission FOR XML PATH ('')), 1, 1, '') AS IdAttachments
				FROM Project_Attachments a WHERE IdTask = @IdTask AND Active=1
				GROUP BY IdTask,IdSubmission
		)
		SELECT
			S.IdSubmission
			,TS.Name AS [Status]
			,Comments
			,A.AttachmentUrl AS AttachmentUrl
			,A.PreviewImageUrl
			,S.DateUpdated
			,S.DateCreated
			,CreatedBy
			,LTRIM(RTRIM(ISNULL(AP.FirstName,'')+' '+ISNULL(AP.LastName,''))) AS CreatedBy_FullName			
			,ISNULL(S.IsEdited,'N') as 'IsEdited'
			,A.AttachmentName AS AttachmentName
			,A.IdAttachments
		FROM Project_Submissions S
			INNER JOIN Project_TaskStatuses TS
			ON S.IdStatus = TS.IdStatus
			LEFT JOIN Attachments A
			ON S.IdTask = A.IdTask
			AND S.IdSubmission = A.IdSubmission
			INNER JOIN AppUser AP
			ON S.CreatedBy = AP.IdAppUser			
		WHERE S.IdTask = @IdTask
		AND S.Active=1
		AND (ISNULL(S.IsFinal,0)=@ISFinal OR S.IsFinal=1);
		
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select 1 as Result ;
    ENd CATCH
    
END

GO

GRANT EXEC ON [dbo].[usp_Project_GetAllSubmissions] TO [crm]