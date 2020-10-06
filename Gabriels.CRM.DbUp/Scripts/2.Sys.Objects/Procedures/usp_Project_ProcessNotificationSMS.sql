SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_ProcessNotificationSMS') IS NOT NULL
	DROP PROCEDURE usp_Project_ProcessNotificationSMS
GO

CREATE PROCEDURE [dbo].[usp_Project_ProcessNotificationSMS]
	@IdTask INT,
	@TransitionId INT,
	@Type BIT
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @IdSMSTemplate INT,
		@IdAssignee INT,
		@Creator INT,
		@Reporter INT,
		@Watchers VARCHAR(200),
		@IdAccountGroup INT,
		@IdAccount INT,
		@CRM_URL VARCHAR(200),
		@Body VARCHAR(MAX),
		@TaskType VARCHAR(200),
		@AssigneeName VARCHAR(100)

	----Checking if SMS Template exists for the Transition
	IF EXISTS(
		SELECT 1
		FROM dbo.Project_Tasks PT WITH(NOLOCK)
			INNER JOIN Project_TaskTypes PTT WITH(NOLOCK)
				ON PT.IdTaskType = PTT.IdProjectTaskType
			INNER JOIN Project_WorkflowTransitions PWT WITH(NOLOCK)
				ON PTT.IdWorkFlow = PWT.IdWorkflow
		WHERE PT.IdTask=@IdTask 
			AND PWT.IdTransition=@TransitionId
			AND (
					(ISNULL(PWT.PreTransitionSMSId, 0) > 1 AND @Type = 0) 
					OR (ISNULL(PWT.PostTransitionSMSId, 0) > 1 AND @Type = 1)
				)
		)
	BEGIN

		SELECT 
			@IdAssignee = Assignee,
			@Creator = CreatedBy,
			@Watchers = Watchers,
			@Reporter = Reporter
		FROM dbo.Project_Tasks WITH(NOLOCK)
		WHERE IdTask = @IdTask

		SELECT 
			@IdAccountGroup = IdAccountGroup,
			@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)
		FROM dbo.vw_AppUser_AppUserContexts WITH(NOLOCK)
		WHERE IdAppUser = @Creator
			AND DefaultContext = 1;

		SELECT 
			@CRM_URL = 'http://' + WebSiteURL + '/ProjectDetail/' + CONVERT(VARCHAR, @IdTask)
		FROM dbo.Configuration_AccountGroupCRMUrlAssociation 
		WHERE IdAccountGroup=@IdAccountGroup
			AND (IdAccount = @IdAccount OR IdAccount=0)

		--Adding users for the notification
		CREATE TABLE #UsersToNotify (IdAppUser INT)

		INSERT INTO #UsersToNotify
		SELECT @IdAssignee
		UNION
		SELECT @Creator
		UNION
		SELECT @Reporter
		UNION
		SELECT a.Value
			FROM dbo.Split(@Watchers, ',') a
		WHERE a.Value <> @IdAssignee OR a.Value <> @Creator

		--Removing users for the notificaion
		IF @TransitionId=15
		DELETE FROM #UsersToNotify WHERE IdAppUser <> @IdAssignee

		IF @TransitionId=18
		DELETE FROM #UsersToNotify WHERE IdAppUser <> @Creator

		DELETE us
		FROM #UsersToNotify us
			INNER JOIN dbo.AppUser ap
				ON us.IdAppUser=ap.IdAppUser
		WHERE ap.IdNotificationPreference < 2 
			OR ISNULL(ap.ContactMobile, '') = ''

		--Processing notification if any user has a phone number added and SMS notification enabled
		IF EXISTS(SELECT 1 FROM #UsersToNotify)
		BEGIN

			SELECT 
				@IdSMSTemplate = CASE 
									WHEN @Type = 0 
										THEN c.PreTransitionSMSId
									WHEN @Type = 1 THEN c.PostTransitionSMSId 
								 END,
					@TaskType = PTb.Name
			FROM dbo.Project_Tasks PTa WITH(NOLOCK)
				INNER JOIN Project_TaskTypes PTb WITH(NOLOCK)
					ON PTa.IdTaskType = PTb.IdProjectTaskType
				INNER JOIN Project_WorkflowTransitions c WITH(NOLOCK)
					ON PTb.IdWorkFlow = c.IdWorkflow
			WHERE PTa.IdTask = @IdTask 
				AND c.IdTransition = @TransitionId

			SELECT @Body = body
			FROM dbo.SMSTemplate WITH(NOLOCK)
			WHERE IdSMSTemplate = @IdSMSTemplate

			SELECT @AssigneeName = ISNULL(FirstName, '')
			FROM AppUser
			WHERE IdAppUser = @IdAssignee


			INSERT INTO Queue_SMSNotification
				(IdNotificationType, IdAccountGroup, IdAccount, ToPhoneNumbers, Body, ProcessStatus)
			SELECT 
				35,
				@IdAccountGroup,
				@IdAccount,
				aur.ContactMobile,
				REPLACE(
				REPLACE(
				REPLACE(@Body,'{{Name}}',ISNULL(aur.Firstname,'')),
				'{{TaskType}}',@TaskType),
				'{{assistant}}',CASE WHEN aur.IdAppUser=@IdAssignee THEN 'You' ELSE ISNULL(aur.Firstname,'') END),
				0
			FROM #UsersToNotify un
				INNER JOIN AppUser aur
					ON un.IdAppUser = aur.IdAppUser

		END

	END

END

GO

GRANT EXEC
	ON [dbo].usp_Project_ProcessNotificationSMS
	TO [crm]