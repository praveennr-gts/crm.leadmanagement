SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_PushDripCampaignQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_PushDripCampaignQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_PushDripCampaignQueue] @IdContacts VARCHAR(max) = ''
	,@IdStatusGroups VARCHAR(max) = ''
	,@IdTagGroups VARCHAR(max) = ''
	,@IdLeadTypeGroups VARCHAR(max) = ''
	,@IdContactTypeGroups VARCHAR(max) = ''
	,@IncludeChildrenContactsOnly CHAR(1) = 'N'
	,@AuthenticationToken VARCHAR(500)
	,@IdCampaign INT = 0
	,@ActivityComments AS VARCHAR(max) = ''
	,@Subject VARCHAR(200) = ''
	,@Body VARCHAR(max) = ''
	,@FromAddress VARCHAR(100) = ''
	,@CCAddress VARCHAR(4000) = ''
	,@BCCAddress VARCHAR(4000) = ''
	,@ReplyToAddress VARCHAR(4000) = ''
	,@IdRecords VARCHAR(max) = ''
	,@ScheduledDateTime DATETIME = NULL
	,@IdDripMarketingWorkflowTask INT = NULL
	,@ProcessStatus INT = NULL
	,@IdEmailTemplate INT = 0
	,@IdAppUser INT = NULL
	,@IdAgent NVARCHARTVP readonly
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdTagGroupsNames VARCHAR(max) = ''
		,@TempIdAgent VARCHAR(30)
		,@MainIdCampaign INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@AccountHierarchy = AccountHierarchy
	FROM appuser
	WHERE authenticationtoken = @AuthenticationToken

	SET @MainIdCampaign = @IdCampaign

	IF EXISTS (
			SELECT 1
			FROM @IdAgent
			)
	BEGIN
		CREATE TABLE #MultipleDrips (
			IdNo INT IDENTITY(1, 1)
			,IdAgent VARCHAR(30)
			)

		INSERT INTO #MultipleDrips
		SELECT Value
		FROM @IdAgent

		DECLARE @MinId INT
			,@MaxId INT

		SELECT @MinId = Min(IdNo)
			,@MaxId = Max(IdNo)
		FROM #MultipleDrips

		WHILE @MinId <= @MaxId
		BEGIN
			IF @MinId > 1
			BEGIN
				SELECT @TempIdAgent = IdAgent
				FROM #MultipleDrips
				WHERE IdNo = @MinId

				IF EXISTS (
						SELECT 1
						FROM AppUser
						WHERE IdAccountGroup = @IdAccountGroup
							AND (@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) OR AccountHierarchy LIKE @AccountHierarchy +'%')
							AND IdRecord = @TempIdAgent
							AND Active = 'Y'
						)
				BEGIN
					INSERT INTO Campaign (
						IdCampaignType
						,NAME
						,Active
						,DateCreated
						,CreatedBy
						,IdAccountGroup
						,IdAppuser
						,IdAccount
						)
					SELECT IdCampaignType
						,NAME
						,Active
						,DateCreated
						,CreatedBy
						,IdAccountGroup
						,IdAppuser
						,IdAccount
					FROM Campaign
					WHERE IdCampaign = @MainIdCampaign

					SET @IdCampaign = Scope_Identity()

					INSERT INTO dbo.Campaign_MassEmail (
						IdCampaign
						,PreviewEmailSubject
						,PreviewEmailHTML
						,PublicAccessToken
						,IdEmailTemplate
						)
					SELECT @IdCampaign
						,-- IdCampaign - int
						PreviewEmailSubject
						,PreviewEmailHTML
						,-- PreviewEmailHTML - text
						NEWID()
						,IdEmailTemplate
					FROM Campaign_MassEmail
					WHERE IdCampaign = @MainIdCampaign
				END
			END

			IF @IdCampaign > 0
				INSERT INTO dbo.queue_dripemail (
					idcontacts
					,idstatusgroups
					,idtaggroups
					,idleadtypegroups
					,IdContactTypeGroups
					,includechildrencontactsonly
					,authenticationtoken
					,idcampaign
					,activitycomments
					,[subject]
					,body
					,fromaddress
					,ccaddress
					,bccaddress
					,replytoaddress
					,idrecords
					,scheduleddatetime
					,processstatus
					,iddripmarketingworkflowtask
					,datecreated
					,idemailtemplate
					,idappuser
					)
				SELECT @IdContacts
					,-- IdContacts - varchar(max)
					@IdStatusGroups
					,-- varchar(max)
					@IdTagGroups
					,-- varchar(max)
					@IdLeadTypeGroups
					,-- varchar(max)
					@IdContactTypeGroups
					,-- varchar(max)					
					@IncludeChildrenContactsOnly
					,b.authenticationtoken
					,-- varchar(500)
					@IdCampaign
					,-- int
					@ActivityComments
					,-- varchar(max)
					@Subject
					,-- varchar(200)
					@Body
					,-- varchar(max)
					@FromAddress
					,@CCAddress
					,-- varchar(4000)
					@BCCAddress
					,-- varchar(4000)
					@ReplyToAddress
					,-- varchar(4000)
					@IdRecords
					,-- varchar(max)
					@ScheduledDateTime
					,CASE 
						WHEN @ProcessStatus IS NOT NULL
							THEN @ProcessStatus
						WHEN @ScheduledDateTime IS NULL
							THEN (
									SELECT IdEmailProcessStatus
									FROM Configuration_EmailProcessStatus
									WHERE [NAME] = 'ReadyToProcess'
									)
						ELSE (
								SELECT IdEmailProcessStatus
								FROM Configuration_EmailProcessStatus
								WHERE [NAME] = 'Scheduled'
								)
						END
					,
					-- ProcessStatus - int (0 - PENDING, 1 - COMPLETED, 10 - SCHEDULED, 100 - Pending Approval)	
					@IdDripMarketingWorkflowTask
					,Getdate()
					,@IdEmailTemplate
					,@IdAppUser
				FROM #MultipleDrips a
				INNER JOIN appuser b ON a.IdAgent = b.idrecord
					AND b.idaccountgroup = @IdAccountGroup
					AND (dbo.Udf_crm_getprimaryaccount(b.idaccountgroup, b.idaccount) = @IdAccount OR AccountHierarchy LIKE @AccountHierarchy +'%')
					AND a.IdNo = @MinId

			DECLARE @IdDripEmail INT = SCOPE_IDENTITY();

			EXEC usp_CRM_Redis_AddDripEmail @IdDripEmail

			SET @MinId = @MinId + 1
			SET @IdCampaign = 0
		END
	END
	ELSE
		INSERT INTO dbo.Queue_DripEmail (
			IdContacts
			,IdStatusGroups
			,IdTagGroups
			,IdLeadTypeGroups
			,IdContactTypeGroups
			,IncludeChildrenContactsOnly
			,AuthenticationToken
			,IdCampaign
			,ActivityComments
			,[Subject]
			,Body
			,FromAddress
			,CCAddress
			,BCCAddress
			,ReplyToAddress
			,IdRecords
			,ScheduledDateTime
			,ProcessStatus
			,IdDripMarketingWorkflowTask
			,DateCreated
			,IdEmailTemplate
			,IdAppUser
			)
		VALUES (
			@IdContacts
			,-- IdContacts - varchar(max)
			@IdStatusGroups
			,-- varchar(max)
			@IdTagGroups
			,-- varchar(max)
			@IdLeadTypeGroups
			,-- varchar(max)
			@IdContactTypeGroups
			,-- varchar(max)			
			@IncludeChildrenContactsOnly
			,@AuthenticationToken
			,-- varchar(500)
			@IdCampaign
			,-- int
			@ActivityComments
			,-- varchar(max)
			@Subject
			,-- varchar(200)
			@Body
			,-- varchar(max)
			@FromAddress
			,@CCAddress
			,-- varchar(4000)
			@BCCAddress
			,-- varchar(4000)
			@ReplyToAddress
			,-- varchar(4000)
			@IdRecords
			,-- varchar(max)
			@ScheduledDateTime
			,CASE 
				WHEN @ProcessStatus IS NOT NULL
					THEN @ProcessStatus
				WHEN @ScheduledDateTime IS NULL
					THEN (
							SELECT IdEmailProcessStatus
							FROM Configuration_EmailProcessStatus
							WHERE [NAME] = 'ReadyToProcess'
							)
				ELSE (
						SELECT IdEmailProcessStatus
						FROM Configuration_EmailProcessStatus
						WHERE [NAME] = 'Scheduled'
						)
				END
			,-- ProcessStatus - int (0 - PENDING, 1 - COMPLETED, 10 - SCHEDULED, 100 - Pending Approval)	
			@IdDripMarketingWorkflowTask
			,GETDATE()
			,@IdEmailTemplate
			,@IdAppUser
			)

	DECLARE @Id INT = SCOPE_IDENTITY();

	EXEC usp_CRM_Redis_AddDripEmail @Id

	IF EXISTS (
			SELECT 1
			FROM dbo.appuser
			WHERE authenticationtoken = @AuthenticationToken
				AND idaccountgroup = 533
				AND @ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'PendingApproval'
					)
			)
	BEGIN
		DECLARE @PendingApprovalEmailSubject VARCHAR(200) = 'Pending Review - '
			,@PendingApprovalEmailBody VARCHAR(max) = ''
			,@PendingApprovalAgentName VARCHAR(200) = ''
			,@PendingApprovalLink VARCHAR(200) = '/MassEmailDetail/'
			,@AgentIdAccount INT = NULL
			,@AgentIdAccountGroup INT = NULL
			,@ClientLogo VARCHAR(500) = NULL
			,@PendingApprovalEmail VARCHAR(100) = 'marketing@warburgrealty.com'

		SELECT @PendingApprovalAgentName = firstname + ' ' + lastname
			,@AgentIdAccountGroup = idaccountgroup
			,@AgentIdAccount = idaccount
		FROM dbo.appuser
		WHERE authenticationtoken = @AuthenticationToken

		SELECT @PendingApprovalLink = 'http://' + websiteurl + @PendingApprovalLink + CONVERT(VARCHAR, @IdCampaign)
		FROM dbo.configuration_accountgroupcrmurlassociation
		WHERE idaccountgroup = @AgentIdAccountGroup
			AND (
				idaccount = dbo.Udf_crm_getprimaryaccount(@AgentIdAccountGroup, @AgentIdAccount)
				OR idaccount = 0
				)

		SET @PendingApprovalEmailSubject = @PendingApprovalEmailSubject + @Subject

		SELECT @ClientLogo = templateheaderlogo
		FROM dbo.configuration_feature
		WHERE idaccountgroup = @AgentIdAccountGroup
			AND (
				idaccount = dbo.Udf_crm_getprimaryaccount(@AgentIdAccountGroup, @AgentIdAccount)
				OR idaccount = 0
				)

		SELECT @PendingApprovalEmailBody = body
		FROM dbo.emailtemplate
		WHERE idemailtemplate = 7682

		SET @PendingApprovalEmailBody = Replace(@PendingApprovalEmailBody, '{{AgentName}}', @PendingApprovalAgentName)
		SET @PendingApprovalEmailBody = Replace(@PendingApprovalEmailBody, '{{Subject}}', @Subject)
		SET @PendingApprovalEmailBody = Replace(@PendingApprovalEmailBody, '{{MassEmailURL}}', @PendingApprovalLink)
		SET @PendingApprovalEmailBody = Replace(@PendingApprovalEmailBody, '{{TemplateHeaderLogo}}', @ClientLogo)

		INSERT INTO dbo.queue_email (
			fromaddress
			,replytoaddress
			,toaddress
			,ccaddress
			,bccaddress
			,[subject]
			,body
			,headers
			,attachments
			,datecreated
			,idsmtpconfig
			)
		VALUES (
			'gts.xcelerate@gmail.com'
			,''
			,@PendingApprovalEmail
			,''
			,'gts.xcelerate@gmail.com'
			,@PendingApprovalEmailSubject
			,@PendingApprovalEmailBody
			,''
			,''
			,Getdate()
			,100
			)
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_PushDripCampaignQueue
	TO [crm]