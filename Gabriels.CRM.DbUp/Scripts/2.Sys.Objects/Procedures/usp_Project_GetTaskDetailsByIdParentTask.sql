SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetTaskDetailsByIdParentTask') IS NOT NULL
    DROP PROCEDURE usp_Project_GetTaskDetailsByIdParentTask
GO

CREATE PROCEDURE [dbo].[usp_Project_GetTaskDetailsByIdParentTask]
	@IdParentTask INT,
	@IdAppUserContext INT	
AS
BEGIN
	
	SET NOCOUNT ON;

	
	DECLARE @IdRecordType INT,
		@IdAccount INT,
		@IdAccountGroup INT,
		@IdWebsite INT,
		@IdClosedTaskStatus INT,
		@IdAppUser INT

	SELECT 
		@IdRecordType = RecordType,
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup,
		@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext


    BEGIN TRY
    
		-- Return error if no task found
		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdParentTask = @IdParentTask)
			RAISERROR ('No Task found!', 16, 1);

		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdParentTask = @IdParentTask AND (CreatedBy=@IdAppUser OR Assignee=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1))
			RAISERROR ('User dont'' have permission to view the task', 16, 1);
		-- Get Main Task Details
		SELECT
			T.IdTask
			,IdWebsite
			,IdParentTask
			,PTA.IdAgent
			,IdListing
			,T.Title
			,Description			
			,T.IdStatus
			,PTS.Name AS StatusName
			,T.DateCreated
			,T.DateUpdated
			,CreatedBy
			,LTRIM(RTRIM(ISNULL(AP1.FirstName,'')+' '+ISNULL(AP1.LastName,''))) AS CreatedBy_FullName
			,UpdatedBy
			,ISNULL(Assignee , 0) AS Assignee
			,LTRIM(RTRIM(ISNULL(AP2.FirstName,'')+' '+ISNULL(AP2.LastName,''))) AS Assignee_FullName
			,DueDate
			,IsAutoCreated
			,Watchers
			,IdTaskRef
			,ISNULL(RL.Title,'') as Address
			,T.Active
		FROM Project_Tasks T
			INNER JOIN AppUser AP1
				ON T.CreatedBy = AP1.IdAppUser
			LEFT JOIN AppUser AP2 -- Assignee could be empty during routing process
				ON T.Assignee = AP2.IdAppUser
			LEFT JOIN RecordLookup RL
				ON T.IdListing=RL.IdRecord
			LEFT JOIN Project_Tasks_AEDetails PTA
				ON T.IdTask=PTA.IdTask	
			LEFT JOIN Project_TaskStatuses PTS
				ON T.IdStatus = PTS.IdStatus
		WHERE T.IdParentTask = @IdParentTask
		
		
		
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		SELECT 1 AS Result;
    ENd CATCH
    
END

GO

GRANT EXEC ON [dbo].[usp_Project_GetTaskDetailsByIdParentTask] TO [crm]