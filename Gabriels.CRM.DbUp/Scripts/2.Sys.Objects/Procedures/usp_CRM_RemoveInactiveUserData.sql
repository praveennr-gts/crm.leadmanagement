SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RemoveInactiveUserData] @IdAppuser INT
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		BEGIN TRAN

		DECLARE @RecordType INT

		SELECT @Recordtype = RecordType
				FROM dbo.vw_AppUser_AppUserContexts
				WHERE IdAppuser = @IdAppuser
					AND DefaultContext = 1				

		IF (
				@Recordtype = 2
				AND @IdAgent NOT LIKE '%admin%'
				AND ISNULL(@IdAgent, '') <> ''
				)
		BEGIN
			----Deal:
			SELECT [IdDeal]
				,[IdAccountGroup]
				,[IdAccount]
				,[IdLead]
				,[IdListing]
				,[AddressDisplay]
				,[ListingPrice]
				,[MLSId]
				,[ContractPrice]
				,[ClosingDate]
				,[IdDealSide]
				,[IdAgentBuy]
				,[IdAgentList]
				,[CommissionBuy]
				,[CommissionList]
				,[DateCreated]
				,[CreatedBy]
				,[Active]
				,[IdDealStatus]
				,[IdDealType]
				,[paiddate]
				,[StartDate]
				,[AccountHierarchy]
				,[ReferralAmount]
				,[ReferralRate]
			INTO #Deal
			FROM Deal
			WHERE CreatedBy = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM #Deal
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Deal] (
					[IdDeal]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdLead]
					,[IdListing]
					,[AddressDisplay]
					,[ListingPrice]
					,[MLSId]
					,[ContractPrice]
					,[ClosingDate]
					,[IdDealSide]
					,[IdAgentBuy]
					,[IdAgentList]
					,[CommissionBuy]
					,[CommissionList]
					,[DateCreated]
					,[CreatedBy]
					,[Active]
					,[IdDealStatus]
					,[IdDealType]
					,[paiddate]
					,[StartDate]
					,[AccountHierarchy]
					,[ReferralAmount]
					,[ReferralRate]
					)
				SELECT [IdDeal]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdLead]
					,[IdListing]
					,[AddressDisplay]
					,[ListingPrice]
					,[MLSId]
					,[ContractPrice]
					,[ClosingDate]
					,[IdDealSide]
					,[IdAgentBuy]
					,[IdAgentList]
					,[CommissionBuy]
					,[CommissionList]
					,[DateCreated]
					,[CreatedBy]
					,[Active]
					,[IdDealStatus]
					,[IdDealType]
					,[paiddate]
					,[StartDate]
					,[AccountHierarchy]
					,[ReferralAmount]
					,[ReferralRate]
				FROM #Deal

				DELETE
				FROM Deal
				WHERE IdDeal IN (
						SELECT IdDeal
						FROM #Deal
						)
			END

			----CalendarEvent
			SELECT [IdCalendarEvent]
				,[IdEventType]
				,[Title]
				,[Description]
				,[IsPrivate]
				,[IsAllDay]
				,[StartDate]
				,[EndDate]
				,[IdLead]
				,[DateCreated]
				,[IdEventStatus]
				,[IdCampaign]
				,[IdDripMarketingWorkflowTask]
				,[IdListing]
				,[IdRecurringEvent]
				,[RecurringEventStatus]
				,[ExternalSyncId]
				,[DateModified]
				,[IdRSVPEvent]
				,[IdAppUser]
				,[IdContact]
				,[AccountHierarchy]
			INTO #CalendarEvent
			FROM CalendarEvent
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #CalendarEvent
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CalendarEvent] (
					[IdCalendarEvent]
					,[IdEventType]
					,[Title]
					,[Description]
					,[IsPrivate]
					,[IsAllDay]
					,[StartDate]
					,[EndDate]
					,[IdLead]
					,[DateCreated]
					,[IdEventStatus]
					,[IdCampaign]
					,[IdDripMarketingWorkflowTask]
					,[IdListing]
					,[IdRecurringEvent]
					,[RecurringEventStatus]
					,[ExternalSyncId]
					,[DateModified]
					,[IdRSVPEvent]
					,[IdAppUser]
					,[IdContact]
					,[AccountHierarchy]
					)
				SELECT [IdCalendarEvent]
					,[IdEventType]
					,[Title]
					,[Description]
					,[IsPrivate]
					,[IsAllDay]
					,[StartDate]
					,[EndDate]
					,[IdLead]
					,[DateCreated]
					,[IdEventStatus]
					,[IdCampaign]
					,[IdDripMarketingWorkflowTask]
					,[IdListing]
					,[IdRecurringEvent]
					,[RecurringEventStatus]
					,[ExternalSyncId]
					,[DateModified]
					,[IdRSVPEvent]
					,[IdAppUser]
					,[IdContact]
					,[AccountHierarchy]
				FROM #CalendarEvent

				DELETE
				FROM CalendarEvent
				WHERE IdCalendarEvent IN (
						SELECT IdCalendarEvent
						FROM #CalendarEvent
						)
			END

			-----Campaign:
			SELECT [IdCampaign]
				,[Name]
				,[IdLead]
				,[Active]
				,[DateCreated]
				,[CreatedBy]
				,[IdCampaignType]
				,[IdAccountGroup]
				,[IdListing]
				,[IdAppUser]
				,[IdAccount]
				,[AccountHierarchy]
			INTO #campaign
			FROM Campaign WITH (NOLOCK)
			WHERE (
					IdAppuser = @IdAppuser
					OR CreatedBy = @IdAgent
					)
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Active = 'Y'

			IF EXISTS (
					SELECT 1
					FROM #campaign
					)
			BEGIN
				----CampaignEmailImpressions
				SELECT [IdCampaignEmailImpression]
					,[IdCampaignEmail]
					,[IdCampaign]
					,[ValidationStatus]
					,[ClickThroughURL]
					,[DateLogged]
					,[Region]
				INTO #CampaignEmailImpressions
				FROM CampaignEmailImpressions
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				IF EXISTS (
						SELECT 1
						FROM #CampaignEmailImpressions
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CampaignEmailImpressions] (
						[IdCampaignEmailImpression]
						,[IdCampaignEmail]
						,[IdCampaign]
						,[ValidationStatus]
						,[ClickThroughURL]
						,[DateLogged]
						,[Region]
						)
					SELECT [IdCampaignEmailImpression]
						,[IdCampaignEmail]
						,[IdCampaign]
						,[ValidationStatus]
						,[ClickThroughURL]
						,[DateLogged]
						,[Region]
					FROM #CampaignEmailImpressions

					DELETE
					FROM CampaignEmailImpressions
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #CampaignEmailImpressions
							)
				END

				----Campaign_MassEmail
				SELECT [IdCampaign]
					,[PreviewEmailHTML]
					,[PublicAccessToken]
					,[PreviewEmailSubject]
					,[IdEmailTemplate]
					,[PreviewImageUrl]
				INTO #Campaign_MassEmail
				FROM Campaign_MassEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				IF EXISTS (
						SELECT 1
						FROM #Campaign_MassEmail
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign_MassEmail] (
						[IdCampaign]
						,[PreviewEmailHTML]
						,[PublicAccessToken]
						,[PreviewEmailSubject]
						,[IdEmailTemplate]
						,[PreviewImageUrl]
						)
					SELECT [IdCampaign]
						,[PreviewEmailHTML]
						,[PublicAccessToken]
						,[PreviewEmailSubject]
						,[IdEmailTemplate]
						,[PreviewImageUrl]
					FROM #Campaign_MassEmail

					DELETE
					FROM Campaign_MassEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Campaign_MassEmail
							)
				END

				----Campaign_ListingSearch
				SELECT [IdCampaign]
					,[Frequency]
					,[SearchRegionId]
					,[SearchAddress]
					,[SearchKeyword]
					,[SearchPropertyType]
					,[SearchLifeStyle]
					,[SearchChannel]
					,[SearchBedroom]
					,[SearchBathroom]
					,[SearchPriceMin]
					,[SearchPriceMax]
					,[OpenHouse]
					,[DataSourceType]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
				INTO #Campaign_ListingSearch
				FROM Campaign_ListingSearch
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				IF EXISTS (
						SELECT 1
						FROM #Campaign_ListingSearch
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign_ListingSearch] (
						[IdCampaign]
						,[Frequency]
						,[SearchRegionId]
						,[SearchAddress]
						,[SearchKeyword]
						,[SearchPropertyType]
						,[SearchLifeStyle]
						,[SearchChannel]
						,[SearchBedroom]
						,[SearchBathroom]
						,[SearchPriceMin]
						,[SearchPriceMax]
						,[OpenHouse]
						,[DataSourceType]
						,[SerializedFilters]
						,[DateProcessed]
						,[DateReset]
						)
					SELECT [IdCampaign]
						,[Frequency]
						,[SearchRegionId]
						,[SearchAddress]
						,[SearchKeyword]
						,[SearchPropertyType]
						,[SearchLifeStyle]
						,[SearchChannel]
						,[SearchBedroom]
						,[SearchBathroom]
						,[SearchPriceMin]
						,[SearchPriceMax]
						,[OpenHouse]
						,[DataSourceType]
						,[SerializedFilters]
						,[DateProcessed]
						,[DateReset]
					FROM #Campaign_ListingSearch

					DELETE
					FROM Campaign_ListingSearch
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Campaign_ListingSearch
							)
				END

				----CampaignEmail
				SELECT [IdCampaignEmail]
					,[IdCampaign]
					,[IdRecords]
					,[DateCreated]
					,[ValidationGuid]
					,[ValidationStatus]
					,[DateValidated]
					,[IdContact]
					,[IdMessage]
					,[IdDripEmail]
					,[ContactName]
					,[ContactEmail]
					,[ContactPhone]
					,[ContactIdAgent]
				INTO #CampaignEmail
				FROM CampaignEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				IF EXISTS (
						SELECT 1
						FROM #CampaignEmail
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CampaignEmail] (
						[IdCampaignEmail]
						,[IdCampaign]
						,[IdRecords]
						,[DateCreated]
						,[ValidationGuid]
						,[ValidationStatus]
						,[DateValidated]
						,[IdContact]
						,[IdMessage]
						,[IdDripEmail]
						,[ContactName]
						,[ContactEmail]
						,[ContactPhone]
						,[ContactIdAgent]
						)
					SELECT [IdCampaignEmail]
						,[IdCampaign]
						,[IdRecords]
						,[DateCreated]
						,[ValidationGuid]
						,[ValidationStatus]
						,[DateValidated]
						,[IdContact]
						,[IdMessage]
						,[IdDripEmail]
						,[ContactName]
						,[ContactEmail]
						,[ContactPhone]
						,[ContactIdAgent]
					FROM #CampaignEmail

					DELETE
					FROM CampaignEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #CampaignEmail
							)
				END

				----Queue_DripEmail
				SELECT [IdDripEmail]
					,[IdContacts]
					,[IdStatusGroups]
					,[IdContactGroups]
					,[IdTagGroups]
					,[AuthenticationToken]
					,[IdCampaign]
					,[ActivityComments]
					,[Subject]
					,[Body]
					,[CCAddress]
					,[BCCAddress]
					,[ReplyToAddress]
					,[IdRecords]
					,[ProcessStatus]
					,[IncludeChildrenContactsOnly]
					,[ScheduledDateTime]
					,[IdLeadTypeGroups]
					,[FromAddress]
					,[IdDripMarketingWorkflowTask]
					,[DateCreated]
					,[IdEmailTemplate]
					,[IdAppUser]
					,[IdContactTypeGroups]
				INTO #Queue_DripEmail
				FROM Queue_DripEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				SELECT a.[IdDripEmail]
					,a.[IdContacts]
					,a.[IdStatusGroups]
					,a.[IdContactGroups]
					,a.[IdTagGroups]
					,a.[AuthenticationToken]
					,[IdCampaign]
					,[ActivityComments]
					,[Subject]
					,[Body]
					,[CCAddress]
					,[BCCAddress]
					,[ReplyToAddress]
					,[IdRecords]
					,[ProcessStatus]
					,[IncludeChildrenContactsOnly]
					,[ScheduledDateTime]
					,[IdLeadTypeGroups]
					,[FromAddress]
					,[IdDripMarketingWorkflowTask]
					,a.[DateCreated]
					,[IdEmailTemplate]
					,a.[IdAppUser]
					,[IdContactTypeGroups]
				INTO #Queue_DripEmail_01
				FROM Queue_DripEmail a
				INNER JOIN AppUser b ON a.AuthenticationToken = b.AuthenticationToken
				WHERE b.IdAppuser = @IdAppuser

				IF EXISTS (
						SELECT 1
						FROM #Queue_DripEmail
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Queue_DripEmail] (
						[IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
						)
					SELECT [IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
					FROM #Queue_DripEmail

					DELETE
					FROM Queue_DripEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Queue_DripEmail
							)
				END

				IF EXISTS (
						SELECT 1
						FROM #Queue_DripEmail_01
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Queue_DripEmail] (
						[IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
						)
					SELECT [IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
					FROM #Queue_DripEmail_01

					DELETE 
					FROM Queue_DripEmail 
					WHERE IdDripEmail IN(SELECT IdDripEmail FROM #Queue_DripEmail_01)
				END

				IF EXISTS (
						SELECT 1
						FROM #Campaign
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign] (
						[IdCampaign]
						,[Name]
						,[IdLead]
						,[Active]
						,[DateCreated]
						,[CreatedBy]
						,[IdCampaignType]
						,[IdAccountGroup]
						,[IdListing]
						,[IdAppUser]
						,[IdAccount]
						,[AccountHierarchy]
						)
					SELECT [IdCampaign]
						,[Name]
						,[IdLead]
						,[Active]
						,[DateCreated]
						,[CreatedBy]
						,[IdCampaignType]
						,[IdAccountGroup]
						,[IdListing]
						,[IdAppUser]
						,[IdAccount]
						,[AccountHierarchy]
					FROM #Campaign

					DELETE
					FROM Campaign
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #campaign
							)
				END
			END

			------ListingAlerts
			SELECT [Frequency]
				,[SerializedFilters]
				,[DateProcessed]
				,[DateReset]
				,[SerializedSearchParameters]
				,[Name]
				,[Idlead]
				,[active]
				,[DateCreated]
				,[CreatedBy]
				,[IdCampaignType]
				,[IdAccountGroup]
				,[IdAppUser]
				,[IdCampaign]
				,[IdAccount]
				,[AlterType]
				,[IdAlertType] AlertType
				,[IdTemplate]
			INTO #ListingAlerts
			FROM CRM_ListingAlert.dbo.ListingAlerts
			WHERE (
					IdAppuser = @IdAppuser
					OR CreatedBy = @IdAgent
					)

			IF EXISTS (
					SELECT 1
					FROM #ListingAlerts
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ListingAlerts] (
					[Frequency]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
					,[SerializedSearchParameters]
					,[Name]
					,[Idlead]
					,[active]
					,[DateCreated]
					,[CreatedBy]
					,[IdCampaignType]
					,[IdAccountGroup]
					,[IdAppUser]
					,[IdCampaign]
					,[IdAccount]
					,[AlterType]
					,[AlertType]
					,[IdTemplate]
					)
				SELECT [Frequency]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
					,[SerializedSearchParameters]
					,[Name]
					,[Idlead]
					,[active]
					,[DateCreated]
					,[CreatedBy]
					,[IdCampaignType]
					,[IdAccountGroup]
					,[IdAppUser]
					,[IdCampaign]
					,[IdAccount]
					,[AlterType]
					,[AlertType]
					,[IdTemplate]
				FROM #ListingAlerts

				DELETE
				FROM CRM_ListingAlert.dbo.ListingAlerts
				WHERE idcampaign IN (
						SELECT idcampaign
						FROM #ListingAlerts
						)
			END

			-------EmailTemplate
			SELECT [IdEmailTemplate]
				,[IdAccount]
				,[IdAccountGroup]
				,[Name]
				,[DefaultFrom]
				,[DefaultCC]
				,[DefaultBCC]
				,[Subject]
				,[Body]
				,[DateModified]
				,[IdEmailTemplateType]
				,[Active]
				,[CreatedBy]
				,[PreviewImageUrl]
				,[ShouldGeneratePreviewImage]
				,[IsShared]
				,[IdEmailTemplateGroup]
				,[ListingSectionList]
				,[IdEmailTemplateLinked]
				,[IdListing]
				,[useTemplateStudio]
				,[IdAppUser]
				,[NoOfPages]
				,[AdditionalData]
				,[AccountHierarchy]
				,[SocialMediaShareImageUrl]
			INTO #Emailtemplate
			FROM EmailTemplate
			WHERE (
					IdAppuser = @IdAppuser
					OR CreatedBy = @IdAgent
					)
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Active = 'Y'

			IF EXISTS (
					SELECT 1
					FROM #Emailtemplate
					)
			BEGIN
				----FavoriteEmailTemplates
				SELECT [IdAppUser]
					,[IdEmailTemplate]
				INTO #FavoriteEmailTemplates
				FROM FavoriteEmailTemplates
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				IF EXISTS (
						SELECT 1
						FROM #FavoriteEmailTemplates
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_FavoriteEmailTemplates] (
						[IdAppUser]
						,[IdEmailTemplate]
						)
					SELECT [IdAppUser]
						,[IdEmailTemplate]
					FROM #FavoriteEmailTemplates

					DELETE
					FROM FavoriteEmailTemplates
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #FavoriteEmailTemplates
							)
				END

				----EmailTemplate_Listings
				SELECT [IdNo]
					,[IdEmailTemplate]
					,[IdListing]
					,[IdApprovalStatus]
				INTO #EmailTemplate_Listings
				FROM EmailTemplate_Listings
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate_Listings
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate_Listings] (
						[IdNo]
						,[IdEmailTemplate]
						,[IdListing]
						,[IdApprovalStatus]
						)
					SELECT [IdNo]
						,[IdEmailTemplate]
						,[IdListing]
						,[IdApprovalStatus]
					FROM #EmailTemplate_Listings

					DELETE a
					FROM EmailTemplate_Listings a
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #EmailTemplate_Listings
							)
				END

				----EmailTemplate_Users
				SELECT [IdEmailTemplate]
					,[IdAppUser]
				INTO #EmailTemplate_Users
				FROM EmailTemplate_Users
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate_Users
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate_Users] (
						[IdEmailTemplate]
						,[IdAppUser]
						)
					SELECT [IdEmailTemplate]
						,[IdAppUser]
					FROM #EmailTemplate_Users

					DELETE a
					FROM EmailTemplate_Users a
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #EmailTemplate_Users
							)
				END

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate] (
						[IdEmailTemplate]
						,[IdAccount]
						,[IdAccountGroup]
						,[Name]
						,[DefaultFrom]
						,[DefaultCC]
						,[DefaultBCC]
						,[Subject]
						,[Body]
						,[DateModified]
						,[IdEmailTemplateType]
						,[Active]
						,[CreatedBy]
						,[PreviewImageUrl]
						,[ShouldGeneratePreviewImage]
						,[IsShared]
						,[IdEmailTemplateGroup]
						,[ListingSectionList]
						,[IdEmailTemplateLinked]
						,[IdListing]
						,[useTemplateStudio]
						,[IdAppUser]
						,[NoOfPages]
						,[AdditionalData]
						,[AccountHierarchy]
						,[SocialMediaShareImageUrl]
						)
					SELECT [IdEmailTemplate]
						,[IdAccount]
						,[IdAccountGroup]
						,[Name]
						,[DefaultFrom]
						,[DefaultCC]
						,[DefaultBCC]
						,[Subject]
						,[Body]
						,[DateModified]
						,[IdEmailTemplateType]
						,[Active]
						,[CreatedBy]
						,[PreviewImageUrl]
						,[ShouldGeneratePreviewImage]
						,[IsShared]
						,[IdEmailTemplateGroup]
						,[ListingSectionList]
						,[IdEmailTemplateLinked]
						,[IdListing]
						,[useTemplateStudio]
						,[IdAppUser]
						,[NoOfPages]
						,[AdditionalData]
						,[AccountHierarchy]
						,[SocialMediaShareImageUrl]
					FROM #Emailtemplate

					DELETE
					FROM EmailTemplate
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #Emailtemplate
							)
				END
			END

			-----Workflow
			SELECT [IdDripMarketingWorkflow]
				,[Name]
				,[Description]
				,[IdAgent]
				,[IdAccount]
				,[IdAccountGroup]
				,[Active]
				,[IdCampaignType]
				,[FixedDate]
				,[AccountHierarchy]
			INTO #DripMarketingWorkflow
			FROM DripMarketingWorkflow
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Active = 'Y'

			IF EXISTS (
					SELECT 1
					FROM #DripMarketingWorkflow
					)
			BEGIN
				----DripMarketingWorkflowTask
				SELECT [IdDripMarketingWorkflowTask]
					,[IdDripMarketingWorkflow]
					,[Description]
					,[Sequence]
					,[TaskType]
					,[DelayInDays]
					,[Email_Subject]
					,[Email_Body]
					,[CalendarEvent_Title]
					,[CalendarEvent_Description]
					,[DateModified]
					,[Active]
					,[Email_From]
					,[Email_BCC]
					,[DelayUnit]
					,[DelayValue]
					,[ScheduledDate]
					,[IsTemplateStudio]
				INTO #DripMarketingWorkflowTask
				FROM DripMarketingWorkflowTask
				WHERE IdDripMarketingWorkflow IN (
						SELECT IdDripMarketingWorkflow
						FROM #DripMarketingWorkflow
						)

				IF EXISTS (
						SELECT 1
						FROM #DripMarketingWorkflowTask
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_DripMarketingWorkflowTask] (
						[IdDripMarketingWorkflowTask]
						,[IdDripMarketingWorkflow]
						,[Description]
						,[Sequence]
						,[TaskType]
						,[DelayInDays]
						,[Email_Subject]
						,[Email_Body]
						,[CalendarEvent_Title]
						,[CalendarEvent_Description]
						,[DateModified]
						,[Active]
						,[Email_From]
						,[Email_BCC]
						,[DelayUnit]
						,[DelayValue]
						,[ScheduledDate]
						,[IsTemplateStudio]
						)
					SELECT [IdDripMarketingWorkflowTask]
						,[IdDripMarketingWorkflow]
						,[Description]
						,[Sequence]
						,[TaskType]
						,[DelayInDays]
						,[Email_Subject]
						,[Email_Body]
						,[CalendarEvent_Title]
						,[CalendarEvent_Description]
						,[DateModified]
						,[Active]
						,[Email_From]
						,[Email_BCC]
						,[DelayUnit]
						,[DelayValue]
						,[ScheduledDate]
						,[IsTemplateStudio]
					FROM #DripMarketingWorkflowTask

					DELETE
					FROM DripMarketingWorkflowTask
					WHERE IdDripMarketingWorkflow IN (
							SELECT IdDripMarketingWorkflow
							FROM #DripMarketingWorkflowTask
							)
				END

				----DripMarketingWorkflow
				IF EXISTS (
						SELECT 1
						FROM #DripMarketingWorkflow
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_DripMarketingWorkflow] (
						[IdDripMarketingWorkflow]
						,[Name]
						,[Description]
						,[IdAgent]
						,[IdAccount]
						,[IdAccountGroup]
						,[Active]
						,[IdCampaignType]
						,[FixedDate]
						,[AccountHierarchy]
						)
					SELECT [IdDripMarketingWorkflow]
						,[Name]
						,[Description]
						,[IdAgent]
						,[IdAccount]
						,[IdAccountGroup]
						,[Active]
						,[IdCampaignType]
						,[FixedDate]
						,[AccountHierarchy]
					FROM #DripMarketingWorkflow

					DELETE
					FROM DripMarketingWorkflow
					WHERE IdDripMarketingWorkflow IN (
							SELECT IdDripMarketingWorkflow
							FROM #DripMarketingWorkflow
							)
				END
			END

			----ServiceProvider
			SELECT b.[IdServiceProvider]
				,b.[IdServiceProviderCategory]
				,b.[IdAccount]
				,b.[IdAccountGroup]
				,b.[Company]
				,b.[Name]
				,b.[Email]
				,b.[Phone]
				,b.[ExtraInfo]
				,b.[Tag]
				,b.[DateCreated]
				,b.[Active]
				,b.[Website]
				,b.[AccountHierarchy]
			INTO #ServiceProvider
			FROM ServiceProviderReview a
			INNER JOIN ServiceProvider b ON a.IdServiceProvider = b.IdServiceProvider
			WHERE b.IdAccountGroup = @IdAccountGroup
				AND b.IdAccount = @IdAccount
				AND a.IdAgent = @IdAgent

			IF EXISTS (
					SELECT 1
					FROM #ServiceProvider
					)
			BEGIN
				SELECT [IdServiceProviderReview]
					,[IdServiceProvider]
					,[IdAgent]
					,[Rating]
					,[Comments]
					,[DateCreated]
				INTO #ServiceProviderReview
				FROM ServiceProviderReview
				WHERE IdServiceProvider IN (
						SELECT IdServiceProvider
						FROM #ServiceProvider
						)

				IF EXISTS (
						SELECT 1
						FROM #ServiceProviderReview
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ServiceProviderReview] (
						[IdServiceProviderReview]
						,[IdServiceProvider]
						,[IdAgent]
						,[Rating]
						,[Comments]
						,[DateCreated]
						)
					SELECT [IdServiceProviderReview]
						,[IdServiceProvider]
						,[IdAgent]
						,[Rating]
						,[Comments]
						,[DateCreated]
					FROM #ServiceProviderReview

					DELETE
					FROM ServiceProviderReview
					WHERE IdServiceProvider IN (
							SELECT IdServiceProvider
							FROM #ServiceProviderReview
							)
				END

				IF EXISTS (
						SELECT 1
						FROM #ServiceProvider
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ServiceProvider] (
						[IdServiceProvider]
						,[IdServiceProviderCategory]
						,[IdAccount]
						,[IdAccountGroup]
						,[Company]
						,[Name]
						,[Email]
						,[Phone]
						,[ExtraInfo]
						,[Tag]
						,[DateCreated]
						,[Active]
						,[Website]
						,[AccountHierarchy]
						)
					SELECT [IdServiceProvider]
						,[IdServiceProviderCategory]
						,[IdAccount]
						,[IdAccountGroup]
						,[Company]
						,[Name]
						,[Email]
						,[Phone]
						,[ExtraInfo]
						,[Tag]
						,[DateCreated]
						,[Active]
						,[Website]
						,[AccountHierarchy]
					FROM #ServiceProvider

					DELETE
					FROM ServiceProvider
					WHERE IdServiceProvider IN (
							SELECT IdServiceProvider
							FROM #ServiceProvider
							)
				END
			END

			-----Document:
			SELECT [IdDocument]
				,[IdDocumentTemplate]
				,[IdDocumentType]
				,[DocumentName]
				,[DocumentContent]
				,[DateCreated]
				,[DateModified]
				,[DocumentMetaData]
				,[IdAppuser]
				,[Active]
				,[PrintApprovalStatus]
				,[IdApprovalStatus]
				,[NoOfPages]
			INTO #PrintDocuments
			FROM PrintDocuments
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #PrintDocuments
					)
			BEGIN
				----Listing_PrintDocuments
				SELECT [IdPrintDocument]
					,[IdListing]
				INTO #Listing_PrintDocuments
				FROM Listing_PrintDocuments
				WHERE IdPrintDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments
						)

				IF EXISTS (
						SELECT 1
						FROM #Listing_PrintDocuments
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Listing_PrintDocuments] (
						[IdPrintDocument]
						,[IdListing]
						)
					SELECT [IdPrintDocument]
						,[IdListing]
					FROM #Listing_PrintDocuments

					DELETE
					FROM Listing_PrintDocuments
					WHERE IdPrintDocument IN (
							SELECT [IdPrintDocument]
							FROM #Listing_PrintDocuments
							)
				END

				----#PrintDocuments
				IF EXISTS (
						SELECT 1
						FROM #PrintDocuments
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_PrintDocuments] (
						[IdDocument]
						,[IdDocumentTemplate]
						,[IdDocumentType]
						,[DocumentName]
						,[DocumentContent]
						,[DateCreated]
						,[DateModified]
						,[DocumentMetaData]
						,[IdAppuser]
						,[Active]
						,[PrintApprovalStatus]
						,[IdApprovalStatus]
						,[NoOfPages]
						)
					SELECT [IdDocument]
						,[IdDocumentTemplate]
						,[IdDocumentType]
						,[DocumentName]
						,[DocumentContent]
						,[DateCreated]
						,[DateModified]
						,[DocumentMetaData]
						,[IdAppuser]
						,[Active]
						,ISNULL([PrintApprovalStatus],0)
						,[IdApprovalStatus]
						,[NoOfPages]
					FROM #PrintDocuments

					DELETE
					FROM PrintDocuments
					WHERE IdDocument IN (
							SELECT Iddocument
							FROM #PrintDocuments
							)
				END
			END

			-----File:
			SELECT [IdFile]
				,[IdFileType]
				,[IdAccount]
				,[IdAccountGroup]
				,[FileName]
				,[Url]
				,[DateCreated]
				,[Active]
				,[IdParentFile]
				,[IdAgent]
				,[Tag]
				,[AccountHierarchy]
				,[IsSharedWithAgents]
			INTO #File_Public
			FROM File_Public
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAgent = @IdAgent

			----File_Public
			IF EXISTS (
					SELECT 1
					FROM #File_Public
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_File_Public] (
					[IdFile]
					,[IdFileType]
					,[IdAccount]
					,[IdAccountGroup]
					,[FileName]
					,[Url]
					,[DateCreated]
					,[Active]
					,[IdParentFile]
					,[IdAgent]
					,[Tag]
					,[AccountHierarchy]
					,[IsSharedWithAgents]
					)
				SELECT [IdFile]
					,[IdFileType]
					,[IdAccount]
					,[IdAccountGroup]
					,[FileName]
					,[Url]
					,[DateCreated]
					,[Active]
					,[IdParentFile]
					,[IdAgent]
					,[Tag]
					,[AccountHierarchy]
					,[IsSharedWithAgents]
				FROM #File_Public

				DELETE
				FROM File_Public
				WHERE IdFile IN (
						SELECT IdFile
						FROM #File_Public
						)
			END

			----File_Protected
			SELECT [IdFile]
				,[IdFileType]
				,[IdSource]
				,[IdAgent]
				,[IdAccount]
				,[IdAccountGroup]
				,[FileName]
				,[FileSize]
				,[StorageAccessKey]
				,[PasswordProtection]
				,[IsPrivate]
				,[DateCreated]
				,[Active]
				,[AccountHierarchy]
			INTO #File_Protected
			FROM File_Protected
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAgent = @IdAgent

			IF EXISTS (
					SELECT 1
					FROM #File_Protected
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_File_Protected] (
					[IdFile]
					,[IdFileType]
					,[IdSource]
					,[IdAgent]
					,[IdAccount]
					,[IdAccountGroup]
					,[FileName]
					,[FileSize]
					,[StorageAccessKey]
					,[PasswordProtection]
					,[IsPrivate]
					,[DateCreated]
					,[Active]
					,[AccountHierarchy]
					)
				SELECT [IdFile]
					,[IdFileType]
					,[IdSource]
					,[IdAgent]
					,[IdAccount]
					,[IdAccountGroup]
					,[FileName]
					,[FileSize]
					,[StorageAccessKey]
					,[PasswordProtection]
					,[IsPrivate]
					,[DateCreated]
					,[Active]
					,[AccountHierarchy]
				FROM #File_Protected

				DELETE
				FROM File_Protected
				WHERE IdFile IN (
						SELECT IdFile
						FROM #File_Protected
						)
			END

			-----Tags:
			SELECT [IdTag]
				,[Name]
				,[IsPredefined]
				,[IdAccountGroup]
				,[IdAccount]
				,[IdAppUser]
				,[IsCompany]
				,[IsRestricted]
				,[Key]
				,[IsCompanySendOnly]
				,[AccountHierarchy]
				,[IsRoleTag]
			INTO #Configuration_Tags
			FROM Configuration_Tags
			WHERE IdAppuser = @IdAppuser
				AND (
					IsCompany = 0
					OR ISNULL(IsCompany, '') = ''
					)
				AND (
					IsCompanySendOnly = 0
					OR ISNULL(IsCompanySendOnly, '') = ''
					)

			SELECT [IdNo]
				,[IdContact]
				,[Tag]
				,[Active]
				,[IdTag]
			INTO #TagContacts
			FROM ContactTag
			WHERE IdTag IN (
					SELECT IdTag
					FROM #Configuration_Tags
					)

			IF EXISTS (
					SELECT 1
					FROM #Configuration_Tags
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Configuration_Tags] (
					[IdTag]
					,[Name]
					,[IsPredefined]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdAppUser]
					,[IsCompany]
					,[IsRestricted]
					,[Key]
					,[IsCompanySendOnly]
					,[AccountHierarchy]
					,[IsRoleTag]
					)
				SELECT [IdTag]
					,[Name]
					,[IsPredefined]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdAppUser]
					,[IsCompany]
					,[IsRestricted]
					,[Key]
					,[IsCompanySendOnly]
					,[AccountHierarchy]
					,[IsRoleTag]
				FROM #Configuration_Tags

				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactTag] (
					[IdNo]
					,[IdContact]
					,[Tag]
					,[Active]
					,[IdTag]
					)
				SELECT [IdNo]
					,[IdContact]
					,[Tag]
					,[Active]
					,[IdTag]
				FROM #TagContacts

				DELETE
				FROM ContactTag
				WHERE Idcontact IN (
						SELECT Idcontact
						FROM #TagContacts
						)

				DELETE
				FROM Configuration_Tags
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags
						)
			END

			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,IsProcessed
				,[Source]
				,DateCreated
				)
			SELECT IdContact
				,'update'
				,0
				,'usp_CRM_RemoveInactiveUserData'
				,Getdate()
			FROM #TagContacts

			------Contact :
			SELECT [IdContact]
				,[IdParentContact]
				,[IdContactGroup]
				,[IdAgent]
				,[IdAccount]
				,[IdAccountGroup]
				,[Email]
				,[Phone]
				,[ExtraInfo]
				,[DateCreated]
				,[Active]
				,[SubscribedToEmails]
				,[DateModified]
				,[ContactFlag]
				,[Consultant]
				,[Birthday]
				,[Title]
				,[Anniversary]
				,[IdCompany]
				,[IdPurchaseType]
				,[PurchaseDate]
				,[AdditionalInfo]
				,[Website]
				,[OfficeLocation]
				,[contactemail]
				,[contactphones]
				,[contacttag]
				,[ContactTypeIds]
				,[IdAppUserConsultant]
				,[FirstName]
				,[LastName]
				,[IdContactStatus]
				,[AccountHierarchy]
				,[IsAssignedThroughRouting]
			INTO #Contact
			FROM Contact WITH (NOLOCK)
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM #Contact
					)
			BEGIN

				----Contact_ExternalSync
				SELECT [Idcontact]
					,[ExternalSyncId]
					,[SyncProviderType]
				INTO #Contact_ExternalSync
				FROM Contact_ExternalSync
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				IF EXISTS (
						SELECT 1
						FROM #Contact_ExternalSync
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Contact_ExternalSync] (
						[Idcontact]
						,[ExternalSyncId]
						,[SyncProviderType]
						)
					SELECT [Idcontact]
						,[ExternalSyncId]
						,[SyncProviderType]
					FROM #Contact_ExternalSync

					DELETE
					FROM Contact_ExternalSync
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact_ExternalSync
							)
				END

				----Contact_Note
				SELECT [IdContactNote]
					,[IdContact]
					,[Note]
					,[DateCreated]
					,[IdUser]
				INTO #Contact_Note
				FROM Contact_Note
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				IF EXISTS (
						SELECT 1
						FROM #Contact_Note
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Contact_Note] (
						[IdContactNote]
						,[IdContact]
						,[Note]
						,[DateCreated]
						,[IdUser]
						)
					SELECT [IdContactNote]
						,[IdContact]
						,[Note]
						,[DateCreated]
						,[IdUser]
					FROM #Contact_Note

					DELETE
					FROM Contact_Note
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact_Note
							)
				END

				----ContactClientCustomerType
					SELECT [IdContact]
						,[IdClientCustomerType]
					INTO #ContactClientCustomerType
					FROM ContactClientCustomerType
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactClientCustomerType
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactClientCustomerType] (
							[IdContact]
							,[IdClientCustomerType]
							)
						SELECT [IdContact]
							,[IdClientCustomerType]
						FROM #ContactClientCustomerType

						DELETE
						FROM ContactClientCustomerType
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactClientCustomerType
								)
					END

					----ContactPropertyDescriptionType
					SELECT [IdContact]
						,[IdPropertyDescriptionType]
					INTO #ContactPropertyDescriptionType
					FROM ContactPropertyDescriptionType
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactPropertyDescriptionType
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactPropertyDescriptionType] (
							[IdContact]
							,[IdPropertyDescriptionType]
							)
						SELECT [IdContact]
							,[IdPropertyDescriptionType]
						FROM #ContactPropertyDescriptionType

						DELETE
						FROM ContactPropertyDescriptionType
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactPropertyDescriptionType
								)
					END

					----ContactPropertyType
					SELECT [IdContact]
						,[IdPropertyType]
					INTO #ContactPropertyType
					FROM ContactPropertyType
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactPropertyType
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactPropertyType] (
							[IdContact]
							,[IdPropertyType]
							)
						SELECT [IdContact]
							,[IdPropertyType]
						FROM #ContactPropertyType

						DELETE
						FROM ContactPropertyType
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactPropertyType
								)
					END

					----ContactChannel
					SELECT [IdContact]
						,[IdChannel]
					INTO #ContactChannel
					FROM ContactChannel
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactChannel
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactChannel] (
							[IdContact]
							,[IdChannel]
							)
						SELECT [IdContact]
							,[IdChannel]
						FROM #ContactChannel

						DELETE
						FROM ContactChannel
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactChannel
								)
					END

									----ContactAddresses
					SELECT [IdContactAddress]
						,[IdContact]
						,[Address1]
						,[Address2]
						,[City]
						,[State]
						,[Zip]
						,[Country]
					INTO #ContactAddresses
					FROM ContactAddresses
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactAddresses
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactAddresses] (
							[IdContactAddress]
							,[IdContact]
							,[Address1]
							,[Address2]
							,[City]
							,[State]
							,[Zip]
							,[Country]
							)
						SELECT [IdContactAddress]
							,[IdContact]
							,[Address1]
							,[Address2]
							,[City]
							,[State]
							,[Zip]
							,[Country]
						FROM #ContactAddresses

						DELETE
						FROM ContactAddresses
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactAddresses
								)
					END

					----ContactEmails
					SELECT [IdContactEmail]
						,[IdContact]
						,[Email]
						,[Verified]
						,[Primary]
					INTO #ContactEmails
					FROM ContactEmails
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactEmails
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactEmails] (
							[IdContactEmail]
							,[IdContact]
							,[Email]
							,[Verified]
							,[Primary]
							)
						SELECT [IdContactEmail]
							,[IdContact]
							,[Email]
							,[Verified]
							,[Primary]
						FROM #ContactEmails

						DELETE
						FROM ContactEmails
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactEmails
								)
					END

					----ContactFamilyMembers
					SELECT [IdContactFamilyMember]
						,[IdContact]
						,[IdContactRelationshipType]
						,[Birthday]
						,[Notes]
						,[IdContactConverted]
						,[FirstName]
						,[LastName]
						,[Email]
					INTO #ContactFamilyMembers
					FROM ContactFamilyMembers
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactFamilyMembers
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactFamilyMembers] (
							[IdContactFamilyMember]
							,[IdContact]
							,[IdContactRelationshipType]
							,[Birthday]
							,[Notes]
							,[IdContactConverted]
							,[FirstName]
							,[LastName]
							,[Email]
							)
						SELECT [IdContactFamilyMember]
							,[IdContact]
							,[IdContactRelationshipType]
							,[Birthday]
							,[Notes]
							,[IdContactConverted]
							,[FirstName]
							,[LastName]
							,[Email]
						FROM #ContactFamilyMembers

						DELETE
						FROM ContactFamilyMembers
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactFamilyMembers
								)
					END

					----ContactLifeStyle
					SELECT [IdContact]
						,[IdLifeStyle]
					INTO #ContactLifeStyle
					FROM ContactLifeStyle
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactLifeStyle
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactLifeStyle] (
							[IdContact]
							,[IdLifeStyle]
							)
						SELECT [IdContact]
							,[IdLifeStyle]
						FROM #ContactLifeStyle

						DELETE
						FROM ContactLifeStyle
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactLifeStyle
								)
					END

					----ContactLocation
					SELECT [IdContactLocation]
						,[IdContact]
						,[Name]
						,[IdRegion]
					INTO #ContactLocation
					FROM ContactLocation
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactLocation
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactLocation] (
							[IdContactLocation]
							,[IdContact]
							,[Name]
							,[IdRegion]
							)
						SELECT [IdContactLocation]
							,[IdContact]
							,[Name]
							,[IdRegion]
						FROM #ContactLocation

						DELETE
						FROM ContactLocation
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactLocation
								)
					END

					----ContactPhones
					SELECT [IdContactPhone]
						,[IdContact]
						,[IdPhoneType]
						,[Phone]
						,[Verified]
						,[Primary]
					INTO #ContactPhones
					FROM ContactPhones
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactPhones
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactPhones] (
							[IdContactPhone]
							,[IdContact]
							,[IdPhoneType]
							,[Phone]
							,[Verified]
							,[Primary]
							)
						SELECT [IdContactPhone]
							,[IdContact]
							,[IdPhoneType]
							,[Phone]
							,[Verified]
							,[Primary]
						FROM #ContactPhones

						DELETE
						FROM ContactPhones
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactPhones
								)
					END

									----BuyerPreference
					SELECT [IdContact]
						,[Bedrooms]
						,[Bathrooms]
						,[MinPriceResidential]
						,[MaxPriceResidential]
						,[MinSqFtResidential]
						,[MaxSqFtResidential]
						,[LotAcreage]
						,[IsDoormanRequired]
						,[PetsAllowed]
						,[IsPrimaryResidence]
						,[IsIncomeProperty]
						,[IsCurrentlyRenting]
						,[MinCeilingHeight]
						,[MaxCeilingHeight]
						,[HasLoadingDock]
						,[MinPercentageOfOffice]
						,[MaxPercentageOfOffice]
						,[MinCapRate]
						,[MaxCapRate]
						,[MinPriceCommercial]
						,[MaxPriceCommercial]
						,[MinSqFtCommercial]
						,[MaxSqFtCommercial]
						,[IdLevelOfInterest]
						--,[AutoUpdateProfileDateTime]
						,[ResidentialBudget]
						,[CommercialBudget]
						,[IdPropertyPurpose]
					INTO #BuyerPreference
					FROM BuyerPreference
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #BuyerPreference
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_BuyerPreference] (
							[IdContact]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPriceResidential]
							,[MaxPriceResidential]
							,[MinSqFtResidential]
							,[MaxSqFtResidential]
							,[LotAcreage]
							,[IsDoormanRequired]
							,[PetsAllowed]
							,[IsPrimaryResidence]
							,[IsIncomeProperty]
							,[IsCurrentlyRenting]
							,[MinCeilingHeight]
							,[MaxCeilingHeight]
							,[HasLoadingDock]
							,[MinPercentageOfOffice]
							,[MaxPercentageOfOffice]
							,[MinCapRate]
							,[MaxCapRate]
							,[MinPriceCommercial]
							,[MaxPriceCommercial]
							,[MinSqFtCommercial]
							,[MaxSqFtCommercial]
							,[IdLevelOfInterest]
							--,[AutoUpdateProfileDateTime]
							,[ResidentialBudget]
							,[CommercialBudget]
							,[IdPropertyPurpose]
							)
						SELECT [IdContact]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPriceResidential]
							,[MaxPriceResidential]
							,[MinSqFtResidential]
							,[MaxSqFtResidential]
							,[LotAcreage]
							,[IsDoormanRequired]
							,[PetsAllowed]
							,[IsPrimaryResidence]
							,[IsIncomeProperty]
							,[IsCurrentlyRenting]
							,[MinCeilingHeight]
							,[MaxCeilingHeight]
							,[HasLoadingDock]
							,[MinPercentageOfOffice]
							,[MaxPercentageOfOffice]
							,[MinCapRate]
							,[MaxCapRate]
							,[MinPriceCommercial]
							,[MaxPriceCommercial]
							,[MinSqFtCommercial]
							,[MaxSqFtCommercial]
							,[IdLevelOfInterest]
							--,[AutoUpdateProfileDateTime]
							,[ResidentialBudget]
							,[CommercialBudget]
							,[IdPropertyPurpose]
						FROM #BuyerPreference

						DELETE
						FROM BuyerPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #BuyerPreference
								)
					END

					----ContactSecondaryOwners
					SELECT [IdContact]
						,[IdAppUser]
						,[IdAccountGroup]
						,[IdAccount]
						,[IdAgent]
						,[AssignmentType]
						,[AccountHierarchy]
						,[DateAssigned]
					INTO #ContactSecondaryOwners
					FROM ContactSecondaryOwners
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactSecondaryOwners
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactSecondaryOwners] (
							[IdContact]
							,[IdAppUser]
							,[IdAccountGroup]
							,[IdAccount]
							,[IdAgent]
							,[AssignmentType]
							,[AccountHierarchy]
							,[DateAssigned]
							)
						SELECT [IdContact]
							,[IdAppUser]
							,[IdAccountGroup]
							,[IdAccount]
							,[IdAgent]
							,[AssignmentType]
							,[AccountHierarchy]
							,[DateAssigned]
						FROM #ContactSecondaryOwners

						DELETE
						FROM ContactSecondaryOwners
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactSecondaryOwners
								)
					END

					----ContactTag
					SELECT [IdNo]
						,[IdContact]
						,[Tag]
						,[Active]
						,[IdTag]
					INTO #ContactTag
					FROM ContactTag
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactTag
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactTag] (
							[IdNo]
							,[IdContact]
							,[Tag]
							,[Active]
							,[IdTag]
							)
						SELECT [IdNo]
							,[IdContact]
							,[Tag]
							,[Active]
							,[IdTag]
						FROM #ContactTag

						DELETE
						FROM ContactTag
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactTag
								)
					END

					----ContactTypes
					SELECT [IdContact]
						,[IdContactType]
					INTO #ContactTypes
					FROM ContactTypes
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #ContactTypes
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactTypes] (
							[IdContact]
							,[IdContactType]
							)
						SELECT [IdContact]
							,[IdContactType]
						FROM #ContactTypes

						DELETE
						FROM ContactTypes
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #ContactTypes
								)
					END

					----CalendarEvent
					SELECT [IdCalendarEvent]
						,[IdEventType]
						,[Title]
						,[Description]
						,[IsPrivate]
						,[IsAllDay]
						,[StartDate]
						,[EndDate]
						,[IdLead]
						,[DateCreated]
						,[IdEventStatus]
						,[IdCampaign]
						,[IdDripMarketingWorkflowTask]
						,[IdListing]
						,[IdRecurringEvent]
						,[RecurringEventStatus]
						,[ExternalSyncId]
						,[DateModified]
						,[IdRSVPEvent]
						,[IdAppUser]
						,[IdContact]
						,[AccountHierarchy]
					INTO #Contact_CalendarEvent
					FROM CalendarEvent
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #Contact_CalendarEvent
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CalendarEvent] (
							[IdCalendarEvent]
							,[IdEventType]
							,[Title]
							,[Description]
							,[IsPrivate]
							,[IsAllDay]
							,[StartDate]
							,[EndDate]
							,[IdLead]
							,[DateCreated]
							,[IdEventStatus]
							,[IdCampaign]
							,[IdDripMarketingWorkflowTask]
							,[IdListing]
							,[IdRecurringEvent]
							,[RecurringEventStatus]
							,[ExternalSyncId]
							,[DateModified]
							,[IdRSVPEvent]
							,[IdAppUser]
							,[IdContact]
							,[AccountHierarchy]
							)
						SELECT [IdCalendarEvent]
							,[IdEventType]
							,[Title]
							,[Description]
							,[IsPrivate]
							,[IsAllDay]
							,[StartDate]
							,[EndDate]
							,[IdLead]
							,[DateCreated]
							,[IdEventStatus]
							,[IdCampaign]
							,[IdDripMarketingWorkflowTask]
							,[IdListing]
							,[IdRecurringEvent]
							,[RecurringEventStatus]
							,[ExternalSyncId]
							,[DateModified]
							,[IdRSVPEvent]
							,[IdAppUser]
							,[IdContact]
							,[AccountHierarchy]
						FROM #Contact_CalendarEvent

						DELETE
						FROM CalendarEvent
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_CalendarEvent
								)
					END

					----CampaignEmail
					SELECT [IdCampaignEmail]
						,[IdCampaign]
						,[IdRecords]
						,[DateCreated]
						,[ValidationGuid]
						,[ValidationStatus]
						,[DateValidated]
						,[IdContact]
						,[IdMessage]
						,[IdDripEmail]
						,[ContactName]
						,[ContactEmail]
						,[ContactPhone]
						,[ContactIdAgent]
					INTO #Contact_CampaignEmail
					FROM CampaignEmail
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #Contact_CampaignEmail
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CampaignEmail] (
							[IdCampaignEmail]
							,[IdCampaign]
							,[IdRecords]
							,[DateCreated]
							,[ValidationGuid]
							,[ValidationStatus]
							,[DateValidated]
							,[IdContact]
							,[IdMessage]
							,[IdDripEmail]
							,[ContactName]
							,[ContactEmail]
							,[ContactPhone]
							,[ContactIdAgent]
							)
						SELECT [IdCampaignEmail]
							,[IdCampaign]
							,[IdRecords]
							,[DateCreated]
							,[ValidationGuid]
							,[ValidationStatus]
							,[DateValidated]
							,[IdContact]
							,[IdMessage]
							,[IdDripEmail]
							,[ContactName]
							,[ContactEmail]
							,[ContactPhone]
							,[ContactIdAgent]
						FROM #Contact_CampaignEmail

						DELETE
						FROM CampaignEmail
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_CampaignEmail
								)
					END

					----SellerPreference
					SELECT [IdContact]
						,[IdListing]
						,[Address1]
						,[Address2]
						,[Country]
						,[State]
						,[City]
						,[Zip]
						,[Bedrooms]
						,[Bathrooms]
						,[MinPrice]
						,[MaxPrice]
					INTO #Contact_SellerPreference
					FROM SellerListingPreference
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #Contact_SellerPreference
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_SellerPreference] (
							[IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
							)
						SELECT [IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
						FROM #Contact_SellerPreference

						DELETE
						FROM SellerListingPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_SellerPreference
								)

						DELETE
						FROM SellerPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_SellerPreference
								)

					END

									----RenterPreference
					SELECT [IdContact]
						,[IdListing]
						,[Address1]
						,[Address2]
						,[Country]
						,[State]
						,[City]
						,[Zip]
						,[Bedrooms]
						,[Bathrooms]
						,[MinPrice]
						,[MaxPrice]
						,[Budget]
					INTO #Contact_RenterPreference
					FROM RenterListingPreference
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #Contact_RenterPreference
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_RenterPreference] (
							[IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
							,[Budget]
							)
						SELECT [IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
							,[Budget]
						FROM #Contact_RenterPreference

						DELETE
						FROM RenterPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_RenterPreference
								)

						DELETE
						FROM RenterListingPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_RenterPreference
								)

					END

					----LandlordPreference
					SELECT [IdContact]
						,[IdListing]
						,[Address1]
						,[Address2]
						,[Country]
						,[State]
						,[City]
						,[Zip]
						,[Bedrooms]
						,[Bathrooms]
						,[MinPrice]
						,[MaxPrice]
					INTO #Contact_LandlordPreference
					FROM LandlordListingPreference
					WHERE Idcontact IN (
							SELECT IdContact
							FROM #Contact
							)

					IF EXISTS (
							SELECT 1
							FROM #Contact_LandlordPreference
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_LandlordPreference] (
							[IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
							)
						SELECT [IdContact]
							,[IdListing]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							,[Bedrooms]
							,[Bathrooms]
							,[MinPrice]
							,[MaxPrice]
						FROM #Contact_LandlordPreference

						DELETE
						FROM LandlordPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_LandlordPreference
								)

						DELETE
						FROM LandlordListingPreference
						WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact_LandlordPreference
								)
					END

					----LeadActivity
					SELECT a.[IdLead]
						,a.[ActivityType]
						,a.[IdAgent]
						,a.[IdRecord]
						,a.[DateCreated]
						,a.[Comments]
						,a.[IdContact]
						,a.[IdLeadActivity]
						,a.[IdCampaignEmail]
						,a.[IdAppUser]
					INTO #Contact_LeadActivity
					FROM LeadActivity a
					INNER JOIN Lead b ON a.IdLead = b.IdLead
					INNER JOIN #Contact c ON b.IdContact = c.IdContact

					IF EXISTS (
							SELECT 1
							FROM #Contact_LeadActivity
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_LeadActivity] (
							[IdLead]
							,[ActivityType]
							,[IdAgent]
							,[IdRecord]
							,[DateCreated]
							,[Comments]
							,[IdContact]
							,[IdLeadActivity]
							,[IdCampaignEmail]
							,[IdAppUser]
							)
						SELECT [IdLead]
							,[ActivityType]
							,[IdAgent]
							,[IdRecord]
							,[DateCreated]
							,[Comments]
							,[IdContact]
							,[IdLeadActivity]
							,[IdCampaignEmail]
							,[IdAppUser]
						FROM #Contact_LeadActivity

						DELETE
						FROM LeadActivity
						WHERE Idlead IN (
								SELECT IdLead
								FROM #Contact_LeadActivity
								)
					END

									----LeadRecordAssociation
					SELECT a.[IdLeadRecordAssociation]
						,a.[IdLead]
						,a.[IdRecord]
						,a.[RecordType]
						,a.[Message]
						,a.[RequestDateTime]
						,a.[DateCreated]
						,a.[ReferrerUrl]
						,a.[IdLogMPSEmail]
						,a.[Address1]
						,a.[Address2]
						,a.[Country]
						,a.[State]
						,a.[City]
						,a.[Zip]
						--,a.[AppointmentType]
					INTO #Contact_LeadRecordAssociation
					FROM LeadRecordAssociation a
					INNER JOIN Lead b ON a.IdLead = b.IdLead
					INNER JOIN #Contact c ON b.IdContact = c.IdContact

					IF EXISTS (
							SELECT 1
							FROM #Contact_LeadRecordAssociation
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_LeadRecordAssociation] (
							[IdLeadRecordAssociation]
							,[IdLead]
							,[IdRecord]
							,[RecordType]
							,[Message]
							,[RequestDateTime]
							,[DateCreated]
							,[ReferrerUrl]
							,[IdLogMPSEmail]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
							--,[AppointmentType]
							)
						SELECT [IdLeadRecordAssociation]
							,[IdLead]
							,[IdRecord]
							,[RecordType]
							,[Message]
							,[RequestDateTime]
							,[DateCreated]
							,[ReferrerUrl]
							,[IdLogMPSEmail]
							,[Address1]
							,[Address2]
							,[Country]
							,[State]
							,[City]
							,[Zip]
						    --,[AppointmentType]
						FROM #Contact_LeadRecordAssociation

						DELETE
						FROM LeadRecordAssociation
						WHERE Idlead IN (
								SELECT IdLead
								FROM #Contact_LeadRecordAssociation
								)
					END

					----Lead
					SELECT a.[IdLead]
						,a.[IdWebsite]
						,a.[IdContact]
						,a.[IdUser]
						,a.[IdLeadStatus]
						,a.[IdLeadType]
						,a.[DateLastActive]
						,a.[LeadFlag]
						,a.[Referral]
						,a.[DateAssigned]
					INTO #Contact_Lead
					FROM Lead a
					INNER JOIN #Contact b ON a.IdContact = b.IdContact

					IF EXISTS (
							SELECT 1
							FROM #Contact_Lead
							)
					BEGIN
						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Lead] (
							[IdLead]
							,[IdWebsite]
							,[IdContact]
							,[IdUser]
							,[IdLeadStatus]
							,[IdLeadType]
							,[DateLastActive]
							,[LeadFlag]
							,[Referral]
							,[DateAssigned]
							)
						SELECT [IdLead]
							,[IdWebsite]
							,[IdContact]
							,[IdUser]
							,[IdLeadStatus]
							,[IdLeadType]
							,[DateLastActive]
							,[LeadFlag]
							,[Referral]
							,[DateAssigned]
						FROM #Contact_Lead

						DELETE
						FROM Lead
						WHERE IdContact IN (
								SELECT Idcontact
								FROM #Contact_Lead
								)
					END

					
									
					----Contact
					IF EXISTS (
							SELECT 1
							FROM #Contact
							)
					BEGIN

						INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Contact] (
							[IdContact]
							,[IdParentContact]
							,[IdContactGroup]
							,[IdAgent]
							,[IdAccount]
							,[IdAccountGroup]
							,[Email]
							,[Phone]
							,[ExtraInfo]
							,[DateCreated]
							,[Active]
							,[SubscribedToEmails]
							,[DateModified]
							,[ContactFlag]
							,[Consultant]
							,[Birthday]
							,[Title]
							,[Anniversary]
							,[IdCompany]
							,[IdPurchaseType]
							,[PurchaseDate]
							,[AdditionalInfo]
							,[Website]
							,[OfficeLocation]
							,[contactemail]
							,[contactphones]
							,[contacttag]
							,[ContactTypeIds]
							,[IdAppUserConsultant]
							,[FirstName]
							,[LastName]
							,[IdContactStatus]
							,[AccountHierarchy]
							,[IsAssignedThroughRouting]
							)
						SELECT [IdContact]
							,[IdParentContact]
							,[IdContactGroup]
							,[IdAgent]
							,[IdAccount]
							,[IdAccountGroup]
							,[Email]
							,[Phone]
							,[ExtraInfo]
							,[DateCreated]
							,[Active]
							,[SubscribedToEmails]
							,[DateModified]
							,[ContactFlag]
							,[Consultant]
							,[Birthday]
							,[Title]
							,[Anniversary]
							,[IdCompany]
							,[IdPurchaseType]
							,[PurchaseDate]
							,[AdditionalInfo]
							,[Website]
							,[OfficeLocation]
							,[contactemail]
							,[contactphones]
							,[contacttag]
							,[ContactTypeIds]
							,[IdAppUserConsultant]
							,[FirstName]
							,[LastName]
							,[IdContactStatus]
							,[AccountHierarchy]
							,[IsAssignedThroughRouting]
						FROM #Contact

						UPDATE Contact SET Active=0 WHERE Idcontact IN (
								SELECT IdContact
								FROM #Contact
								)
						
					END

					--- Insert deleted contact
					INSERT INTO ContactChangeLogs (
						IdContact
						,Action
						,IsProcessed
						,Source
						,DateCreated
						)
					SELECT IdContact
						,'delete'
						,0
						,'usp_CRM_RemoveInactiveUserData'
						,Getdate()
					FROM #Contact 
			END

			-----Appuser
			----Auxiliary_Agent
					SELECT [AdminGroup]
					,[IdAccount]
					,[IdAccountGroup]
					,[IdWebsite]
					,[IdAgent]
					,[AgentNameFirst]
					,[AgentNameLast]
					,[AgentEmail]
					,[AgentPhoto]
					,[AgentPhonePrimary]
					,[AgentPhoneOffice]
					,[AgentPhoneMobile]
					,[AgentUrl]
					,[AgentProfile]
					,[AgentTitle]
					,[AgentDesignation]
					,[Active]
				INTO #Auxiliary_Agent
				FROM Auxiliary_Agent
				WHERE IdAgent = @IdAgent
					AND IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount

				IF EXISTS (
						SELECT 1
						FROM #Auxiliary_Agent
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Auxiliary_Agent] (
						[AdminGroup]
						,[IdAccount]
						,[IdAccountGroup]
						,[IdWebsite]
						,[IdAgent]
						,[AgentNameFirst]
						,[AgentNameLast]
						,[AgentEmail]
						,[AgentPhoto]
						,[AgentPhonePrimary]
						,[AgentPhoneOffice]
						,[AgentPhoneMobile]
						,[AgentUrl]
						,[AgentProfile]
						,[AgentTitle]
						,[AgentDesignation]
						,[Active]
						)
					SELECT [AdminGroup]
						,[IdAccount]
						,[IdAccountGroup]
						,[IdWebsite]
						,[IdAgent]
						,[AgentNameFirst]
						,[AgentNameLast]
						,[AgentEmail]
						,[AgentPhoto]
						,[AgentPhonePrimary]
						,[AgentPhoneOffice]
						,[AgentPhoneMobile]
						,[AgentUrl]
						,[AgentProfile]
						,[AgentTitle]
						,[AgentDesignation]
						,[Active]
					FROM #Auxiliary_Agent

					DELETE
					FROM Auxiliary_Agent
					WHERE IdAgent IN(SELECT IdAgent FROM #Auxiliary_Agent)

				END
				
		END
		ELSE
		BEGIN
			----Deal:
			SELECT [IdDeal]
				,[IdAccountGroup]
				,[IdAccount]
				,[IdLead]
				,[IdListing]
				,[AddressDisplay]
				,[ListingPrice]
				,[MLSId]
				,[ContractPrice]
				,[ClosingDate]
				,[IdDealSide]
				,[IdAgentBuy]
				,[IdAgentList]
				,[CommissionBuy]
				,[CommissionList]
				,[DateCreated]
				,[CreatedBy]
				,[Active]
				,[IdDealStatus]
				,[IdDealType]
				,[paiddate]
				,[StartDate]
				,[AccountHierarchy]
				,[ReferralAmount]
				,[ReferralRate]
			INTO #Deal1
			FROM Deal
			WHERE CreatedBy = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM #Deal1
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Deal] (
					[IdDeal]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdLead]
					,[IdListing]
					,[AddressDisplay]
					,[ListingPrice]
					,[MLSId]
					,[ContractPrice]
					,[ClosingDate]
					,[IdDealSide]
					,[IdAgentBuy]
					,[IdAgentList]
					,[CommissionBuy]
					,[CommissionList]
					,[DateCreated]
					,[CreatedBy]
					,[Active]
					,[IdDealStatus]
					,[IdDealType]
					,[paiddate]
					,[StartDate]
					,[AccountHierarchy]
					,[ReferralAmount]
					,[ReferralRate]
					)
				SELECT [IdDeal]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdLead]
					,[IdListing]
					,[AddressDisplay]
					,[ListingPrice]
					,[MLSId]
					,[ContractPrice]
					,[ClosingDate]
					,[IdDealSide]
					,[IdAgentBuy]
					,[IdAgentList]
					,[CommissionBuy]
					,[CommissionList]
					,[DateCreated]
					,[CreatedBy]
					,[Active]
					,[IdDealStatus]
					,[IdDealType]
					,[paiddate]
					,[StartDate]
					,[AccountHierarchy]
					,[ReferralAmount]
					,[ReferralRate]
				FROM #Deal1

				DELETE
				FROM Deal
				WHERE IdDeal IN (
						SELECT IdDeal
						FROM #Deal1
						)
			END

			----CalendarEvent
			SELECT [IdCalendarEvent]
				,[IdEventType]
				,[Title]
				,[Description]
				,[IsPrivate]
				,[IsAllDay]
				,[StartDate]
				,[EndDate]
				,[IdLead]
				,[DateCreated]
				,[IdEventStatus]
				,[IdCampaign]
				,[IdDripMarketingWorkflowTask]
				,[IdListing]
				,[IdRecurringEvent]
				,[RecurringEventStatus]
				,[ExternalSyncId]
				,[DateModified]
				,[IdRSVPEvent]
				,[IdAppUser]
				,[IdContact]
				,[AccountHierarchy]
			INTO #CalendarEvent1
			FROM CalendarEvent
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #CalendarEvent1
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CalendarEvent] (
					[IdCalendarEvent]
					,[IdEventType]
					,[Title]
					,[Description]
					,[IsPrivate]
					,[IsAllDay]
					,[StartDate]
					,[EndDate]
					,[IdLead]
					,[DateCreated]
					,[IdEventStatus]
					,[IdCampaign]
					,[IdDripMarketingWorkflowTask]
					,[IdListing]
					,[IdRecurringEvent]
					,[RecurringEventStatus]
					,[ExternalSyncId]
					,[DateModified]
					,[IdRSVPEvent]
					,[IdAppUser]
					,[IdContact]
					,[AccountHierarchy]
					)
				SELECT [IdCalendarEvent]
					,[IdEventType]
					,[Title]
					,[Description]
					,[IsPrivate]
					,[IsAllDay]
					,[StartDate]
					,[EndDate]
					,[IdLead]
					,[DateCreated]
					,[IdEventStatus]
					,[IdCampaign]
					,[IdDripMarketingWorkflowTask]
					,[IdListing]
					,[IdRecurringEvent]
					,[RecurringEventStatus]
					,[ExternalSyncId]
					,[DateModified]
					,[IdRSVPEvent]
					,[IdAppUser]
					,[IdContact]
					,[AccountHierarchy]
				FROM #CalendarEvent1

				DELETE
				FROM CalendarEvent
				WHERE IdCalendarEvent IN (
						SELECT IdCalendarEvent
						FROM #CalendarEvent1
						)
			END

			-----Campaign:
			SELECT [IdCampaign]
				,[Name]
				,[IdLead]
				,[Active]
				,[DateCreated]
				,[CreatedBy]
				,[IdCampaignType]
				,[IdAccountGroup]
				,[IdListing]
				,[IdAppUser]
				,[IdAccount]
				,[AccountHierarchy]
			INTO #campaign1
			FROM Campaign WITH (NOLOCK)
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Active = 'Y'

			IF EXISTS (
					SELECT 1
					FROM #campaign1
					)
			BEGIN
				----CampaignEmailImpressions
				SELECT [IdCampaignEmailImpression]
					,[IdCampaignEmail]
					,[IdCampaign]
					,[ValidationStatus]
					,[ClickThroughURL]
					,[DateLogged]
					,[Region]
				INTO #CampaignEmailImpressions1
				FROM CampaignEmailImpressions
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				IF EXISTS (
						SELECT 1
						FROM #CampaignEmailImpressions1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CampaignEmailImpressions] (
						[IdCampaignEmailImpression]
						,[IdCampaignEmail]
						,[IdCampaign]
						,[ValidationStatus]
						,[ClickThroughURL]
						,[DateLogged]
						,[Region]
						)
					SELECT [IdCampaignEmailImpression]
						,[IdCampaignEmail]
						,[IdCampaign]
						,[ValidationStatus]
						,[ClickThroughURL]
						,[DateLogged]
						,[Region]
					FROM #CampaignEmailImpressions1

					DELETE
					FROM CampaignEmailImpressions
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #CampaignEmailImpressions1
							)
				END

				----Campaign_MassEmail
				SELECT [IdCampaign]
					,[PreviewEmailHTML]
					,[PublicAccessToken]
					,[PreviewEmailSubject]
					,[IdEmailTemplate]
					,[PreviewImageUrl]
				INTO #Campaign_MassEmail1
				FROM Campaign_MassEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				IF EXISTS (
						SELECT 1
						FROM #Campaign_MassEmail1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign_MassEmail] (
						[IdCampaign]
						,[PreviewEmailHTML]
						,[PublicAccessToken]
						,[PreviewEmailSubject]
						,[IdEmailTemplate]
						,[PreviewImageUrl]
						)
					SELECT [IdCampaign]
						,[PreviewEmailHTML]
						,[PublicAccessToken]
						,[PreviewEmailSubject]
						,[IdEmailTemplate]
						,[PreviewImageUrl]
					FROM #Campaign_MassEmail1

					DELETE
					FROM Campaign_MassEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Campaign_MassEmail1
							)
				END

				----Campaign_ListingSearch
				SELECT [IdCampaign]
					,[Frequency]
					,[SearchRegionId]
					,[SearchAddress]
					,[SearchKeyword]
					,[SearchPropertyType]
					,[SearchLifeStyle]
					,[SearchChannel]
					,[SearchBedroom]
					,[SearchBathroom]
					,[SearchPriceMin]
					,[SearchPriceMax]
					,[OpenHouse]
					,[DataSourceType]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
				INTO #Campaign_ListingSearch1
				FROM Campaign_ListingSearch
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				IF EXISTS (
						SELECT 1
						FROM #Campaign_ListingSearch1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign_ListingSearch] (
						[IdCampaign]
						,[Frequency]
						,[SearchRegionId]
						,[SearchAddress]
						,[SearchKeyword]
						,[SearchPropertyType]
						,[SearchLifeStyle]
						,[SearchChannel]
						,[SearchBedroom]
						,[SearchBathroom]
						,[SearchPriceMin]
						,[SearchPriceMax]
						,[OpenHouse]
						,[DataSourceType]
						,[SerializedFilters]
						,[DateProcessed]
						,[DateReset]
						)
					SELECT [IdCampaign]
						,[Frequency]
						,[SearchRegionId]
						,[SearchAddress]
						,[SearchKeyword]
						,[SearchPropertyType]
						,[SearchLifeStyle]
						,[SearchChannel]
						,[SearchBedroom]
						,[SearchBathroom]
						,[SearchPriceMin]
						,[SearchPriceMax]
						,[OpenHouse]
						,[DataSourceType]
						,[SerializedFilters]
						,[DateProcessed]
						,[DateReset]
					FROM #Campaign_ListingSearch1

					DELETE
					FROM Campaign_ListingSearch
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Campaign_ListingSearch1
							)
				END

				----CampaignEmail
				SELECT [IdCampaignEmail]
					,[IdCampaign]
					,[IdRecords]
					,[DateCreated]
					,[ValidationGuid]
					,[ValidationStatus]
					,[DateValidated]
					,[IdContact]
					,[IdMessage]
					,[IdDripEmail]
					,[ContactName]
					,[ContactEmail]
					,[ContactPhone]
					,[ContactIdAgent]
				INTO #CampaignEmail1
				FROM CampaignEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				IF EXISTS (
						SELECT 1
						FROM #CampaignEmail1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_CampaignEmail] (
						[IdCampaignEmail]
						,[IdCampaign]
						,[IdRecords]
						,[DateCreated]
						,[ValidationGuid]
						,[ValidationStatus]
						,[DateValidated]
						,[IdContact]
						,[IdMessage]
						,[IdDripEmail]
						,[ContactName]
						,[ContactEmail]
						,[ContactPhone]
						,[ContactIdAgent]
						)
					SELECT [IdCampaignEmail]
						,[IdCampaign]
						,[IdRecords]
						,[DateCreated]
						,[ValidationGuid]
						,[ValidationStatus]
						,[DateValidated]
						,[IdContact]
						,[IdMessage]
						,[IdDripEmail]
						,[ContactName]
						,[ContactEmail]
						,[ContactPhone]
						,[ContactIdAgent]
					FROM #CampaignEmail1

					DELETE
					FROM CampaignEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #CampaignEmail1
							)
				END

				----Queue_DripEmail
				SELECT [IdDripEmail]
					,[IdContacts]
					,[IdStatusGroups]
					,[IdContactGroups]
					,[IdTagGroups]
					,[AuthenticationToken]
					,[IdCampaign]
					,[ActivityComments]
					,[Subject]
					,[Body]
					,[CCAddress]
					,[BCCAddress]
					,[ReplyToAddress]
					,[IdRecords]
					,[ProcessStatus]
					,[IncludeChildrenContactsOnly]
					,[ScheduledDateTime]
					,[IdLeadTypeGroups]
					,[FromAddress]
					,[IdDripMarketingWorkflowTask]
					,[DateCreated]
					,[IdEmailTemplate]
					,[IdAppUser]
					,[IdContactTypeGroups]
				INTO #Queue_DripEmail1
				FROM Queue_DripEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				SELECT a.[IdDripEmail]
					,a.[IdContacts]
					,a.[IdStatusGroups]
					,a.[IdContactGroups]
					,a.[IdTagGroups]
					,a.[AuthenticationToken]
					,[IdCampaign]
					,[ActivityComments]
					,[Subject]
					,[Body]
					,[CCAddress]
					,[BCCAddress]
					,[ReplyToAddress]
					,[IdRecords]
					,[ProcessStatus]
					,[IncludeChildrenContactsOnly]
					,[ScheduledDateTime]
					,[IdLeadTypeGroups]
					,[FromAddress]
					,[IdDripMarketingWorkflowTask]
					,a.[DateCreated]
					,[IdEmailTemplate]
					,a.[IdAppUser]
					,[IdContactTypeGroups]
				INTO #Queue_DripEmail_011
				FROM Queue_DripEmail a
				INNER JOIN AppUser b ON a.AuthenticationToken = b.AuthenticationToken
				WHERE b.IdAppuser = @IdAppuser

				IF EXISTS (
						SELECT 1
						FROM #Queue_DripEmail1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Queue_DripEmail] (
						[IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
						)
					SELECT [IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
					FROM #Queue_DripEmail1

					DELETE
					FROM Queue_DripEmail
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #Queue_DripEmail1
							)
				END

				IF EXISTS (
						SELECT 1
						FROM #Queue_DripEmail_011
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Queue_DripEmail] (
						[IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
						)
					SELECT [IdDripEmail]
						,[IdContacts]
						,[IdStatusGroups]
						,[IdContactGroups]
						,[IdTagGroups]
						,[AuthenticationToken]
						,[IdCampaign]
						,[ActivityComments]
						,[Subject]
						,[Body]
						,[CCAddress]
						,[BCCAddress]
						,[ReplyToAddress]
						,[IdRecords]
						,[ProcessStatus]
						,[IncludeChildrenContactsOnly]
						,[ScheduledDateTime]
						,[IdLeadTypeGroups]
						,[FromAddress]
						,[IdDripMarketingWorkflowTask]
						,[DateCreated]
						,[IdEmailTemplate]
						,[IdAppUser]
						,[IdContactTypeGroups]
					FROM #Queue_DripEmail_011

					DELETE 
					FROM Queue_DripEmail 
					WHERE IdDripEmail IN(SELECT IdDripEmail FROM #Queue_DripEmail_011)

				END

				IF EXISTS (
						SELECT 1
						FROM #Campaign1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Campaign] (
						[IdCampaign]
						,[Name]
						,[IdLead]
						,[Active]
						,[DateCreated]
						,[CreatedBy]
						,[IdCampaignType]
						,[IdAccountGroup]
						,[IdListing]
						,[IdAppUser]
						,[IdAccount]
						,[AccountHierarchy]
						)
					SELECT [IdCampaign]
						,[Name]
						,[IdLead]
						,[Active]
						,[DateCreated]
						,[CreatedBy]
						,[IdCampaignType]
						,[IdAccountGroup]
						,[IdListing]
						,[IdAppUser]
						,[IdAccount]
						,[AccountHierarchy]
					FROM #Campaign1

					DELETE
					FROM Campaign
					WHERE IdCampaign IN (
							SELECT IdCampaign
							FROM #campaign1
							)
				END
			END

			------ListingAlerts
			SELECT [Frequency]
				,[SerializedFilters]
				,[DateProcessed]
				,[DateReset]
				,[SerializedSearchParameters]
				,[Name]
				,[Idlead]
				,[active]
				,[DateCreated]
				,[CreatedBy]
				,[IdCampaignType]
				,[IdAccountGroup]
				,[IdAppUser]
				,[IdCampaign]
				,[IdAccount]
				,[AlterType]
				,[IdAlertType] AlertType
				,[IdTemplate]
			INTO #ListingAlerts1
			FROM CRM_ListingAlert.dbo.ListingAlerts
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #ListingAlerts1
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ListingAlerts] (
					[Frequency]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
					,[SerializedSearchParameters]
					,[Name]
					,[Idlead]
					,[active]
					,[DateCreated]
					,[CreatedBy]
					,[IdCampaignType]
					,[IdAccountGroup]
					,[IdAppUser]
					,[IdCampaign]
					,[IdAccount]
					,[AlterType]
					,[AlertType]
					,[IdTemplate]
					)
				SELECT [Frequency]
					,[SerializedFilters]
					,[DateProcessed]
					,[DateReset]
					,[SerializedSearchParameters]
					,[Name]
					,[Idlead]
					,[active]
					,[DateCreated]
					,[CreatedBy]
					,[IdCampaignType]
					,[IdAccountGroup]
					,[IdAppUser]
					,[IdCampaign]
					,[IdAccount]
					,[AlterType]
					,[AlertType]
					,[IdTemplate]
				FROM #ListingAlerts1

				DELETE
				FROM CRM_ListingAlert.dbo.ListingAlerts
				WHERE idcampaign IN (
						SELECT idcampaign
						FROM #ListingAlerts1
						)
			END

			-------EmailTemplate
			SELECT [IdEmailTemplate]
				,[IdAccount]
				,[IdAccountGroup]
				,[Name]
				,[DefaultFrom]
				,[DefaultCC]
				,[DefaultBCC]
				,[Subject]
				,[Body]
				,[DateModified]
				,[IdEmailTemplateType]
				,[Active]
				,[CreatedBy]
				,[PreviewImageUrl]
				,[ShouldGeneratePreviewImage]
				,[IsShared]
				,[IdEmailTemplateGroup]
				,[ListingSectionList]
				,[IdEmailTemplateLinked]
				,[IdListing]
				,[useTemplateStudio]
				,[IdAppUser]
				,[NoOfPages]
				,[AdditionalData]
				,[AccountHierarchy]
				,[SocialMediaShareImageUrl]
			INTO #Emailtemplate1
			FROM EmailTemplate
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Active = 'Y'

			IF EXISTS (
					SELECT 1
					FROM #Emailtemplate1
					)
			BEGIN
				----FavoriteEmailTemplates
				SELECT [IdAppUser]
					,[IdEmailTemplate]
				INTO #FavoriteEmailTemplates1
				FROM FavoriteEmailTemplates
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				IF EXISTS (
						SELECT 1
						FROM #FavoriteEmailTemplates1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_FavoriteEmailTemplates] (
						[IdAppUser]
						,[IdEmailTemplate]
						)
					SELECT [IdAppUser]
						,[IdEmailTemplate]
					FROM #FavoriteEmailTemplates1

					DELETE
					FROM FavoriteEmailTemplates
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #FavoriteEmailTemplates1
							)
				END

				----EmailTemplate_Listings
				SELECT [IdNo]
					,[IdEmailTemplate]
					,[IdListing]
					,[IdApprovalStatus]
				INTO #EmailTemplate_Listings1
				FROM EmailTemplate_Listings
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate_Listings1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate_Listings] (
						[IdNo]
						,[IdEmailTemplate]
						,[IdListing]
						,[IdApprovalStatus]
						)
					SELECT [IdNo]
						,[IdEmailTemplate]
						,[IdListing]
						,[IdApprovalStatus]
					FROM #EmailTemplate_Listings1

					DELETE a
					FROM EmailTemplate_Listings a
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #EmailTemplate_Listings1
							)
				END

				----EmailTemplate_Users
				SELECT [IdEmailTemplate]
					,[IdAppUser]
				INTO #EmailTemplate_Users1
				FROM EmailTemplate_Users
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate_Users1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate_Users] (
						[IdEmailTemplate]
						,[IdAppUser]
						)
					SELECT [IdEmailTemplate]
						,[IdAppUser]
					FROM #EmailTemplate_Users1

					DELETE a
					FROM EmailTemplate_Users a
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #EmailTemplate_Users1
							)
				END

				IF EXISTS (
						SELECT 1
						FROM #EmailTemplate1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_EmailTemplate] (
						[IdEmailTemplate]
						,[IdAccount]
						,[IdAccountGroup]
						,[Name]
						,[DefaultFrom]
						,[DefaultCC]
						,[DefaultBCC]
						,[Subject]
						,[Body]
						,[DateModified]
						,[IdEmailTemplateType]
						,[Active]
						,[CreatedBy]
						,[PreviewImageUrl]
						,[ShouldGeneratePreviewImage]
						,[IsShared]
						,[IdEmailTemplateGroup]
						,[ListingSectionList]
						,[IdEmailTemplateLinked]
						,[IdListing]
						,[useTemplateStudio]
						,[IdAppUser]
						,[NoOfPages]
						,[AdditionalData]
						,[AccountHierarchy]
						,[SocialMediaShareImageUrl]
						)
					SELECT [IdEmailTemplate]
						,[IdAccount]
						,[IdAccountGroup]
						,[Name]
						,[DefaultFrom]
						,[DefaultCC]
						,[DefaultBCC]
						,[Subject]
						,[Body]
						,[DateModified]
						,[IdEmailTemplateType]
						,[Active]
						,[CreatedBy]
						,[PreviewImageUrl]
						,[ShouldGeneratePreviewImage]
						,[IsShared]
						,[IdEmailTemplateGroup]
						,[ListingSectionList]
						,[IdEmailTemplateLinked]
						,[IdListing]
						,[useTemplateStudio]
						,[IdAppUser]
						,[NoOfPages]
						,[AdditionalData]
						,[AccountHierarchy]
						,[SocialMediaShareImageUrl]
					FROM #Emailtemplate1

					DELETE
					FROM EmailTemplate
					WHERE IdEmailTemplate IN (
							SELECT IdEmailTemplate
							FROM #Emailtemplate1
							)
				END
			END

			-----Document:
			SELECT [IdDocument]
				,[IdDocumentTemplate]
				,[IdDocumentType]
				,[DocumentName]
				,[DocumentContent]
				,[DateCreated]
				,[DateModified]
				,[DocumentMetaData]
				,[IdAppuser]
				,[Active]
				,[PrintApprovalStatus]
				,[IdApprovalStatus]
				,[NoOfPages]
			INTO #PrintDocuments1
			FROM PrintDocuments
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #PrintDocuments1
					)
			BEGIN
				----Listing_PrintDocuments
				SELECT [IdPrintDocument]
					,[IdListing]
				INTO #Listing_PrintDocuments1
				FROM Listing_PrintDocuments
				WHERE IdPrintDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments1
						)

				IF EXISTS (
						SELECT 1
						FROM #Listing_PrintDocuments1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Listing_PrintDocuments] (
						[IdPrintDocument]
						,[IdListing]
						)
					SELECT [IdPrintDocument]
						,[IdListing]
					FROM #Listing_PrintDocuments1

					DELETE
					FROM Listing_PrintDocuments
					WHERE IdPrintDocument IN (
							SELECT [IdPrintDocument]
							FROM #Listing_PrintDocuments1
							)
				END

				----#PrintDocuments
				IF EXISTS (
						SELECT 1
						FROM #PrintDocuments1
						)
				BEGIN
					INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_PrintDocuments] (
						[IdDocument]
						,[IdDocumentTemplate]
						,[IdDocumentType]
						,[DocumentName]
						,[DocumentContent]
						,[DateCreated]
						,[DateModified]
						,[DocumentMetaData]
						,[IdAppuser]
						,[Active]
						,[PrintApprovalStatus]
						,[IdApprovalStatus]
						,[NoOfPages]
						)
					SELECT [IdDocument]
						,[IdDocumentTemplate]
						,[IdDocumentType]
						,[DocumentName]
						,[DocumentContent]
						,[DateCreated]
						,[DateModified]
						,[DocumentMetaData]
						,[IdAppuser]
						,[Active]
						,ISNULL([PrintApprovalStatus],0)
						,[IdApprovalStatus]
						,[NoOfPages]
					FROM #PrintDocuments1

					DELETE
					FROM PrintDocuments
					WHERE IdDocument IN (
							SELECT Iddocument
							FROM #PrintDocuments1
							)
				END
			END

			-----Tags:
			SELECT [IdTag]
				,[Name]
				,[IsPredefined]
				,[IdAccountGroup]
				,[IdAccount]
				,[IdAppUser]
				,[IsCompany]
				,[IsRestricted]
				,[Key]
				,[IsCompanySendOnly]
				,[AccountHierarchy]
				,[IsRoleTag]
			INTO #Configuration_Tags1
			FROM Configuration_Tags
			WHERE IdAppuser = @IdAppuser
				AND (
					IsCompany = 0
					OR ISNULL(IsCompany, '') = ''
					)
				AND (
					IsCompanySendOnly = 0
					OR ISNULL(IsCompanySendOnly, '') = ''
					)

			SELECT *
			INTO #TagContacts1
			FROM ContactTag
			WHERE IdTag IN (
					SELECT IdTag
					FROM #Configuration_Tags1
					)

			IF EXISTS (
					SELECT 1
					FROM #Configuration_Tags1
					)
			BEGIN
				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_Configuration_Tags] (
					[IdTag]
					,[Name]
					,[IsPredefined]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdAppUser]
					,[IsCompany]
					,[IsRestricted]
					,[Key]
					,[IsCompanySendOnly]
					,[AccountHierarchy]
					,[IsRoleTag]
					)
				SELECT [IdTag]
					,[Name]
					,[IsPredefined]
					,[IdAccountGroup]
					,[IdAccount]
					,[IdAppUser]
					,[IsCompany]
					,[IsRestricted]
					,[Key]
					,[IsCompanySendOnly]
					,[AccountHierarchy]
					,[IsRoleTag]
				FROM #Configuration_Tags1

				INSERT INTO [CRM_Archive].[dbo].[DeletedUserData_ContactTag] (
					[IdNo]
					,[IdContact]
					,[Tag]
					,[Active]
					,[IdTag]
					)
				SELECT [IdNo]
					,[IdContact]
					,[Tag]
					,[Active]
					,[IdTag]
				FROM #TagContacts1

				DELETE
				FROM ContactTag
				WHERE Idcontact IN (
						SELECT Idcontact
						FROM #TagContacts1
						)

				DELETE
				FROM Configuration_Tags
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags1
						)
			
			END

			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,IsProcessed
				,[Source]
				,DateCreated
				)
			SELECT IdContact
				,'update'
				,0
				,'usp_CRM_RemoveInactiveUserData'
				,Getdate()
			FROM #TagContacts1	
		END

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		SELECT ERROR_MESSAGE()
	END CATCH
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_RemoveInactiveUserData
	TO [crm]