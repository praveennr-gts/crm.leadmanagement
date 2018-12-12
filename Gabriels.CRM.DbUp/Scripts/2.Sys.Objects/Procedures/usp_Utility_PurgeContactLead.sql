SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_PurgeContactLead') IS NOT NULL
	DROP PROCEDURE usp_Utility_PurgeContactLead
GO

CREATE PROCEDURE [dbo].[usp_Utility_PurgeContactLead] @RecordType VARCHAR(50) = 'Contact'
	,@IdRecord INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-------------------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	-------------------------------------------------------------------------------------------------------------------------------
	DECLARE @IdContact INT = - 1
		,@IdLead INT = - 1
		,@IdPurgeContact INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdLeadList VARCHAR(MAX)
		,@IdCampaignList VARCHAR(MAX)
		,@Message VARCHAR(MAX)
		,@FlagRecordExists BIT = 0

	-------------------------------------------------------------------------------------------------------------------------------
	-- Identify Contact / Lead Details
	-------------------------------------------------------------------------------------------------------------------------------
	IF @RecordType = 'Contact'
	BEGIN
		SET @IdContact = @IdRecord
	END
	ELSE IF @RecordType = 'Lead'
	BEGIN
		SET @IdLead = @IdRecord
	END

	-------------------------------------------------------------------------------------------------------------------------------
	-- Get Contact Details
	-------------------------------------------------------------------------------------------------------------------------------
	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@IdAgent = ISNULL(a.IdAgent, '')
		,@FlagRecordExists = 1
	FROM dbo.Contact a
	LEFT JOIN dbo.Lead b ON a.IdContact = b.IdContact
	WHERE a.IdContact = @IdContact
		OR b.IdLead = @IdLead

	IF @FlagRecordExists = 0
	BEGIN
		SELECT @FlagRecordExists = 1
		FROM dbo.Lead
		WHERE IdLead = @IdLead
	END

	-------------------------------------------------------------------------------------------------------------------------------
	-- Identify Purge IdLeads
	-------------------------------------------------------------------------------------------------------------------------------
	SELECT @IdPurgeContact = ISNULL(MAX(IdPurgeContact), 0) + 1
	FROM Log_PurgeContact

	-------------------------------------------------------------------------------------------------------------------------------
	-- Record Doesn't Exist
	-------------------------------------------------------------------------------------------------------------------------------
	IF @FlagRecordExists = 0
	BEGIN
		INSERT INTO Log_PurgeContact (
			IdPurgeContact
			,LogDateTime
			,RecordType
			,IdRecord
			,Result
			,LogMessage
			)
		SELECT IdPurgeContact = @IdPurgeContact
			,LogDateTime = GETDATE()
			,RecordType = @RecordType
			,IdRecord = @IdRecord
			,Result = 'Failed'
			,LogMessage = @RecordType + ' does not exist'
	END
			-------------------------------------------------------------------------------------------------------------------------------
			-- Record Exists
			-------------------------------------------------------------------------------------------------------------------------------
	ELSE
	BEGIN
		---------------------------------------------------------------------------------------------------------
		-- Identify Purge IdLeads
		---------------------------------------------------------------------------------------------------------
		SELECT DISTINCT IdLead
		INTO #LeadsToPurge
		FROM Lead
		WHERE IdContact = @IdContact
			OR IdLead = @IdLead

		SET @IdLeadList = STUFF((
					SELECT ', ' + CONVERT(VARCHAR, IdLead)
					FROM #LeadsToPurge
					ORDER BY IdLead
					FOR XML PATH('')
					), 1, 2, '')

		---------------------------------------------------------------------------------------------------------
		-- Identify Purge IdCampaigns
		---------------------------------------------------------------------------------------------------------
		SELECT DISTINCT IdCampaign
		INTO #CampaignsToPurge
		FROM Campaign a
		WHERE EXISTS (
				SELECT *
				FROM #LeadsToPurge
				WHERE IdLead = a.IdLead
				)

		SET @IdCampaignList = STUFF((
					SELECT ', ' + CONVERT(VARCHAR, IdCampaign)
					FROM #CampaignsToPurge
					ORDER BY IdCampaign
					FOR XML PATH('')
					), 1, 2, '')

		---------------------------------------------------------------------------------------------------------
		-- Try Block
		---------------------------------------------------------------------------------------------------------
		BEGIN TRY
			BEGIN TRANSACTION --Begin Transaction Here

			--------------------------------------------
			-- Archive IdCampaign Dependencies
			--------------------------------------------
			INSERT INTO Archive_CalendarEvent (
				IdPurgeContact
				,DateArchived
				,IdCalendarEvent
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,IdEventStatus
				,IdEventType
				,Title
				,[Description]
				,IsPrivate
				,IsAllDay
				,StartDate
				,EndDate
				,IdLead
				,--IdContact, 
				DateCreated
				,IdCampaign
				,IdDripMarketingWorkflowTask
				,IdAppUser
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCalendarEvent
				,0
				,0
				,'0'
				,IdEventStatus
				,IdEventType
				,Title
				,[Description]
				,IsPrivate
				,IsAllDay
				,StartDate
				,EndDate
				,IdLead
				,--IdContact, 
				DateCreated
				,IdCampaign
				,IdDripMarketingWorkflowTask
				,IdAppUser
			FROM CalendarEvent a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)
				OR EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			-- OR IdContact = @IdContact // Removed on 9/2/2016 based on Conf Call
			INSERT INTO Archive_CalendarRecurringEvent (
				IdPurgeContact
				,DateArchived
				,IdRecurringEvent
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,IdEventType
				,Title
				,Description
				,IsPrivate
				,IsAllDay
				,IsRepeating
				,RepeatDays
				,StartDate
				,EndDate
				,StartTime
				,EndTime
				,IdLead
				,DateCreated
				,RepeatType
				,--IdContact,
				recurringEventStatus
				,Active
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdRecurringEvent
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,IdEventType
				,Title
				,Description
				,IsPrivate
				,IsAllDay
				,IsRepeating
				,RepeatDays
				,StartDate
				,EndDate
				,StartTime
				,EndTime
				,IdLead
				,DateCreated
				,RepeatType
				,--IdContact,
				recurringEventStatus
				,Active
			FROM CalendarRecurringEvent a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			-- OR IdContact = @IdContact // Removed on 9/2/2016 based on Conf Call
			INSERT INTO Archive_Campaign (
				IdPurgeContact
				,DateArchived
				,IdCampaign
				,IdCampaignType
				,Name
				,IdLead
				,Active
				,DateCreated
				,CreatedBy
				,IdListing
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaign
				,IdCampaignType
				,Name
				,IdLead
				,Active
				,DateCreated
				,CreatedBy
				,IdListing
			FROM Campaign a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)
				OR EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Campaign_DripMarketing (
				IdPurgeContact
				,DateArchived
				,IdCampaign
				,IdDripMarketingWorkflow
				,StartDate
				,Sequence
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaign
				,IdDripMarketingWorkflow
				,StartDate
				,Sequence
			FROM Campaign_DripMarketing a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			INSERT INTO Archive_Campaign_ListingSearch (
				IdPurgeContact
				,DateArchived
				,IdCampaign
				,Frequency
				,SearchRegionId
				,SearchAddress
				,SearchKeyword
				,SearchPropertyType
				,SearchLifeStyle
				,SearchChannel
				,SearchBedroom
				,SearchBathroom
				,SearchPriceMin
				,SearchPriceMax
				,OpenHouse
				,DataSourceType
				,SerializedFilters
				,DateProcessed
				,DateReset
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaign
				,Frequency
				,SearchRegionId
				,SearchAddress
				,SearchKeyword
				,SearchPropertyType
				,SearchLifeStyle
				,SearchChannel
				,SearchBedroom
				,SearchBathroom
				,SearchPriceMin
				,SearchPriceMax
				,OpenHouse
				,DataSourceType
				,SerializedFilters
				,DateProcessed
				,DateReset
			FROM Campaign_ListingSearch a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			INSERT INTO Archive_Campaign_MassEmail (
				IdPurgeContact
				,DateArchived
				,IdCampaign
				,PreviewEmailSubject
				,PreviewEmailHTML
				,PublicAccessToken
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaign
				,PreviewEmailSubject
				,PreviewEmailHTML
				,PublicAccessToken
			FROM Campaign_MassEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			INSERT INTO Archive_CampaignEmail (
				IdPurgeContact
				,DateArchived
				,IdCampaignEmail
				,IdCampaign
				,IdContact
				,IdRecords
				,DateCreated
				,ValidationGuid
				,ValidationStatus
				,DateValidated
				,IdMessage
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaignEmail
				,IdCampaign
				,IdContact
				,IdRecords
				,DateCreated
				,ValidationGuid
				,ValidationStatus
				,DateValidated
				,IdMessage
			FROM CampaignEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			INSERT INTO Archive_CampaignEmailImpressions (
				IdPurgeContact
				,DateArchived
				,IdCampaignEmailImpression
				,IdCampaignEmail
				,IdCampaign
				,ClickThroughURL
				,DateLogged
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCampaignEmailImpression
				,IdCampaignEmail
				,IdCampaign
				,ClickThroughURL
				,DateLogged
			FROM CampaignEmailImpressions a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			INSERT INTO Archive_Queue_DripEmail (
				IdPurgeContact
				,DateArchived
				,IdDripEmail
				,IdContacts
				,IdStatusGroups
				,IdContactGroups
				,IdTagGroups
				,IdLeadTypeGroups
				,IncludeChildrenContactsOnly
				,AuthenticationToken
				,IdCampaign
				,ActivityComments
				,Subject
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
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdDripEmail
				,IdContacts
				,IdStatusGroups
				,IdContactGroups
				,IdTagGroups
				,IdLeadTypeGroups
				,IncludeChildrenContactsOnly
				,AuthenticationToken
				,IdCampaign
				,ActivityComments
				,Subject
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
			FROM Queue_DripEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			--OR ((',' + a.IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR,@IdContact) + ',%'))
			--------------------------------------------
			-- Archive IdLead Dependencies
			--------------------------------------------
			INSERT INTO Archive_Billing_ContractTerms (
				IdPurgeContact
				,DateArchived
				,IdLead
				,FieldName
				,FieldLabel
				,FieldValue
				,FeeSetup
				,FeeMonthly
				,Note
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,FieldName
				,FieldLabel
				,FieldValue
				,FeeSetup
				,FeeMonthly
				,Note
			FROM Billing_ContractTerms a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Deal (
				IdPurgeContact
				,DateArchived
				,IdDeal
				,IdAccountGroup
				,IdAccount
				,IdLead
				,IdListing
				,AddressDisplay
				,ListingPrice
				,MLSId
				,ContractPrice
				,ClosingDate
				,IdDealSide
				,IdAgentBuy
				,IdAgentList
				,CommissionBuy
				,CommissionList
				,DateCreated
				,CreatedBy
				,Active
				,IdDealStatus
				,IdDealType
				,PaidDate
				,StartDate
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdDeal
				,IdAccountGroup
				,IdAccount
				,IdLead
				,IdListing
				,AddressDisplay
				,ListingPrice
				,MLSId
				,ContractPrice
				,ClosingDate
				,IdDealSide
				,IdAgentBuy
				,IdAgentList
				,CommissionBuy
				,CommissionList
				,DateCreated
				,CreatedBy
				,Active
				,IdDealStatus
				,IdDealType
				,PaidDate
				,StartDate
			FROM Deal a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_GTS_CustomerDocument (
				IdPurgeContact
				,DateArchived
				,IdLead
				,IdFile
				,IdDocumentType
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,IdFile
				,IdDocumentType
			FROM GTS_CustomerDocument a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_GTS_CustomerInfo (
				IdPurgeContact
				,DateArchived
				,IdLead
				,IdAgent_Sales
				,IdAgent_SIM
				,IdAgent_CSM
				,IdContractTerm
				,IdWebsite
				,BetaSiteUrl
				,ProductionLaunchUrl
				,ImplementationCycle
				,Powering_Affinity
				,Powering_Xcelerate
				,IdAccountGroup
				,AdminGroupId
				,SiteName
				,AdminSiteUrl
				,BetaSiteStatus
				,ImplementationType
				,Implementation_Affinity
				,Implementation_Xcelerate
				,CustomerTier
				,EstimatedLaunchDate
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,IdAgent_Sales
				,IdAgent_SIM
				,IdAgent_CSM
				,IdContractTerm
				,IdWebsite
				,BetaSiteUrl
				,ProductionLaunchUrl
				,ImplementationCycle
				,Powering_Affinity
				,Powering_Xcelerate
				,IdAccountGroup
				,AdminGroupId
				,SiteName
				,AdminSiteUrl
				,BetaSiteStatus
				,ImplementationType
				,Implementation_Affinity
				,Implementation_Xcelerate
				,CustomerTier
				,EstimatedLaunchDate
			FROM GTS_CustomerInfo a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_GTS_CustomerLaunch (
				IdPurgeContact
				,DateArchived
				,IdCustomerLaunch
				,IdLead
				,IdLaunchStatus
				,DateCreated
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdCustomerLaunch
				,IdLead
				,IdLaunchStatus
				,DateCreated
			FROM GTS_CustomerLaunch a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_GTS_CustomerSurvey_AccountHealth (
				IdPurgeContact
				,DateArchived
				,IdLead
				,DateCreated
				,CreatedBy
				,RatingOverall
				,CommentsOverall
				,RatingAffinity
				,CommentsAffinity
				,RatingCustomerService
				,CommentsCustomerService
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,DateCreated
				,CreatedBy
				,RatingOverall
				,CommentsOverall
				,RatingAffinity
				,CommentsAffinity
				,RatingCustomerService
				,CommentsCustomerService
			FROM GTS_CustomerSurvey_AccountHealth a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Lead (
				IdPurgeContact
				,DateArchived
				,IdLead
				,IdWebsite
				,IdContact
				,IdUser
				,IdLeadStatus
				,IdLeadType
				,DateLastActive
				,LeadFlag
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,IdWebsite
				,IdContact
				,IdUser
				,IdLeadStatus
				,IdLeadType
				,DateLastActive
				,LeadFlag
			FROM Lead a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)
				OR IdContact = @IdContact

			INSERT INTO Archive_LeadActivity (
				IdPurgeContact
				,DateArchived
				,IdLeadActivity
				,IdLead
				,ActivityType
				,IdAgent
				,IdRecord
				,DateCreated
				,Comments
				,IdContact
				,IdCampaignEmail
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLeadActivity
				,IdLead
				,ActivityType
				,IdAgent
				,IdRecord
				,DateCreated
				,Comments
				,IdContact
				,IdCampaignEmail
			FROM LeadActivity a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)
				OR IdContact = @IdContact

			INSERT INTO Archive_LeadRecordAssociation (
				IdPurgeContact
				,DateArchived
				,IdLead
				,IdRecord
				,RecordType
				,[Message]
				,RequestDateTime
				,DateCreated
				,ReferrerUrl
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,IdRecord
				,RecordType
				,[Message]
				,RequestDateTime
				,DateCreated
				,ReferrerUrl
			FROM LeadRecordAssociation a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_LeadRouting (
				IdPurgeContact
				,DateArchived
				,IdLead
				,LastActivated
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,LastActivated
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
			FROM Process_LeadRouting a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Mobile_PushNotificationLog (
				IdPurgeContact
				,DateArchived
				,IdLead
				,IdUser
				,[Platform]
				,IdRegistration
				,DateCreated
				,ErrorMessage
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,IdUser
				,[Platform]
				,IdRegistration
				,DateCreated
				,ErrorMessage
			FROM Mobile_PushNotificationLog a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Queue_MobileNotification (
				IdPurgeContact
				,DateArchived
				,IdMobileNotification
				,IdLead
				,IdUser
				,IdMobileNotificationType
				,ProcessStatus
				,DateCreated
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdMobileNotification
				,IdLead
				,IdUser
				,IdMobileNotificationType
				,ProcessStatus
				,DateCreated
			FROM Queue_MobileNotification a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_Queue_EmailNotification (
				IdPurgeContact
				,DateArchived
				,IdNotificationEmail
				,IdNotificationType
				,IdLead
				,IdShowingEvent
				,IdListingAgent
				,Comments
				,ProcessStatus
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdNotificationEmail
				,IdNotificationType
				,IdLead
				,IdShowingEvent
				,IdListingAgent
				,Comments
				,ProcessStatus
			FROM Queue_EmailNotification a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_RecommendedLeadTokens (
				IdPurgeContact
				,DateArchived
				,IdLead
				,RecommendedLeadToken
				,DateCreated
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdLead
				,RecommendedLeadToken
				,DateCreated
			FROM RecommendedLeadTokens a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			INSERT INTO Archive_RecommendedListings (
				IdPurgeContact
				,DateArchived
				,IdRecommendedListing
				,IdLead
				,IdListing
				,IdRecommendedStatus
				,DateCreated
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdRecommendedListing
				,IdLead
				,IdListing
				,IdRecommendedStatus
				,DateCreated
			FROM RecommendedListings a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			--------------------------------------------
			-- Archive IdContact Dependencies
			--------------------------------------------
			INSERT INTO Archive_Contact (
				IdPurgeContact
				,DateArchived
				,IdContact
				,IdParentContact
				,IdContactGroup
				,IdAgent
				,IdAccount
				,IdAccountGroup
				,Name
				,Email
				,Phone
				,ExtraInfo
				,Tag
				,DateCreated
				,Active
				,IdEmailPreference
				,ContactFlag
				)
			SELECT @IdPurgeContact
				,GETDATE()
				,IdContact
				,IdParentContact
				,IdContactGroup
				,IdAgent
				,IdAccount
				,IdAccountGroup
				,Name
				,Email
				,Phone
				,ExtraInfo
				,STUFF((
						SELECT ',' + Ct.Tag
						FROM ContactTag CT
						WHERE CT.IdContact = a.IdContact
							AND ISNULL(CT.Active, 1) = 1
						FOR XML PATH('')
						), 1, 1, '')
				,DateCreated
				,Active
				,SubscribedToEmails
				,ContactFlag
			FROM Contact a
			WHERE IdContact = @IdContact

			--------------------------------------------
			-- Delete IdCampaign Dependencies
			--------------------------------------------
			DELETE a
			FROM CalendarEvent a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)
				OR EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			-- OR IdContact = @IdContact // Removed on 9/2/2016 based on Conf Call
			DELETE a
			FROM CalendarRecurringEvent a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			-- OR IdContact = @IdContact // Removed on 9/2/2016 based on Conf Call
			DELETE a
			FROM Campaign_DripMarketing a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			DELETE a
			FROM Campaign_ListingSearch a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			DELETE a
			FROM Campaign_MassEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			DELETE a
			FROM CampaignEmailImpressions a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			DELETE a
			FROM CampaignEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			DELETE a
			FROM Queue_DripEmail a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)

			--OR ((',' + a.IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR,@IdContact) + ',%'))
			DELETE a
			FROM Campaign a
			WHERE EXISTS (
					SELECT *
					FROM #CampaignsToPurge
					WHERE IdCampaign = a.IdCampaign
					)
				OR EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			--------------------------------------------
			-- Delete IdLead Dependencies
			--------------------------------------------
			DELETE a
			FROM Billing_ContractTerms a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Deal a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM GTS_CustomerDocument a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM GTS_CustomerInfo a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM GTS_CustomerLaunch a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM GTS_CustomerSurvey_AccountHealth a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM LeadActivity a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)
				OR IdContact = @IdContact

			DELETE a
			FROM LeadRecordAssociation a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Process_LeadRouting a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Mobile_PushNotificationLog a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Queue_MobileNotification a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Queue_EmailNotification a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)

			DELETE a
			FROM Lead a
			WHERE EXISTS (
					SELECT *
					FROM #LeadsToPurge
					WHERE IdLead = a.IdLead
					)
				OR IdContact = @IdContact

			--------------------------------------------
			-- Delete IdContact Dependencies
			--------------------------------------------
			DELETE a
			FROM Contact a
			WHERE IdContact = @IdContact

			--------------------------------------------
			-- Log Success
			--------------------------------------------
			SET @Message = 'Purged... ' + (
					CASE 
						WHEN @RecordType = 'Contact'
							THEN 'IdContact (' + CONVERT(VARCHAR, @IdContact) + ')'
						ELSE ''
						END
					) + (
					CASE 
						WHEN @RecordType = 'Lead'
							THEN 'IdLead (' + CONVERT(VARCHAR, @IdLead) + ')'
						ELSE ISNULL(', IdLead (' + @IdLeadList + ')', '')
						END
					) + ISNULL(', IdCampaign (' + @IdCampaignList + ')', '')

			INSERT INTO Log_PurgeContact (
				IdPurgeContact
				,LogDateTime
				,RecordType
				,IdRecord
				,Result
				,LogMessage
				)
			SELECT IdPurgeContact = @IdPurgeContact
				,LogDateTime = GETDATE()
				,RecordType = @RecordType
				,IdRecord = @IdRecord
				,Result = 'Success'
				,LogMessage = @Message

			--RAISERROR('A strange error of no importance occurred in this test SP. Abort! Abort!', 12, -1);
			COMMIT TRANSACTION --Commit Successful Transaction Here
		END TRY

		---------------------------------------------------------------------------------------------------------
		-- Catch Block
		---------------------------------------------------------------------------------------------------------
		BEGIN CATCH
			ROLLBACK TRANSACTION --Rollback Failed Transaction Here

			SET @Message = ERROR_MESSAGE();

			INSERT INTO Log_PurgeContact (
				IdPurgeContact
				,LogDateTime
				,RecordType
				,IdRecord
				,Result
				,LogMessage
				)
			SELECT IdPurgeContact = @IdPurgeContact
				,LogDateTime = GETDATE()
				,RecordType = @RecordType
				,IdRecord = @IdRecord
				,Result = 'Failed'
				,LogMessage = @Message

			RAISERROR (
					@Message
					,12
					,- 1
					);
		END CATCH
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_Utility_PurgeContactLead]
	TO [crm]