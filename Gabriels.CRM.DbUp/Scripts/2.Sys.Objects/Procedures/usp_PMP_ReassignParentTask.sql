SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_ReassignParentTask') IS NOT NULL
    DROP PROCEDURE usp_PMP_ReassignParentTask
GO

CREATE PROCEDURE [dbo].[usp_PMP_ReassignParentTask]-- 3,1023,3
@IdAppUser INT,
@IdTask INT,
@NewAssigneeID INT

AS
BEGIN

SET NOCOUNT ON;

BEGIN TRY

		DECLARE @Assignee INT,
				@ExistingStatus INT,
				@IdTaskType INT,
				@IdCreator INT,
				@Watchers VARCHAR(500),
				@MinSubTaskId INT,
				@MaxSubTaskId INT,
				@TempSubTaskAssignee INT,
				@TempSubTaskWatchers VARCHAR(500),
				@RecordType INT


	SELECT @Assignee=Assignee ,@ExistingStatus=IdStatus,@IdTaskType=IdTaskType,
	@IdCreator=CreatedBy,@Watchers=Watchers FROM dbo.Project_Tasks WHERE IdTask=@IdTask

	SELECT @RecordType=Recordtype From AppUser WHERE IdAppUser=@IdappUser

	-- Checking whether it's a parent task
		IF @IdTaskType NOT IN(9,3)
			RAISERROR ('This is not a parent task', 16, 1);	

		IF(@IdCreator <> @IdAppUser AND @Assignee<>@IdAppUser AND @RecordType<3) 
			RAISERROR ('You cannot Reassign this task.', 16, 1);
	
	
	SELECT IdTask,IdStatus,Assignee,Watchers INTO #Subtasks
		FROM Project_Tasks where IdParentTask=@IdTask AND Assignee in(
		SELECT a.IdAppUser FROM AppUser a INNER JOIN AOD_Assistants aa ON a.IdAppUser = aa.IdAppUser)

	SELECT Value INTO #Watchers FROM
			(SELECT Value FROM dbo.Split(@Watchers ,',') WHERE Value<>@Assignee 
			 UNION 			
			 SELECT @NewAssigneeID AS Value
			 UNION 			
			 SELECT @IdCreator AS Value)X;

	
SET @Watchers ='';
			SELECT @Watchers = STUFF((SELECT ',' + CAST(Value AS VARCHAR(10)) FROM #Watchers FOR XML PATH('')), 1, 1, '')

	EXEC [usp_Project_ProcessNotificationEmail] @IdTask,39,0

	Update Project_Tasks SET InitialAssignee=@NewAssigneeID,Assignee=@NewAssigneeID,DateUpdated=Getdate(),Watchers=@Watchers
	WHERE IdTask=@IdTask

	Update Project_Tasks SET InitialAssignee=@NewAssigneeID,DateUpdated=Getdate()
	WHERE IdParentTask=@IdTask AND InitialAssignee=@Assignee

	Update Project_Tasks SET Assignee=@NewAssigneeID,DateUpdated=Getdate()
	WHERE IdParentTask=@IdTask AND Assignee=@Assignee

	EXEC [usp_Project_ProcessNotificationEmail] @IdTask,39,1

	SELECT @MinSubTaskId=MIN(IdTask),@MaxSubTaskId=MAX(IdTask) FROM #Subtasks

	WHILE @MinSubTaskId<=@MaxSubTaskId
	BEGIN

	SELECT @TempSubTaskAssignee=Assignee,@TempSubTaskWatchers=Watchers FROM #Subtasks
	WHERE IdTask=@MinSubTaskId



		SELECT Value INTO #Watchers1 FROM
			(SELECT Value FROM dbo.Split(@TempSubTaskWatchers ,',') WHERE Value<>@TempSubTaskAssignee 
			 UNION 			
			 SELECT @NewAssigneeID AS Value
			 UNION 			
			 SELECT @IdCreator AS Value)Y;
	
SET @TempSubTaskWatchers ='';
			SELECT @TempSubTaskWatchers = STUFF((SELECT ',' + CAST(Value AS VARCHAR(10)) FROM #Watchers1 FOR XML PATH('')), 1, 1, '')
			Drop table #Watchers1

Update Project_Tasks set Watchers=@TempSubTaskWatchers WHERE IdTask=@MinSubTaskId

SET @MinSubTaskId=@MinSubTaskId+1

END


	INSERT INTO Project_Task_ChangeLog(IdTask, Field, OldValue, NewValue, ChangeTime) 
				
			SELECT 	IdTask,'Assignee',Assignee,@IdAppUser,getdate()
			FROM #Subtasks
			
			UNION

			SELECT @IdTask,'Assignee',@Assignee,@IdAppUser,getdate()

			Select 0 as Result ;

	

		END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select 1 as Result ;
    ENd CATCH
    
END

GO

GRANT EXEC ON [dbo].[usp_PMP_ReassignParentTask] TO [crm]