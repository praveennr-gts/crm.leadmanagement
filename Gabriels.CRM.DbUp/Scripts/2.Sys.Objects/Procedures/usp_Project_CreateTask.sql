SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_CreateTask') IS NOT NULL
	DROP PROCEDURE usp_Project_CreateTask
GO

CREATE PROCEDURE [dbo].[usp_Project_CreateTask] --NULL,'874-4027311','452-l-953-cfpcfn','Test 1',
	--'Test 1 Desctiption',269,NULL,'2017-08-06 04:00:57.890',0,NULL,1,'Test 1 Notes','Test 1 Address','2017-08-04 04:00:57.890',1
	@IdParentTask INT = NULL
	,@IdListing VARCHAR(500) = NULL
	,@Title NVARCHAR(300)
	,@Description NVARCHAR(MAX)
	,@CreatedBy INT
	,@Assignee INT = NULL
	,@DueDate DATETIME = NULL
	,@IsAutoCreated BIT = 0
	,-- Flag used by the service that auto creates the task when an agent emails Marketing team.
	@Watchers VARCHAR(MAX) = NULL
	,@Type INT
	,@Notes VARCHAR(MAX) = NULL
	,@Address NVARCHAR(500)
	,@StartDate DATETIME = NULL
	,@IdTaskType INT
	,@Reporter INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		-- if the parent task is itself a sub-task, return error (we support only 1 level of nesting)
		IF (@IdParentTask IS NOT NULL)
		BEGIN
			IF EXISTS (
					SELECT 1
					FROM Project_Tasks
					WHERE IdTask = @IdParentTask
						AND IdParentTask IS NOT NULL
					)
				RAISERROR (
						'You cannot create sub-task as the parent taks a sub-task itself!'
						,16
						,1
						);
		END

		DECLARE @IdWebsite INT
			,@IdAccountGroup INT
			,@IdAccount INT
			,@CreateStatusId INT
			,@IdTransition INT = 15
			,@CreatedByIdAppUser INT
			,@ReporterIdAppUser INT

		SELECT @CreatedByIdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @CreatedBy

		SELECT @ReporterIdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @Reporter

		SET @IdTaskType = CASE 
				WHEN ISNULL(@IdTaskType, '') = ''
					THEN 1
				ELSE @IdTaskType
				END
		SET @ReporterIdAppUser = ISNULL(@ReporterIdAppUser, @CreatedByIdAppUser)

		-- get idaccount and idaccountgroup based on user
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.AppUser_Contexts
		WHERE IdAppUserContext = @CreatedBy

		-- get idwebsite based on idaccount and idaccountgroup
		SELECT @IdWebsite = IdWebSite
		FROM dbo.Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SELECT @IdTransition = IdTransition
		FROM Project_WorkflowTransitions
		WHERE IdStatus IS NULL
			AND IdWorkflow = @IdTaskType
			AND ISNULL(STATIC, 0) = 0

		---- get the create status id based on tasktype
		--SELECT @CreateStatusId = CreateStatusId 
		--FROM Project_TaskTypes 
		--WHERE ---IdWebsite = @IdWebsite 
		--	 IdProjectTaskType = @IdTaskType
		-- If the task is auto created, retrieve the IdAgent value
		--IF(@IsAutoCreated = 1)
		--BEGIN
		--	IF EXISTS(SELECT 1 FROM AppUser_Contexts WHERE IdAppUserContext = @CreatedBy)
		--		SELECT @IdAgent = IdAgent FROM AppUser_Contexts WHERE IdAppUserContext = @CreatedBy;			
		--END
		-- If the assignee is not specified, make it to default assignee from project config
		IF (@Assignee IS NULL)
		BEGIN
			SELECT @Assignee = DefaultAssignee
			FROM Project_TaskTypes
			WHERE IdProjectTaskType = @IdTaskType
		END

		-- Automatically add reporter & assignee to Watcher List
		SELECT [Value]
		INTO #Watchers
		FROM (
			SELECT Value
			FROM dbo.Split(@Watchers, ',')
			
			UNION
			
			SELECT @CreatedBy AS Value
			
			UNION
			
			SELECT @Assignee AS Value
			) AS WatchersList

		SET @Watchers = '';

		SELECT @Watchers = STUFF((
					SELECT ',' + CAST(Value AS VARCHAR(10))
					FROM #Watchers
					FOR XML PATH('')
					), 1, 1, '')

		--Generate IdTaskRef vaue (eg.. KUPER-123)
		DECLARE @TaskCount INT = 0
			,@IdTaskRef VARCHAR(20);

		SELECT @TaskCount = COUNT(IdTask) + 1
		FROM Project_Tasks
		WHERE IdWebsite = @IdWebsite;

		SELECT @IdTaskRef = ReferenceKey + '-' + CAST(@TaskCount AS VARCHAR(10))
		FROM Project_Config
		WHERE IdWebsite = @IdWebsite

		IF @IdWebsite = 258
			AND @IdTaskType = 2
			AND ISNULL(@Assignee, '') = ''
			SET @CreateStatusId = 11

		-- Create task
		INSERT INTO Project_Tasks (
			IdWebsite
			,IdParentTask
			,IdListing
			,Title
			,Description
			,IdStatus
			,CreatedBy
			,UpdatedBy
			,Assignee
			,DueDate
			,IsAutoCreated
			,Watchers
			,IdTaskRef
			,Active
			,Address
			,StartDate
			,Type
			,IdTaskType
			,DateCreated
			,Reporter
			,InitialAssignee
			)
		SELECT IdWebsite = @IdWebsite
			,IdParentTask = @IdParentTask
			,IdListing = @IdListing
			,Title = @Title
			,Description = @Description
			,IdStatus = @CreateStatusId -- In Progress
			,CreatedBy = @CreatedByIdAppUser
			,UpdatedBy = ''
			,Assignee = @Assignee
			,DueDate = @DueDate
			,IsAutoCreated = @IsAutoCreated
			,Watchers = @Watchers
			,IdTaskRef = @IdTaskRef
			,Active = 1
			,Address = @Address
			,StartDate = @StartDate
			,Type = @Type
			,IdTaskType = @IdTaskType
			,DateCreated = GETDATE()
			,Reporter = @ReporterIdAppUser
			,InitialAssignee = @Assignee

		DECLARE @IdTask INT;

		SET @IdTask = SCOPE_IDENTITY();

		IF ISNULL(@Assignee, 0) > 1
		BEGIN
			EXEC [usp_Project_TransitionTask] @IdTask
				,@IdTransition
				,@CreatedBy
				,@Assignee
				,0
		END

		IF ISNULL(@Notes, '') <> ''
			INSERT INTO Project_Submissions (
				IdTask
				,IdStatus
				,Comments
				,DateCreated
				,CreatedBy
				,Active
				)
			SELECT IdTask = @IdTask
				,STATUS = 1
				,Comments = @Notes
				,DateCreated = GETDATE()
				,CreatedBy = @CreatedBy
				,Active = 1

		----Least Tasked Staff Routing
		--IF EXISTS(SELECT 1 FROM Project_StaffRouting_Config WHERE RoutingMode = 10 AND Active = 1)
		--BEGIN
		--	DECLARE @Interval INT, @LeastTaskedStaff INT;
		--	SELECT @Interval = Interval FROM Project_StaffRouting_Config WHERE RoutingMode = 10;
		--	;WITH StaffList AS(				
		--		SELECT AP.IdAppUser, COUNT(T.IdTask) AS Cnt
		--		FROM vw_AppUser_AppUserContexts AP
		--			LEFT JOIN Project_Tasks T
		--			ON AP.IdAppUser = T.Assignee
		--		WHERE AP.IdAccount IN(SELECT IdAccount FROM Cache_ParentAccounts WHERE IdWebsite = @IdWebsite)
		--			AND RecordType>=3 and AP.Active='Y'
		--			--AND AP.IdAppUser <> (SELECT DefaultAssignee FROM Project_Config WHERE IdWebsite = @IdWebsite)
		--		GROUP BY AP.IdAppUser
		--	)
		--	SELECT TOP 1 @LeastTaskedStaff = IdAppUser FROM StaffList ORDER BY Cnt, IdAppUser;
		--	INSERT INTO Project_Process_StaffRouting(IdTask, Interval, LastActivated, VerificationCode, NotifiedStaffList, LatestNotifiedStaff, IdWebsite)
		--		VALUES(@IdTask, @Interval, GETDATE(), NEWID(), @LeastTaskedStaff, @LeastTaskedStaff, @IdWebsite);
		--	--Notification Queue for Staff Routing Confirmation
		--	INSERT Project_Queue_EmailNotification
		--		(IdNotificationType, IdTask)
		--	VALUES(106, @IdTask)
		--END
		----Notification Queue for Auto Confirmation receipt for Agent
		----IF(ISNULL(@IdAgent,'') <> '')
		----	INSERT Project_Queue_EmailNotification
		----		(IdNotificationType, IdTask)
		----	VALUES(100, @IdTask);
		----Notification Queue for Watchers
		--INSERT Project_Queue_EmailNotification
		--	(IdNotificationType, IdTask)
		--VALUES(115, @IdTask);
		IF @Type <> - 1
			SELECT @IdTask AS Result;

		RETURN @IdTask;
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		SELECT - 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].[usp_Project_CreateTask]
	TO [crm]