SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_TransitionTask') IS NOT NULL
    DROP PROCEDURE usp_Project_TransitionTask
GO

CREATE PROCEDURE [dbo].[usp_Project_TransitionTask]

@IdTask INT,
@IdTransition INT,
@IdAppUser INT,
@IdAssignee INT= NULL,
@ReturnValue INT=1

AS 
BEGIN

SET NOCOUNT ON;

    BEGIN TRY
	BEGIN TRAN

DECLARE @IdStatus INT, @IdUserRole INT=0, @Assignee INT, @Creator INT, @IdTaskType INT, @IdWorkflow INT,@InitialAssignee INT;

DECLARE @IdStatusNew INT,@AssigneeNew INT,@DefaultRole INT,@DefaultAssignee INT=0,@IdStatusDestination INT=0,@Watchers VARCHAR(100);

SELECT @IdStatus=IdStatus,
@Assignee=Assignee,
@Creator=Reporter,
@IdTaskType=IdTaskType,
@InitialAssignee=InitialAssignee,
@Watchers=Watchers
FROM Project_Tasks
 WHERE IdTask=@IdTask

 --select  @IdStatus,@Assignee,@Creator,@IdTaskType

SELECT @IdWorkflow=IdWorkflow 
FROM Project_TaskTypes 
WHERE IdProjectTaskType=@IdTaskType

--select @IdWorkflow

SELECT @IdStatusDestination= IdStatusDestination , 
@DefaultRole=DefaultRole,
@DefaultAssignee=ISNULL(DefaultAssignee,0)
FROM Project_WorkflowTransitions
WHERE IdWorkflow=@IdWorkflow
AND ISNULL(IdStatus,'')=ISNULL(@IdStatus,'')
AND IdTransition=@IdTransition

---select  @IdStatusDestination

SET @IdStatusDestination= CASE WHEN @IdTransition=13 THEN @IdStatus ELSE @IdStatusDestination END
 

IF @IdStatusDestination<>0
AND NOT EXISTS(SELECT * FROM Project_Tasks WHERE IdTask=@IdTask AND (Reporter=@IdAppUser OR Assignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1))
RAISERROR ('User cannot perform this transition', 16, 1);


--IF @IdStatusDestination=0
--BEGIN

--RAISERROR ('Destination Status is 0', 16, 1);

--Return

--END


IF @IdAssignee IS NOT NULL
SET @AssigneeNew=@IdAssignee
ELSE IF @DefaultAssignee<>0
SET @AssigneeNew=@DefaultAssignee
ELSE IF @DefaultRole=1
SET @AssigneeNew=@Assignee
ELSE IF @DefaultRole=2
SET @AssigneeNew=@Creator
ELSE IF @DefaultRole=4
SET @AssigneeNew=@InitialAssignee
ELSE SET @AssigneeNew=@Assignee

SET @IdStatusDestination= CASE WHEN @IdTransition=13 THEN @IdStatus
							 WHEN  @IdTaskType=2 AND ISNULL(@AssigneeNew,'')='' THEN 11 
							ELSE @IdStatusDestination END
EXEC [usp_Project_ProcessNotificationEmail] @IdTask,@IdTransition,0,@IdAppUser
EXEC [usp_Project_ProcessNotificationSMS] @IdTask,@IdTransition,0 

SELECT [Value]
			INTO #Watchers 
			FROM
				(SELECT Value FROM dbo.Split(@Watchers ,',')
				UNION 
				 SELECT @AssigneeNew AS Value) AS WatchersList
If @IdTransition=15
	Delete FROM #Watchers WHERE Value=@Assignee
		 
		SET @Watchers ='';
		SELECT @Watchers = STUFF((SELECT ',' + CAST(Value AS VARCHAR(10)) FROM #Watchers FOR XML PATH('')), 1, 1, '') 

UPDATE Project_Tasks
SET IdStatus= CASE WHEN ISNULL(@IdStatusDestination,0)>0 THEN @IdStatusDestination ELSE @IdStatus END,
Assignee=@AssigneeNew,
DateUpdated=GETDATE(),
Watchers=@Watchers
WHERE IdTask=@IdTask



EXEC [usp_Project_ProcessNotificationEmail] @IdTask,@IdTransition,1,@IdAppUser
EXEC [usp_Project_ProcessNotificationSMS] @IdTask,@IdTransition,1  

INSERT INTO Project_TransitionLog(IdTask,IdTransition,IdAppUser,DateApplied,IdStatus)
SELECT @IdTask,@IdTransition,@IdAppUser,getdate(),@IdStatus

IF EXISTS(SELECT 1 FROM Log_PMP_TaskReviewNotification WHERE IdTask=@IdTask AND Active=1) AND @IdTransition<>13
BEGIN

Update Log_PMP_TaskReviewNotification SET Active=0 WHERE IdTask=@IdTask

END

IF @IdTransition IN(19,44)
INSERT INTO Log_PMP_TaskReviewNotification(IdTask,IdAssignee,IdStatus,ReviewSubmitDate,Active,IdTransition)
select @IdTask,@AssigneeNew,@IdStatusDestination,getdate(),1,@IdTransition




IF @IdTaskType=11 AND @IdStatusDestination=6 AND @IdTransition=29
	BEGIN

		DECLARE @PropertyWebsiteURL VARCHAR(2000)=NULL,
		@PropertyWebsiteComment VARCHAR(2000)

		SELECT @PropertyWebsiteURL=ISNULL(DedicatedDomain,WebsiteUrl)
		FROM Listing_PropertyWebsite
		WHERE IdListing IN(SELECT IdListing FROM Project_Tasks WHERE IdTask=@IdTask)

			IF @PropertyWebsiteURL IS NOT NULL
			BEGIN 

			SET @PropertyWebsiteComment='Property Website is created with the URL- <a href="http://'+@PropertyWebsiteURL+'">'+@PropertyWebsiteURL+'</a>'

			
			EXEC [usp_Project_CreateSubmission]
    		@IdTask =@IdTask,
    		@Comments =@PropertyWebsiteComment,
			@CreatedBy =@Assignee,
			@ReturnValue=0,
			@AttachmentUrl ='',
			@AttachmentName =''

			EXEC [usp_Project_ProcessNotificationSMS] @IdTask,29,1  

			END
	END

	IF @ReturnValue=1
	Select 0 as Result ;

	COMMIT TRAN
    END TRY
    
    BEGIN CATCH
	ROLLBACK TRAN
	
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		IF @ReturnValue=1
		Select 1 as Result ;
    END CATCH

END

GO

GRANT EXEC ON [dbo].[usp_Project_TransitionTask] TO [crm]