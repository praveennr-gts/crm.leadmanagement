SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_PushDripCampaignQueue] @IdContacts VARCHAR(max) = ''
	,@IdStatusGroups VARCHAR(max) = ''
	,@IdTagGroups VARCHAR(max) = ''
	,@IdLeadTypeGroups VARCHAR(max) = ''
	,@IdContactTypeGroups VARCHAR(max) = ''
	,@IncludeChildrenContactsOnly CHAR(1) = 'N'
	,@AuthenticationToken VARCHAR(500)
	,@IdCampaign INT = 0
	,@ActivityComments AS VARCHAR(max) = ''
	,@Subject NVARCHAR(200) = ''
	,@Body NVARCHAR(max) = ''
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
	,@TotalRecipientsCount INT = NULL
	,@ExcludeUnengagedContacts BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdTagGroupsNames VARCHAR(max) = ''
		,@TempIdAgent VARCHAR(30)
		,@MainIdCampaign INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdAppUserContext INT
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE authenticationtoken = @AuthenticationToken
		AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountgroup = @IdAccountGroup
	AND IdAccount = @IdAccount

	SET @MainIdCampaign = @IdCampaign

	IF (
		@IdWebsite = 180
		AND @FromAddress LIKE '%concierge@gabrielstechnology.com%'
		)
	BEGIN
		SET @ReplyToAddress = 'concierge@gabrielstechnology.com'
	END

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

				Select @IdAppUserContext=IdAppUserContext
						FROM dbo.vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND (
								@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
								OR AccountHierarchy LIKE @AccountHierarchy + '%'
								)
							AND IdAgent = @TempIdAgent
							AND Active = 'Y'
							AND DefaultContext = 1
				
				IF @IdAppUserContext IS NOT NULL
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
						,IdAppUserContext
						)
					SELECT IdCampaignType
						,NAME
						,Active
						,DateCreated
						,CreatedBy
						,IdAccountGroup
						,IdAppuser
						,IdAccount
						,@IdAppUserContext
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
					,TotalRecipientsCount
					,ExcludeUnengagedContacts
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
					,@TotalRecipientsCount
					,ISNULL(@ExcludeUnengagedContacts, 0)
				FROM #MultipleDrips a
				INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent
					AND b.idaccountgroup = @IdAccountGroup
					AND b.DefaultContext = 1
					AND (
						dbo.Udf_crm_getprimaryaccount(b.idaccountgroup, b.idaccount) = @IdAccount
						OR AccountHierarchy LIKE @AccountHierarchy + '%'
						)
					AND a.IdNo = @MinId

			DECLARE @IdDripEmail INT = SCOPE_IDENTITY();

			EXEC usp_CRM_Redis_AddDripEmail @IdDripEmail

			SET @MinId = @MinId + 1
			SET @IdCampaign = 0
			SET @IdAppUserContext = NULL
		END
	END
	ELSE
	BEGIN
		
		DECLARE @CheckForCireCorpIdWebsite INT

			SET @CheckForCireCorpIdWebsite = (
					SELECT TOP 1 ClientIdWebsite
					FROM Cache_ParentAccounts
					WHERE AccountHierarchy IN (
							SELECT AccountHierarchy
							FROM Campaign
							WHERE IdCampaign = @IdCampaign
								AND IdCampaignType = 100
							)
					)

			IF (@CheckForCireCorpIdWebsite = 170)
			BEGIN
				SET @FromAddress= 'Christie''s International Real Estate Client Services <clientservices@christiesrealestate.com>'
				SET @ReplyToAddress= 'clientservices@christiesrealestate.com'
			END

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
			,TotalRecipientsCount
			,ExcludeUnengagedContacts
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
			,@TotalRecipientsCount
			,ISNULL(@ExcludeUnengagedContacts, 0)
			)

	DECLARE @Id INT = SCOPE_IDENTITY();

	EXEC usp_CRM_Redis_AddDripEmail @Id

	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_PushDripCampaignQueue
	TO [crm]