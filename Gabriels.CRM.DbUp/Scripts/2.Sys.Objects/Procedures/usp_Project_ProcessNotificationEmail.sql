SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Project_ProcessNotificationEmail] -- 389,18,1
	@IdTask INT
	,@TransitionId INT
	,@Type BIT
	,@IdAppUserContext INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdEmailTemplate INT
		,@IdAssignee INT
		,@Creator INT
		,@Reporter INT
		,@Watchers VARCHAR(200)
		,@Logo VARCHAR(500)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@CRM_URL VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@Subject VARCHAR(500)
		,@TaskType VARCHAR(200)
		,@AssigneeName VARCHAR(100)
		,@DarkLogo VARCHAR(500)
		,@IdWebsite INT
		,@CustomFromAddress VARCHAR(200) = NULL
		,@CustomIdSMTP INT = NULL
		,@PackageTitle VARCHAR(500)
		,@PropertyWebsiteURL VARCHAR(2000) = NULL
		,@Status INT
		,@DefaultRole INT
		,@IdStatusDestination INT
		,@InitialAssignee INT
		,@Address VARCHAR(500)
		,@IdTaskType INT
		,@Title VARCHAR(2000)
		,@PackageType VARCHAR(200)
		,@IdAppUser INT
		,@ClientIdWebsite INT

	IF EXISTS (
			SELECT 1
			FROM dbo.Project_Tasks PT WITH (NOLOCK)
			INNER JOIN Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
			INNER JOIN Project_WorkflowTransitions PWT WITH (NOLOCK) ON PTT.IdWorkFlow = PWT.IdWorkflow
			WHERE PT.IdTask = @IdTask
				AND PWT.IdTransition = @TransitionId
				AND (
					(
						ISNULL(PWT.PreTransitionEmailId, 0) > 1
						AND @Type = 0
						)
					OR (
						ISNULL(PWT.PostTransitionEmailId, 0) > 1
						AND @Type = 1
						)
					)
			)
	BEGIN
		SELECT @IdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		SELECT @IdAssignee = CASE 
				WHEN @TransitionId = 29
					THEN InitialAssignee
				ELSE Assignee
				END
			,@Creator = CreatedBy
			,@Watchers = Watchers
			,@Reporter = Reporter
			,@IdWebsite = IdwebSite
			,@Status = IdStatus
			,@InitialAssignee = InitialAssignee
			,@Address = Address
			,@IdTaskType = IdTaskType
			,@Title = Title
		FROM dbo.Project_Tasks WITH (NOLOCK)
		WHERE IdTask = @IdTask

		SELECT @DefaultRole = DefaultRole
			,@IdStatusDestination = PWT.IdStatusDestination
		FROM dbo.Project_Tasks PT WITH (NOLOCK)
		INNER JOIN Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
		INNER JOIN Project_WorkflowTransitions PWT WITH (NOLOCK) ON PTT.IdWorkFlow = PWT.IdWorkflow
		WHERE PT.IdTask = @IdTask
			AND PWT.IdTransition = @TransitionId
			AND PWT.IdStatus = @Status

		SELECT @PropertyWebsiteURL = 'http://' + ISNULL(DedicatedDomain, WebsiteUrl)
		FROM Listing_PropertyWebsite
		WHERE IdListing IN (
				SELECT IdListing
				FROM Project_Tasks
				WHERE IdTask = @IdTask
				)

		SELECT @PackageTitle = ISNULL(Title, '')
		FROM Project_Tasks
		WHERE Idtask IN (
				SELECT IdParentTask
				FROM Project_Tasks
				WHERE Idtask = @IdTask
				)

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		FROM dbo.AppUser_Contexts WITH (NOLOCK)
		WHERE IdAppUser = @Creator
			AND IsDefault = 1
			
		SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


		SELECT @Logo = TemplateHeaderLogo
		FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
					)

		SET @DarkLogo = REPLACE(@Logo, '/bright/', '/dark/')

		SELECT @CRM_URL = 'http://' + WebSiteURL + '/ProjectDetail/' + CONVERT(VARCHAR, @IdTask)
		FROM dbo.Configuration_AccountGroupCRMUrlAssociation
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)

		SET @PackageType = CASE 
				WHEN @Title LIKE 'Enhanced%'
					THEN 'Enhanced'
				WHEN @Title LIKE 'Essential%'
					THEN 'Essential'
				WHEN @Title LIKE 'Estate%'
					THEN 'Estate'
				ELSE ''
				END

		SELECT @CustomFromAddress = FromAddress
			,@CustomIdSMTP = IdSMTPConfig
		FROM Project_Notification_config
		WHERE IdWebsite = @IdWebsite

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
		WHERE a.Value <> @IdAssignee
			OR a.Value <> @Creator

		IF @TransitionId IN (
				15
				,6
				,21
				,22
				,51
				)
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @IdAssignee

		IF @TransitionId IN (
				18
				,33
				,43
				,20
				,22
				,25
				)
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @Creator

		IF @TransitionId = 19
			OR @TransitionId = 44
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @IdAssignee

		IF @TransitionId IN (
				4
				,41
				)
			AND @DefaultRole = 2
			AND @IdStatusDestination = 23
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @Reporter

		IF @TransitionId IN (
				4
				,35
				)
			AND @DefaultRole = 4
			AND @IdStatusDestination IN (
				5
				,9
				)
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @InitialAssignee

		IF @TransitionId IN (
				32
				,40
				,32
				,36
				,17
				,20
				,23
				,30
				,29
				)
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser = @IdAssignee

		IF @TransitionId IN (
				13
				,8
				,7
				)
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser = @IdAppUser

		IF @TransitionId = 39
			AND @Type = 0
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser = @IdAssignee

		IF @TransitionId IN (
				39
				,45
				,34
				)
			AND @Type = 1
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @IdAssignee

		IF @IdAccountGroup = 562
			AND @Type = 1
			AND @TransitionId != 13
			DELETE
			FROM #UsersToNotify
			WHERE IdAppUser <> @IdAssignee

		SELECT @IdEmailTemplate = CASE 
				WHEN @Type = 0
					THEN c.PreTransitionEmailId
				WHEN @Type = 1
					THEN c.PostTransitionEmailId
				END
			,@TaskType = PTb.Name
		FROM dbo.Project_Tasks PTa WITH (NOLOCK)
		INNER JOIN Project_TaskTypes PTb WITH (NOLOCK) ON PTa.IdTaskType = PTb.IdProjectTaskType
		INNER JOIN Project_WorkflowTransitions c WITH (NOLOCK) ON PTb.IdWorkFlow = c.IdWorkflow
		WHERE PTa.IdTask = @IdTask
			AND c.IdTransition = @TransitionId

		SELECT @Body = body
			,@Subject = [Subject]
		FROM dbo.EmailTemplate WITH (NOLOCK)
		WHERE IdEmailTemplate = @IdEmailTemplate

		IF @IdTaskType >= 3
			AND @IdTaskType <= 14
			AND @IdEmailTemplate NOT IN (
				18560
				,18561
				,18591
				,18592
				,18593
				,18594
				,18595
				,18596
				,18597
				)
			SET @Subject = @Subject + ' for ' + ISNULL(@Address, '')
		SET @Subject = REPLACE(REPLACE(@Subject, '{LAddress}', @Address), '{task type}', @TaskType)

		IF @TransitionId = 29
			SELECT @AssigneeName = ISNULL(FirstName, '')
			FROM AppUser
			WHERE IdAppUser = @InitialAssignee
		ELSE IF @TransitionId = 7
			SELECT @AssigneeName = ISNULL(FirstName, '')
			FROM AppUser
			WHERE IdAppUser = @IdAppUser
		ELSE
			SELECT @AssigneeName = ISNULL(FirstName, '')
			FROM AppUser
			WHERE IdAppUser = @IdAssignee

		IF (@IdAccountGroup = 562)
			AND @TransitionId != 13
		BEGIN
			DECLARE @StatusName VARCHAR(800)

			SELECT @StatusName = ISNULL([Name], '')
			FROM Project_TaskStatuses
			WHERE IdStatus = @Status

			SELECT @Body = Replace(@Body, '{Status}', @StatusName)

			SELECT @Body = Replace(@Body, '{assignee}', @AssigneeName)
		END

		SELECT *
		INTO #QueueEmail
		FROM Queue_Email
		WHERE 1 = 2

		ALTER TABLE #QueueEmail ADD IdTask INT
			,IdTransition INT

		INSERT INTO #QueueEmail (
			FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,IdTask
			,IdTransition
			,CCAddress
			,BCCAddress
			)
		SELECT FromAddress = ISNULL(@CustomFromAddress, '"Xcelerate CRM <gts.xcelerate@gmail.com>"')
			,ToAddress = ap.email
			,[Subject] = ISNULL(@Subject, ' ')
			,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Body, '{PackageType}', ISNULL(@PackageType, '')), '{LAddress}', ISNULL(@Address, '')), '{{TemplateHeaderLogo}}', ISNULL(@Logo, '')), '{recipient_name}', ISNULL(ap.FirstName, '')), '{task type}', ISNULL(@TaskType, '')), '{assignee}', CASE 
									WHEN ap.IdAppUser = @IdAssignee
										AND @TransitionId <> 7
										AND @IdAccountGroup != 562
										THEN 'You'
									ELSE ISNULL(@AssigneeName, '')
									END), '{URL}', ISNULL(@CRM_URL, '')), '{{TemplateHeaderLogoDark}}', ISNULL(@DarkLogo, '')), '{package title}', ISNULL(@PackageTitle, '')), '{property website url}', ISNULL(@PropertyWebsiteURL, ''))
			,DateCreated = GETDATE()
			,IdSMTPConfig = ISNULL(@CustomIdSMTP, 100)
			,IdTask = @IdTask
			,TransitionId = @TransitionId
			,CCAddress = ''
			,BCCAddress = ''
		FROM dbo.Appuser ap
		INNER JOIN #UsersToNotify bp ON ap.IdAppUser = bp.IdAppUser
		WHERE @IdAccountGroup <> 562

		INSERT INTO Project_Queue_Email_Log (
			FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,IdTask
			,TransitionId
			,CCAddress
			,BCCAddress
			)
		SELECT FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,IdTask
			,IdTransition
			,''
			,''
		FROM #QueueEmail

		INSERT INTO dbo.Queue_Email (
			FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,CCAddress
			,BCCAddress
			)
		SELECT FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,''
			,'praveen@gabriels.net'
		FROM #QueueEmail
		WHERE (
				ISNULL(ToAddress, '') <> ''
				AND ToAddress LIKE '%_@__%.__%'
				) --TO CHECK VALID EMAIL ADDRESS 
			/*INSERT INTO dbo.Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress)
SELECT FromAddress,'acehan@gabriels.net',[Subject],Body,DateCreated,IdSMTPConfig,'gudeanu@GABRIELS.NET,praveen@gabriels.net,vinoth@GABRIELS.NET',''
FROM #QueueEmail WHERE (ISNULL(ToAddress,'')<>'' AND ToAddress LIKE '%_@__%.__%') --TO CHECK VALID EMAIL ADDRESS */
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Project_ProcessNotificationEmail
	TO [crm]
	