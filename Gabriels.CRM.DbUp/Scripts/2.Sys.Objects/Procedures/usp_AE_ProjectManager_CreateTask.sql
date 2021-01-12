SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER  PROCEDURE [dbo].[usp_AE_ProjectManager_CreateTask]
	@IdWebsite INT = 452, -- Default it to Kuper SIR as this is the only client using AE
	@IdParentTask INT = NULL,
	@IdAgent VARCHAR(50) = NULL,
	@IdListing VARCHAR(50) = NULL,
	@Title NVARCHAR(300),
	@Description NVARCHAR(MAX),
	@IdAppUserContext INT,
	@Assignee INT = NULL,
	@DueDate DATETIME = NULL,
	@IsAutoCreated BIT = 0, -- Flag used by the service that auto creates the task when an agent emails Marketing team.
	@Watchers VARCHAR(MAX) = NULL
AS
BEGIN
	
	SET NOCOUNT ON;

    BEGIN TRY

		DECLARE @CreatedBy INT

		SET @CreatedBy = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)
		
		-- If the parent task is itself a sub-task, return error
		IF(@IdParentTask IS NOT NULL)
		BEGIN
			IF EXISTS(SELECT 1 FROM AE_Tasks WHERE IdTask = @IdParentTask AND IdParentTask IS NOT NULL)
				RAISERROR ('You cannot create sub-task as the parent itself a sub-task!', 16, 1);
		END
		
		-- If the task is auto created, retrieve the IdAgent value
		IF(@IsAutoCreated = 1)
		BEGIN
			IF EXISTS(SELECT 1 FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)
				SELECT @IdAgent = IdAgent FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext
		END
		
		-- If the assignee is not specified, make it to default assignee from project config
		IF(@Assignee IS NULL) 
		BEGIN			
			SELECT @Assignee = DefaultAssignee FROM AE_Project_Config WHERE IdWebsite = @IdWebsite
		END
		
		--Automatically add reporter & assignee to Watcher List
		SELECT Value INTO #Watchers FROM
		(SELECT Value FROM dbo.Split(@Watchers ,',')
		 UNION 
		 SELECT @CreatedBy AS Value
		 UNION
		 SELECT @Assignee AS Value)X;
		 
		SET @Watchers ='';
		SELECT @Watchers = STUFF((SELECT ',' + CAST(Value AS VARCHAR(10)) FROM #Watchers FOR XML PATH('')), 1, 1, '')
		
		--Generate IdTaskRef vaue (eg.. KUPER-123)
		DECLARE @TaskCount INT = 0, @IdTaskRef VARCHAR(20);
		SELECT @TaskCount = COUNT(IdTask)+1 FROM AE_Tasks WHERE IdWebsite = @IdWebsite;
		
		SELECT @IdTaskRef = ReferenceKey + '-' + CAST(@TaskCount AS VARCHAR(10))
		FROM AE_Project_Config
		WHERE IdWebsite = @IdWebsite
		
		-- Create task
		INSERT INTO AE_Tasks
			(IdWebsite, IdParentTask, IdAgent, IdListing, Title, Description, Status, CreatedBy, UpdatedBy
			, Assignee, DueDate, IsAutoCreated, Watchers, IdTaskRef)
		SELECT
			IdWebsite		= @IdWebsite
			,IdParentTask	= @IdParentTask
			,IdAgent		= @IdAgent
			,IdListing		= @IdListing
			,Title			= @Title
			,Description	= @Description
			,Status			= 10 -- In Progress
			,CreatedBy		= @CreatedBy
			,UpdatedBy		= @CreatedBy
			,Assignee		= @Assignee
			,DueDate		= @DueDate
			,IsAutoCreated	= @IsAutoCreated
			,Watchers		= @Watchers
			,IdTaskRef		= @IdTaskRef
		
		DECLARE @IdTask INT;
		SET @IdTask = SCOPE_IDENTITY();
		
		--Least Tasked Staff Routing
		IF EXISTS(SELECT 1 FROM AE_StaffRouting_Config WHERE RoutingMode = 10 AND Active = 'Y')
		BEGIN
			DECLARE @Interval INT, @LeastTaskedStaff INT;
			SELECT @Interval = Interval FROM AE_StaffRouting_Config WHERE RoutingMode = 10;
			
			;WITH StaffList AS(				
				SELECT AP.IdAppUser, COUNT(T.IdTask) AS Cnt
				FROM vw_AppUser_AppUserContexts AP
					LEFT JOIN AE_Tasks T
					ON AP.IdAppUser = T.Assignee
				WHERE AP.IdAccount IN(SELECT IdAccount FROM Cache_ParentAccounts WHERE IdWebsite = @IdWebsite)
					AND RecordType>=3 and Active='Y'
					AND AP.IdAppUser <> (SELECT DefaultAssignee FROM AE_Project_Config WHERE IdWebsite = @IdWebsite)
					AND DefaultContext = 1
				GROUP BY AP.IdAppUser
			)
			
			SELECT TOP 1 @LeastTaskedStaff = IdAppUser FROM StaffList ORDER BY Cnt, IdAppUser;
			
			INSERT INTO AE_Process_StaffRouting(IdTask, Interval, LastActivated, VerificationCode, NotifiedStaffList, LatestNotifiedStaff, IdWebsite)
				VALUES(@IdTask, @Interval, GETDATE(), NEWID(), @LeastTaskedStaff, @LeastTaskedStaff, @IdWebsite);
			
			--Notification Queue for Staff Routing Confirmation
			INSERT AE_Queue_EmailNotification
				(IdNotificationType, IdTask, IdWebsite)
			VALUES(106, @IdTask, @IdWebsite)
		END
		
		
		--Notification Queue for Auto Confirmation receipt for Agent
		IF(ISNULL(@IdAgent,'') <> '')
			INSERT AE_Queue_EmailNotification
				(IdNotificationType, IdTask, IdWebsite)
			VALUES(100, @IdTask, @IdWebsite);
		
		--Notification Queue for Watchers
		INSERT AE_Queue_EmailNotification
			(IdNotificationType, IdTask, IdWebsite)
		VALUES(115, @IdTask, @IdWebsite);
		
		SELECT @IdTask AS Result ;
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select -1 as Result ;
    ENd CATCH
    
END
GO
GRANT EXEC ON dbo.usp_AE_ProjectManager_CreateTask 
TO CRM
GO