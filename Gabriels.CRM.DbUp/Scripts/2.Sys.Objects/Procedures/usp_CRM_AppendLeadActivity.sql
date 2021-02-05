SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AppendLeadActivity] @IdLead INT = NULL
	,@IdLeadContact INT = NULL
	,-- use @IdLeadContact to identify the lead for this activity if @IdLead is not available
	@ActivityType INT
	,@IdAgent NVARCHAR(50)
	,@IdRecord NVARCHAR(50) = ''
	,@Comments NVARCHAR(MAX)
	,@IdContact INT = NULL
	,-- which particular children contact is being contacted.
	@IdAccount INT = NULL
	,@IdAccountGroup INT = NULL
	,@IdWebsite INT = NULL
	,@IdAppUser INT = NULL
	,@ActivityTypeQuestionAnswerTVP ActivityTypeQuestionAnswerTVP READONLY
	,@AddedInUI BIT = 0
	,@IdContactTypeGroups VARCHAR(MAX) = ''
AS
BEGIN
	------------------------------------------------------------------------------------------------------
	-- Temp Variables
	------------------------------------------------------------------------------------------------------
	DECLARE @ActivityDate DATETIME = GETDATE()
		,@IdLeadActivity INT
		,@IdLaunchStatus INT
		,@Subject VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@DefaultFrom VARCHAR(1000)
		,@DefaultCC VARCHAR(1000)
		,@DefaultBCC VARCHAR(1000)
		,@IdContactPrimary INT
		,@ChildEmailList VARCHAR(MAX)
		,@ActivityComments AS VARCHAR(200)
		,@IdEmailTemplate INT
		,@EventName VARCHAR(200)
		,@AuthenticationToken VARCHAR(200)
		,@FlagIsCustomer INT = 0
		,@BetaSiteURL VARCHAR(500)
		,@IdDripMarketingWorkflow INT
		,@ContactEmails VARCHAR(max)
		,@AgentName VARCHAR(MAX)
		,@Email VARCHAR(MAX)
		,@clientname VARCHAR(MAX)
		,@ClientPlatformCount INT = 1
		,@IdActivityTypeCallPartnerCheckIn INT

	------------------------------------------------------------------------------------------------------
	-- Get IdLead
	------------------------------------------------------------------------------------------------------
	IF @IdLead IS NULL
	BEGIN
		SELECT @IdLead = IdLead
		FROM dbo.Lead
		WHERE IdContact = @IdLeadContact

		IF @IdLead IS NULL
		BEGIN
			SELECT @IdLead = IdLead
			FROM dbo.Lead
			WHERE IdContact IN (
					SELECT IdParentContact
					FROM dbo.Contact
					WHERE IdContact = @IdLeadContact
					)
		END
	END

	IF ISNULL(@IdContact, 0) <= 0
		SELECT @IdContact = IdContact
		FROM Lead WITH (NOLOCK)
		WHERE IdLead = @IdLead

	

	------------------------------------------------------------------------------------------------------
	-- Update Lead
	------------------------------------------------------------------------------------------------------
	IF @IdLead IS NOT NULL AND EXISTS(SELECT TOP 1 1 FROM dbo.Contact WHERE IdContact = @IdContact AND Active = 1)
	BEGIN
		DECLARE @CurrentStatus AS INT

		--------------------------------------
		-- Get Lead Info
		--------------------------------------
		IF @IdAccountGroup IS NULL
			OR @IdAccount IS NULL
			SELECT @IdAccountGroup = IdAccountGroup
				,@IdAccount = IdAccount
				,@CurrentStatus = IdContactStatus
			FROM dbo.Contact
			WHERE IdContact = @IdContact

		IF @IdWebsite IS NULL
			SELECT @IdWebsite = IdWebsite
			FROM dbo.Cache_ParentAccounts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

		IF @CurrentStatus = (
				SELECT IdContactStatus
				FROM Configuration_ContactStatus WITH (NOLOCK)
				WHERE NAME = 'Customer - Both'
				)
			SET @ClientPlatformCount = 2

		--------------------------------------
		-- GTS CRM - Presentation Rules
		--------------------------------------
		IF @IdWebsite = 434
		BEGIN
			IF ISNULL(@IdAppUser, '') = ''
				AND @IdWebsite = 434
				SELECT @IdAppUser = IdAppuser
				FROM dbo.vw_AppUser_AppUserContexts
				WHERE IdAgent = @IdAgent
					AND IdAccountGroup = @IdAccountGroup
					AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount

			----GTS Specific
			IF ISNULL(@IdAppUser, '') = ''
				AND @IdWebsite = 434
				SET @IdAppUser = 32

			--CLM-1099 - For GTS CRM, if a presentation was already delivered to the lead for that category (i.e. "Affinity" or "Xcelerate")
			--change the activity type to "Presentation Delivered - Additional" instead of "Presentation Delivered"
			IF @ActivityType = 110
				AND EXISTS (
					SELECT *
					FROM LeadActivity
					WHERE IdLead = @IdLead
						AND IdRecord = @IdRecord
						AND ActivityType = @ActivityType
					)
			BEGIN
				SET @ActivityType = 115
			END

			--CLM-1095 - Incorporating Xcelerate - Activity Types
			IF ISNULL(@IdRecord, '') <> ''
				AND @ActivityType >= 100
				AND @ActivityType < 1000
			BEGIN
				SET @Comments = ISNULL(@Comments, '') + '--[PRODUCT] ' + @IdRecord
			END

			IF @ActivityType = 100
				AND @CurrentStatus < 1000 ---------Presentation Delivered
			BEGIN
				EXEC usp_GTS_PresentationScheduledNotification @IdLead = @IdLead
			END

			-------------------------------------------
			--Update lead status to "Customer - Active"
			-------------------------------------------
			IF @ActivityType = 2750 ---(Site Launch Activity Type)
			BEGIN
				UPDATE dbo.Contact
				SET IdContactStatus = 1000 ---(Customer - Active)
				WHERE IdContact = @IdContact
			END

			IF @ActivityType = 401 --(Agreements Sent)
			BEGIN
				UPDATE dbo.Contact
				SET IdContactStatus = 180 --(Agreements Delivered)
				WHERE IdContact = @IdContact
					AND IdContactStatus < 1000
			END

			IF @IdWebsite = 434
				AND @ActivityType = 2750
				AND @CurrentStatus >= 1000
			BEGIN
				EXEC [usp_GTS_SiteLaunchAnnoucement] @IdLead = @IdLead
					,@IdAgent = @IdAgent
			END

			---https://workflow.gabriels.net/browse/CLM-2477
			IF (
					@ActivityType = 404
					AND @CurrentStatus = 10
					)
				OR @ActivityType = 405
				OR @ActivityType = 406
			BEGIN
				SET @IdDripMarketingWorkflow = CASE 
						WHEN @ActivityType = 404
							THEN 1058
						WHEN @ActivityType = 405
							THEN 1056
						WHEN @ActivityType = 406
							THEN 1057
						END

				IF EXISTS (
						SELECT *
						FROM dbo.DripMarketingWorkflow
						WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						)
				BEGIN
					EXEC usp_CRM_CreateCampaign_DripMarketing @IdContact = @IdContact
						,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						,@CreatedBy = 'CRM Auto Create'
						,@DripIncludeChildrenContactsOnly = 'Y'
						,@IdAppUser = @IdAppUser
				END

				UPDATE dbo.Contact
				SET IdContactStatus = CASE 
						WHEN @ActivityType = 404
							THEN 130
						WHEN @ActivityType = 405
							THEN 120
						WHEN @ActivityType = 406
							THEN 110
						END
				WHERE IdContact = @IdContact
			END

			----https://workflow.gabriels.net/browse/CLM-2760
			----GTS CRM - Partner Check Up Email Templates
			IF @ActivityType IN (
					2100
					,2110
					,2120
					,2130
					,2140
					)
			BEGIN
				SET @IdEmailTemplate = CASE 
						WHEN @ActivityType = 2100
							THEN 285
						WHEN @ActivityType = 2110
							THEN 286
						WHEN @ActivityType = 2120
							THEN 287
						WHEN @ActivityType = 2130
							THEN 288
						WHEN @ActivityType = 2140
							THEN 290
						END

				IF EXISTS (
						SELECT *
						FROM dbo.EmailTemplate
						WHERE IdEmailTemplate = @IdEmailTemplate
							AND Active = 'Y'
						)
				BEGIN
					SELECT a.idcontact
						,a.FirstName + ' ' + a.LastName AS 'Name'
						,c.email
						,con.NAME 'Tag'
					INTO #tempcontact
					FROM dbo.Contact a
					INNER JOIN Contacttag b ON a.IdContact = b.IdContact
					INNER JOIN Configuration_tags con ON b.IdTag = con.IdTag
					INNER JOIN Contactemails c ON a.IdContact = b.IdContact
						AND c.[primary] = 1
					WHERE idparentcontact = @IdContact
						AND a.IdAccountGroup = @IdAccountGroup
						AND a.IdAccount = @IdAccount
						AND b.Tag = 'CHK'
						AND b.Active = 1
						AND a.active = 1

					IF EXISTS (
							SELECT 1
							FROM #tempcontact
							)
					BEGIN
						SET @ContactEmails = STUFF((
									SELECT ',' + convert(VARCHAR(10), idcontact)
									FROM #tempcontact
									FOR XML PATH('')
									), 1, 1, '')

						SELECT @clientname = FirstName + ' ' + LastName
						FROM dbo.Contact c
						WHERE IdContact = @idcontact

						SELECT @Email = Email
							,@AuthenticationToken = AuthenticationToken
							,@AgentName = CASE 
								WHEN RecordType = 3
									THEN 'Admin'
								ELSE ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName, '') + ' ' + ISNULL(Ap.LastName, ''))), 'Admin')
								END
						FROM dbo.vw_AppUser_AppUserContexts ap
						WHERE IdAppUser = @IdAppUser 
							AND DefaultContext = 1

						-------------------------------------------------------------------------------------------------------------------------------
						--- Replace Template Token Values
						-------------------------------------------------------------------------------------------------------------------------------
						SELECT @subject = subject
							,@Body = Body
						FROM dbo.EmailTemplate
						WHERE IdEmailTemplate = @IdEmailTemplate

						SELECT @Body = REPLACE(@Body, '{{AgentName}}', @AgentName)

						SELECT @Body = REPLACE(@Body, '{{ContactFirstName}}', @clientname)

						----------------------------------------------------------------------------------------------------------------------------------------------
						---Sending Email
						----------------------------------------------------------------------------------------------------------------------------------------------
						INSERT INTO Queue_DripEmail (
							IdContacts
							,IdStatusGroups
							,IdTagGroups
							,IdContactTypeGroups
							,AuthenticationToken
							,IdCampaign
							,ActivityComments
							,Subject
							,Body
							,CCAddress
							,BCCAddress
							,ReplyToAddress
							,IdRecords
							,ProcessStatus
							,IncludeChildrenContactsOnly
							,ScheduledDateTime
							,IdLeadTypeGroups
							,FromAddress
							,IdDripMarketingWorkflowTask
							,DateCreated
							)
						VALUES (
							@ContactEmails
							,''
							,''
							,''
							,@AuthenticationToken
							,0
							,@subject
							,@subject
							,@Body
							,''
							,''
							,''
							,''
							,(
								SELECT IdEmailProcessStatus
								FROM Configuration_EmailProcessStatus
								WHERE [NAME] = 'ReadyToProcess'
								)
							,'N'
							,''
							,''
							,@AgentName + ' <' + @Email + '>'
							,''
							,getdate()
							)

						DECLARE @IdDripEmail INT = SCOPE_IDENTITY();

						EXEC usp_CRM_Redis_AddDripEmail @IdDripEmail
					END
				END
			END
		END

		--------------------------------------
		-- GTS CRM - Get Customer Info
		--------------------------------------
		--Trigger only on Dev and GTS environments
		IF (
				dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') IN (
					'Development'
					,'GTS'
					)
				)
		BEGIN
			--Does Lead exist in GTS_CustomerInfo?
			SELECT @FlagIsCustomer = 1
				,@BetaSiteURL = ISNULL(BetaSiteURL, '')
			FROM GTS_CustomerInfo
			WHERE IdLead = @IdLead

			--Otherwise, is Lead marked with a Customer related status?
			IF ISNULL(@FlagIsCustomer, 0) = 0
			BEGIN
				SELECT @FlagIsCustomer = 1
				FROM dbo.Contact
				WHERE IdContact = @IdContact
					AND IdContactStatus IN (
						1000
						,1100
						,1200
						)
			END

			--Get Launch Status
			SELECT @IdLaunchStatus = IdLaunchStatus
			FROM dbo.GTS_CustomerLaunchStatus
			WHERE ActivityType = @ActivityType

			--If Launch Status is "Beta Site Delivered", there must be a Beta Site URL defined. Otherwise, stop everything.
			IF @FlagIsCustomer = 1
				AND @IdLaunchStatus = 200
				AND ISNULL(@BetaSiteURL, '') = ''
			BEGIN
				RETURN - 1
			END

			IF @ActivityType IN (
					410
					,411
					,412
					)
				AND EXISTS (
					SELECT 1
					FROM dbo.LeadActivity
					WHERE IdLead = @IdLead
						AND ActivityType = @ActivityType
					)
			BEGIN
				RETURN - 1
			END
		END

		--------------------------------------
		-- Update Lead Activity
		--------------------------------------
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_ActivityLogTag_Mapping
				WHERE IdWebsite = @IdWebsite
					AND ActivityType = @ActivityType
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM dbo.Lead
				WHERE IdLead = @IdLead
					AND LeadFlag = 'Company Lead'
				)
		BEGIN
			INSERT INTO dbo.ContactTag (
				IdContact
				,IdTag
				,Active
				)
			SELECT @IdContact
				,CM.IdTag
				,1
			FROM dbo.Configuration_ActivityLogTag_Mapping CM
			LEFT JOIN dbo.ContactTag CT ON CT.IdContact = @IdContact
				AND CT.IdTag = CM.IdTag
				AND CT.Active = 1
			WHERE CM.IdWebsite = @IdWebsite
				AND CM.ActivityType = @ActivityType
				AND CT.IdTag IS NULL

			IF @@ROWCOUNT > 0
				SELECT @Comments = [Name] + ' Tag Added. ' + ISNULL(@Comments, '')
				FROM dbo.Configuration_Tags CT
				INNER JOIN dbo.Configuration_ActivityLogTag_Mapping CM ON CM.IdTag = CT.IdTag
				WHERE CM.IdWebsite = @IdWebsite
					AND CM.ActivityType = @ActivityType

			INSERT INTO dbo.LeadActivity (
				IdLead
				,ActivityType
				,IdAgent
				,DateCreated
				,Comments
				,IdContact
				,IdRecord
				,IdAppUser
				)
			VALUES (
				@IdLead
				,-- IdLead - int
				@ActivityType
				,-- ActivityType - int
				@IdAgent
				,-- IdAgent - nvarchar(50)
				@ActivityDate
				,-- DateCreated - datetime
				@Comments
				,-- Comments - nvarchar(max)
				@IdContact
				,@IdRecord
				,@IdAppUser
				)
		END
		ELSE
		BEGIN
			INSERT INTO dbo.LeadActivity (
				IdLead
				,ActivityType
				,IdAgent
				,DateCreated
				,Comments
				,IdContact
				,IdRecord
				,IdAppUser
				)
			VALUES (
				@IdLead
				,-- IdLead - int
				@ActivityType
				,-- ActivityType - int
				@IdAgent
				,-- IdAgent - nvarchar(50)
				@ActivityDate
				,-- DateCreated - datetime
				@Comments
				,-- Comments - nvarchar(max)
				@IdContact
				,@IdRecord
				,@IdAppUser
				)
		END

		SET @IdLeadActivity = SCOPE_IDENTITY()

		IF ISNULL(@IdAppUser, 0) > 0
			AND EXISTS (
				SELECT TOP 1 1
				FROM Lead
				WHERE IdLead = @IdLead
					AND LeadFlag = 'Company Lead'
				)
			EXEC usp_CRM_LeadActivity_Notification @IdAccountGroup = @IdAccountGroup
				,@IdAccount = @IdAccount
				,@IdActivity = @IdLeadActivity
				,@IdContact = @IdContact

		SELECT @IdActivityTypeCallPartnerCheckIn = ActivityType
		FROM ActivityType
		WHERE [Description] = 'Call - Partner Check In'

		IF @IdActivityTypeCallPartnerCheckIn = @ActivityType
		BEGIN
			INSERT INTO ActivityType_Questions_Answers (
				IdActivityTypeQuestion
				,Answer
				,IdLeadActivity
				,DateCreated
				)
			SELECT IdActivityTypeQuestion
				,Answer
				,@IdLeadActivity
				,GETDATE()
			FROM @ActivityTypeQuestionAnswerTVP
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_ActivityTypeStatusUpdateMapping WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdActivityType = @ActivityType
					AND ISNULL(ClientPlatFormUsageCount, @ClientPlatformCount) = @ClientPlatformCount
				)
		BEGIN
			UPDATE Contact
			SET IdContactStatus = (
					SELECT IdContactStatus
					FROM Configuration_ActivityTypeStatusUpdateMapping WITH (NOLOCK)
					WHERE IdWebsite = @IdWebsite
						AND IdActivityType = @ActivityType
						AND ISNULL(ClientPlatFormUsageCount, @ClientPlatformCount) = @ClientPlatformCount
					)
			WHERE IdContact = @IdContact
		END

		--------------------------------------
		-- Automated Lead Status Updates
		--------------------------------------
		IF @IdWebsite = 434
		BEGIN
			--------------------------------------
			-- Automated Lead Status Updates
			--------------------------------------
			IF @ActivityType < 1000
				AND @ActivityType <> 40
				AND @CurrentStatus < 1000 -- Only move lead to engaged if it is a user event.
			BEGIN
				UPDATE dbo.Contact
				SET IdContactStatus = CASE --WHEN @ActivityType IN(20,21) AND IdContactStatus IN(10) THEN 145--Called Conversation/Called Conversation With Decision Maker(Engage)
						WHEN @ActivityType = 100
							AND IdContactStatus NOT IN (
								160
								,170
								,180
								)
							THEN 150 --Presentation Scheduled
						WHEN @ActivityType = 110
							AND IdContactStatus NOT IN (
								170
								,180
								,190
								)
							THEN 160 --Presentation Delivered
						WHEN @ActivityType = 300
							AND IdContactStatus <> 190
							THEN 180 --Contract Sent(In The Queue)
								--WHEN IdContactStatus = 10 THEN 145--Engage Status
						ELSE IdContactStatus
						END
				WHERE IdContact = @IdContact
			END
		END

		IF @IdWebsite <> 434
		BEGIN
			IF @ActivityType < 1000
				AND @ActivityType <> 40
				AND @Comments <> 'Automated My Portfolio User Converted to Lead'
				AND @Comments <> 'Automated Lead Reassignment - Marked as Cold by Agent' ----KUPER-409
				AND @AddedInUI <> 1
				-- Only move lead to engaged if it is a user event.
			BEGIN
				--Rule 3: Activity Type "Lead Assigned", move to Status "New"
				--Rule 1: Website not Decker Bullock & Status "New", move to Status "Engage"
				--Rule 2: Website Decker Bullock & Status "New", move to Status "Contacted"
				DECLARE @IdContactStatus INT

				IF @ActivityType = 1
					SET @IdContactStatus = 10
				ELSE
					SET @IdContactStatus = CASE 
							WHEN @IdWebsite = 288
								THEN 21
							END --- ELSE 20 END

				IF EXISTS (
						SELECT *
						FROM dbo.Contact
						WHERE IdContact = @IdContact
							AND IdContactStatus = 10
						)
					OR @ActivityType = 1
				BEGIN
					DECLARE @ContactStatusName VARCHAR(200)

					SELECT @ContactStatusName = NAME
					FROM dbo.Configuration_ContactStatus
					WHERE IdContactStatus = @IdContactStatus

					UPDATE dbo.Contact
					SET IdContactStatus = @IdContactStatus
					WHERE IdContact = @IdContact
						AND IdContactStatus <> @IdContactStatus

					IF @@ROWCOUNT > 0
						EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
							,@IdLeadContact = @IdContact
							,@ActivityType = 40
							,@IdAgent = @IdAgent
							,@IdRecord = ''
							,@Comments = @ContactStatusName
							,@IdContact = @IdContact
				END
			END
		END

		--------------------------------------
		-- Update Lead Activity Date
		--------------------------------------
		IF @ActivityType <> 1140 -----Not equal to Lead Compliance activity
			UPDATE dbo.Lead
			SET DateLastActive = @ActivityDate
			WHERE IdLead = @IdLead

		IF @ActivityType IN (
				1
				,1000
				)
			UPDATE dbo.Lead
			SET DateAssigned = GETDATE()
			WHERE IdLead = @IdLead

		--------------------------------------
		-- Update Launch Status (GTS-Specific)
		--------------------------------------
		--Trigger only on Dev and GTS environments
		IF (
				dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') IN (
					'Development'
					,'GTS'
					)
				)
		BEGIN
			--If Lead is a Customer and we have a new higher-level Launch Status, update the Customer with the new Launch Status
			IF @IdLaunchStatus IS NOT NULL
				AND NOT EXISTS (
					SELECT *
					FROM GTS_CustomerLaunch
					WHERE IdLead = @IdLead
						AND IdLaunchStatus >= @IdLaunchStatus
					)
			BEGIN
				EXEC usp_GTS_UpdateCustomerLaunchStatus @IdLead = @IdLead
					,@IdLaunchStatus = @IdLaunchStatus
					,@DateCreated = @ActivityDate
					,@TriggerDripCampaign = 1
					,@CreatedBy = @IdAgent
			END
		END

		--------------------------------------
		-- Update Signatures
		--------------------------------------
		----Update two related signatures (Lead + Agent, Lead + No Agent)
		----IF (@IdAccountGroup IS NOT NULL
		--		AND @IdAccount IS NOT NULL)
		--	BEGIN
		--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)	+ '^' + CONVERT(VARCHAR,@IdAccountGroup),
		--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount) + '^' + CONVERT(VARCHAR,@IdAccount),
		--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^',
		--				@IdCacheTypeList VARCHAR(MAX) = '100^100',
		--				@SignatureList VARCHAR(MAX)= CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
		--		EXEC usp_Utility_UpdateCacheSignatureList
		--				@IdAccountGroupList = @IdAccountGroupList,
		--				@IdAccountList = @IdAccountList,
		--				@IdAgentList = @IdAgentList,
		--				@IdCacheTypeList = @IdCacheTypeList,
		--				@SignatureList = @SignatureList
		--	END
		--------------------------------------
		-- GTS CRM - Email After Presentation Delivered
		--------------------------------------		
		IF @IdWebsite = 434
			AND @ActivityType = 110
		BEGIN
			SELECT @IdEmailTemplate = a.IdEmailTemplate
				,@EventName = b.NAME
			FROM dbo.EventTemplateAssociation a
			INNER JOIN dbo.EventType b ON a.IdEventType = b.IdEventType
			INNER JOIN dbo.EmailTemplate c ON a.IdEmailTemplate = c.IdEmailTemplate
			WHERE a.IdEventType = 100
				AND a.IdAccount = @IdAccount
				AND a.IdAccountGroup = @IdAccountGroup

			IF @IdEmailTemplate IS NOT NULL
				AND NOT EXISTS (
					SELECT *
					FROM dbo.LeadActivity
					WHERE IdLead = @IdLead
						AND ActivityType = 110
						AND IdLeadActivity <> @IdLeadActivity
					) -- Added to avoid duplicated notice on the same lead
			BEGIN
				--Get Email Template
				SELECT @Subject = [Subject]
					,@Body = Body
					,@DefaultFrom = DefaultFrom
					,@DefaultCC = DefaultCC
					,@DefaultBCC = DefaultBCC
				FROM dbo.EmailTemplate
				WHERE IdEmailTemplate = @IdEmailTemplate

				--Set Comment
				SET @ActivityComments = '[Event Template] - ' + @EventName

				--Get Authentication Key
				SELECT @AuthenticationToken = AuthenticationToken
				FROM dbo.vw_AppUser_AppUserContexts
				WHERE IdAccount = @IdAccount
					AND IdAccountGroup = @IdAccountGroup
					AND RecordType = 3

				--Get Office Level IdContact
				SELECT @IdContactPrimary = ISNULL(IdContact, @IdLeadContact)
				FROM Lead
				WHERE IdLead = @IdLead
					--Get Agent Level Emails
					;

				WITH #ChildEmails
				AS (
					SELECT DISTINCT Email
					FROM Contact
					WHERE IdParentContact = @IdContactPrimary
					)
				SELECT @ChildEmailList = STUFF((
							SELECT ',' + Email
							FROM #ChildEmails
							ORDER BY Email
							FOR XML PATH('')
								,TYPE
							).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')

				--Add Agent Emails to CC List
				SET @DefaultCC = CASE 
						WHEN ISNULL(@DefaultCC, '') <> ''
							THEN @DefaultCC + ISNULL(',' + @ChildEmailList, '')
						ELSE @ChildEmailList
						END

				--Queue Email
				EXEC dbo.usp_Utility_PushDripCampaignQueue @IdContacts = @IdContactPrimary
					,-- varchar(max)
					@IdStatusGroups = ''
					,-- varchar(max)
					@IdTagGroups = ''
					,-- varchar(max)
					@IdLeadTypeGroups = ''
					,-- varchar(max)
					@IdContactTypeGroups = ''
					,-- varchar(max)
					@IncludeChildrenContactsOnly = 'N'
					,-- char(1)
					@AuthenticationToken = @AuthenticationToken
					,-- varchar(500)
					@IdCampaign = 0
					,--Identity of Campaign , -- int
					@ActivityComments = @ActivityComments
					,-- varchar(max)
					@Subject = @Subject
					,-- varchar(200)
					@Body = @Body
					,-- varchar(max)
					@FromAddress = @DefaultFrom
					,@CCAddress = @DefaultCC
					,-- varchar(4000)
					@BCCAddress = @DefaultBCC -- varchar(4000)
			END
		END
	END

	RETURN @IdLeadActivity
END
GO

GRANT EXEC
	ON usp_CRM_AppendLeadActivity
	TO CRM
GO