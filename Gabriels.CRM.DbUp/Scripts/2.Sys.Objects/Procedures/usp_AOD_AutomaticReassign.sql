SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_AutomaticReassign') IS NOT NULL
	DROP PROCEDURE usp_AOD_AutomaticReassign
GO

CREATE PROCEDURE [dbo].[usp_AOD_AutomaticReassign] @IdAppUserContext INT,
	@IdTask INT
AS 
BEGIN

SET NOCOUNT ON;

 BEGIN TRY
		BEGIN TRAN

DECLARE @IdStatus INT,@IdAssignee INT,@IdType INT,@StartDate DATETIME,@EndDate DATETIME,@CreatedBy INT,@IdTaskType INT,
@Watchers VARCHAR(500),@Reporter INT

SELECT @IdStatus=IdStatus,
	@IdAssignee=Assignee,
	@IdType=[Type],
	@StartDate=StartDate,
	@EndDate=DueDate,
	@CreatedBy=CreatedBy,
	@IdTaskType=IdTaskType,
	@Watchers=Watchers,
	@Reporter=Reporter
FROM dbo.Project_Tasks WITH(NOLOCK)
WHERE IdTask=@IdTask

SET @StartDate=ISNULL(@StartDate,DATEADD(hh,1,GETDATE()))

IF @IdStatus=7 AND 
NOT EXISTS(SELECT 1 FROM dbo.AOD_Routing WHERE IdTask=@IdTask AND Active=1)
INSERT INTO AOD_Routing
SELECT @IdTask,'',GETDATE(),1



IF @IdStatus=7 AND 
EXISTS(SELECT 1 FROM dbo.AOD_Routing WHERE IdTask=@IdTask AND Active=1)
BEGIN

UPDATE AOD_Routing WITH(ROWLOCK)
SET RoutedAssistantList=CASE WHEN ISNULL(RoutedAssistantList,'')='' THEN convert(varchar,@IdAssignee) ELSE RoutedAssistantList+','+CONVERT(VARCHAR,@IdAssignee) END
WHERE IdTask=@IdTask AND Active=1


SELECT Value INTO #Watchers FROM
			(SELECT Value FROM dbo.Split(@Watchers ,',') WHERE Value<>@IdAssignee 
			 UNION 					
			 SELECT @CreatedBy AS Value)X;

SET @Watchers ='';
			SELECT @Watchers = STUFF((SELECT ',' + CAST(Value AS VARCHAR(10)) FROM #Watchers FOR XML PATH('')), 1, 1, '')

CREATE TABLE #TotalAvailableAssistant(IdAppUser INT,AssistantName VARCHAR(100))

DECLARE @Requests dbo.type_AODTaskRequests
INSERT INTO @Requests(IdTaskType, StartDate, EndDate)
VALUES (@IdType, @StartDate, @EndDate)

INSERT #TotalAvailableAssistant
EXEC [usp_AOD_GetAvailableAssistant] @IdAppUserContext, @Requests, 0


DECLARE @RoutedAssistant VARCHAR(500)

SELECT @RoutedAssistant=RoutedAssistantList
FROM dbo.AOD_Routing WITH(NOLOCK)
WHERE IdTask=@IdTask AND Active=1


CREATE TABLE #AvailableAssistant(OrderNo INT IDENTITY (1,1),IdAppUser INT)

	INSERT INTO #AvailableAssistant (IdAppUser)
	SELECT IdAppUser
	FROM #TotalAvailableAssistant
	WHERE IdAppUser NOT IN(SELECT a.Value
	FROM dbo.Split(@RoutedAssistant,',') a
	WHERE ISNULL(a.Value,'') <> '')


IF EXISTS(SELECT * FROM #AvailableAssistant)
BEGIN

DECLARE @NextAssistant INT

SELECT @NextAssistant=IdAppUser FROM #AvailableAssistant WHERE OrderNo=1

UPDATE dbo.Project_Tasks SET Assignee=@NextAssistant,InitialAssignee=@NextAssistant,Watchers=@Watchers
WHERE IdTask=@IdTask

END

ELSE
BEGIN

----SELECT @CreatedBy = DefaultAssignee FROM Project_TaskTypes WHERE IdProjectTaskType=@IdTaskType

UPDATE dbo.Project_Tasks 
SET Assignee=@Reporter,IdStatus=11
WHERE IdTask=@IdTask

UPDATE dbo.AOD_Routing WITH(ROWLOCK)
SET Active=0
WHERE IdTask=@IdTask
AND Active=1

EXEC [usp_Project_ProcessNotificationEmail] @IdTask,18,1

--DECLARE @Logo VARCHAR(500),@IdAccountGroup INT,
--@IdAccount INT,@CRM_URL VARCHAR(200),@Body VARCHAR(MAX),@Subject VARCHAR(500),
--@TaskType VARCHAR(200),@DarkLogo VARCHAR(500)

--SELECT @IdAccountGroup=IdAccountGroup,
--		@IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)
--FROM dbo.AppUser WITH(NOLOCK)
--WHERE IdAppUser=@CreatedBy

--SELECT @Logo=TemplateHeaderLogo 
--FROM Configuration_Feature WITH(NOLOCK)
--WHERE IdAccountGroup=@IdAccountGroup
--AND (IdAccount=@IdAccount OR IdAccount=0)

--SET @DarkLogo=REPLACE(@Logo,'/bright/','/dark/')

--SELECT @CRM_URL=WebSiteURL+'/ProjectDetail/'+CONVERT(varchar,@IdTask)
--FROM CRM.dbo.Configuration_AccountGroupCRMUrlAssociation WHERE IdAccountGroup=@IdAccountGroup
--AND (IdAccount=@IdAccount OR IdAccount=0)

--SELECT @TaskType=PTb.Name
--FROM dbo.Project_Tasks PTa WITH(NOLOCK)
--			INNER JOIN Project_TaskTypes PTb WITH(NOLOCK)
--				ON PTa.IdTaskType=PTb.IdProjectTaskType
--		WHERE PTa.IdTask=@IdTask 

--SELECT @Body=body,
--		@Subject=[Subject]
--FROM CRM.dbo.EmailTemplate WITH(NOLOCK)
--WHERE IdEmailTemplate=12617

--SELECT * INTO #QueueEmail FROM Queue_Email WHERE 1=2

--ALTER TABLE #QueueEmail ADD IdTask INT,IdTransition INT

--INSERT INTO #QueueEmail(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,IdTask,IdTransition,CCAddress,BCCAddress)
--SELECT FromAddress='"Xcelerate CRM <gts.xcelerate@gmail.com>"',
--		ToAddress=ap.email,
--		[Subject]=@Subject,
--		Body=
--		REPLACE(
--		REPLACE(
--		REPLACE(
--		REPLACE(
--		REPLACE(
--		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(@Logo,'')),
--		'{recipient_name}',ISNULL(ap.FirstName,'')),
--		'{task type}',ISNULL(@TaskType,'')),
--		'{assignee}',ISNULL('','')),
--		'{URL}',ISNULL(@CRM_URL,'')),
--		'{{TemplateHeaderLogoDark}}',ISNULL(@DarkLogo,'')),
--		DateCreated=GETDATE(),
--		IdSMTPConfig=100,
--		IdTask=@IdTask,
--		TransitionId='',
--		CCAddress='',
--		BCCAddress=''
--	FROM dbo.Appuser ap
--	WHERE IdAppUser=@CreatedBy

--	INSERT INTO Project_Queue_Email_Log(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,IdTask,TransitionId,CCAddress,BCCAddress)
--SELECT FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,IdTask,IdTransition,'',''
--FROM #QueueEmail


--INSERT INTO Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress)
--SELECT FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,'',''
--FROM #QueueEmail

END

END

COMMIT TRAN
    END TRY

	 BEGIN CATCH
	 ROLLBACK TRAN
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
    END CATCH

END

GO

GRANT EXEC
	ON [dbo].usp_AOD_AutomaticReassign
	TO [crm]