SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RemoveInactiveUserData') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemoveInactiveUserData
GO

CREATE PROCEDURE dbo.[usp_CRM_RemoveInactiveUserData] @IdAppuser INT
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		BEGIN TRAN

		DECLARE @RecordType INT

		SET @Recordtype = (
				SELECT RecordType
				FROM Appuser
				WHERE IdAppuser = @IdAppuser
				)

		IF (
				@Recordtype = 2
				AND @IdAgent NOT LIKE '%admin%'
				AND ISNULL(@IdAgent, '') <> ''
				)
		BEGIN
			----Deal:
			SELECT *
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
				DELETE
				FROM Deal
				WHERE IdDeal IN (
						SELECT IdDeal
						FROM #Deal
						)
			END

			----CalendarEvent
			SELECT *
			INTO #CalendarEvent
			FROM CalendarEvent
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #CalendarEvent
					)
			BEGIN
				DELETE
				FROM CalendarEvent
				WHERE IdCalendarEvent IN (
						SELECT IdCalendarEvent
						FROM #CalendarEvent
						)
			END

			-----Campaign:
			SELECT *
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
				DELETE a
				FROM CampaignEmailImpressions a
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				DELETE
				FROM Campaign_MassEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				DELETE
				FROM Campaign_ListingSearch
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				DELETE
				FROM CampaignEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				DELETE
				FROM Queue_DripEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)

				DELETE a
				FROM Queue_DripEmail a
				INNER JOIN AppUser b ON a.AuthenticationToken = b.AuthenticationToken
				WHERE b.IdAppuser = @IdAppuser

				DELETE
				FROM Campaign
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign
						)
			END

			------ListingAlerts
			SELECT *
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
				DELETE
				FROM CRM_ListingAlert.dbo.ListingAlerts
				WHERE idcampaign IN (
						SELECT idcampaign
						FROM #ListingAlerts
						)
			END

			-------EmailTemplate
			SELECT *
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
				DELETE
				FROM FavoriteEmailTemplates
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				DELETE a
				FROM EmailTemplate_Listings a
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				DELETE a
				FROM EmailTemplate_Users a
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)

				DELETE
				FROM EmailTemplate
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate
						)
			END

			-----Workflow
			SELECT *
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
				DELETE
				FROM DripMarketingWorkflowTask
				WHERE IdDripMarketingWorkflow IN (
						SELECT IdDripMarketingWorkflow
						FROM #DripMarketingWorkflow
						)

				DELETE
				FROM DripMarketingWorkflow
				WHERE IdDripMarketingWorkflow IN (
						SELECT IdDripMarketingWorkflow
						FROM #DripMarketingWorkflow
						)
			END

			----ServiceProvider
			SELECT b.*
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
				DELETE
				FROM ServiceProviderReview
				WHERE IdServiceProvider IN (
						SELECT IdServiceProvider
						FROM #ServiceProvider
						)

				DELETE
				FROM ServiceProvider
				WHERE IdServiceProvider IN (
						SELECT IdServiceProvider
						FROM #ServiceProvider
						)
			END

			-----Document:
			SELECT *
			INTO #PrintDocuments
			FROM PrintDocuments
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #PrintDocuments
					)
			BEGIN
				DELETE
				FROM Listing_PrintDocuments
				WHERE IdPrintDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments
						)

				DELETE
				FROM PrintDocuments
				WHERE IdDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments
						)
			END

			-----File:
			SELECT *
			INTO #File_Public
			FROM File_Public
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAgent = @IdAgent

			IF EXISTS (
					SELECT 1
					FROM #File_Public
					)
			BEGIN
				DELETE
				FROM File_Public
				WHERE IdFile IN (
						SELECT IdFile
						FROM #File_Public
						)
			END

			SELECT *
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
				DELETE
				FROM File_Protected
				WHERE IdFile IN (
						SELECT IdFile
						FROM #File_Protected
						)
			END

			-----Tags:
			SELECT *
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

			IF EXISTS (
					SELECT 1
					FROM #Configuration_Tags
					)
			BEGIN
				DELETE
				FROM ContactTag
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags
						)

				DELETE
				FROM Configuration_Tags
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags
						)
			END

			------Contact :
			SELECT *
			INTO #Contact
			FROM Contact WITH (NOLOCK)
			WHERE IdAgent = @IdAgent
				AND Active = 1
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM #Contact
					)
			BEGIN
				DELETE
				FROM Contact_ExternalSync
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM Contact_Note
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM Contact_Users
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactClientCustomerType
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactPropertyDescriptionType
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactPropertyType
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactChannel
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactAddresses
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactEmails
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactFamilyMembers
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactLifeStyle
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactLocation
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactPhones
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactPreference
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactSecondaryOwners
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactTag
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM ContactTypes
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM SellerPreference
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM RenterPreference
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM LandlordPreference
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE a
				FROM LeadActivity a
				INNER JOIN Lead b ON a.IdLead = b.IdLead
				INNER JOIN #Contact c ON b.IdContact = c.IdContact

				DELETE a
				FROM LeadRecordAssociation a
				INNER JOIN Lead b ON a.IdLead = b.IdLead
				INNER JOIN #Contact c ON b.IdContact = c.IdContact

				DELETE a
				FROM Lead a
				INNER JOIN #Contact b ON a.IdContact = b.IdContact

				DELETE
				FROM ContactChangeLogs
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				DELETE
				FROM Contact
				WHERE Idcontact IN (
						SELECT IdContact
						FROM #Contact
						)

				INSERT INTO ContactChangeLogs (
					IdContact
					,Action
					,IsProcessed
					,Source
					,DateCreated
					)
				SELECT IdContact
					,'Delete'
					,0
					,'usp_CRM_RemoveInactiveUserData'
					,Getdate()
				FROM #Contact
			END

			-----Appuser
			DELETE
			FROM Auxiliary_Agent
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			DELETE a
			FROM AppUser_ExchangeSync a
			WHERE IdAppuser = @IdAppuser

			DELETE a
			FROM AppUser_GoogleSync a
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Facebook_Audit
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AOD_Assistants
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM CrossMarketing_Listings
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Templates
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM Configuration_ContactStatus_AppUser
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Facebook_Tokens
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM BrainTree_Transactions
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Project_Submissions
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM BrainTree_AppUser_Customer
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Project_WorkflowTransitions
			WHERE DefaultAssignee = @IdAppuser

			DELETE
			FROM AppUser_Features
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Designers
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE UpdatedBy = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE Assignee = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM AE_Reviews
			WHERE ReviewBy = @IdAppuser

			DELETE
			FROM AE_Project_Config
			WHERE DefaultAssignee = @IdAppuser

			DELETE
			FROM AE_Submissions
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM Project_Reviews
			WHERE ReviewBy = @IdAppuser

			DELETE
			FROM Project_ProcessReviewSubmission
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Contact_Users
			WHERE SharedIdAppUser = @IdAppuser

			DELETE
			FROM Project_Worklog
			WHERE LoggedBy = @IdAppuser

			DELETE
			FROM AE_Worklog
			WHERE LoggedBy = @IdAppuser

			DELETE
			FROM Project_TransitionLog
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AppUser_Context_Roles
			WHERE IdAppUserContext IN (
					SELECT IdAppUserContext
					FROM AppUser_Contexts
					WHERE IdAppuser = @IdAppuser
					)

			DELETE
			FROM AppUser_Contexts
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			DELETE
			FROM Appuser
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
		END
		ELSE
		BEGIN
			----Deal:
			SELECT *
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
				DELETE
				FROM Deal
				WHERE IdDeal IN (
						SELECT IdDeal
						FROM #Deal1
						)
			END

			----CalendarEvent
			SELECT *
			INTO #CalendarEvent1
			FROM CalendarEvent
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #CalendarEvent1
					)
			BEGIN
				DELETE
				FROM CalendarEvent
				WHERE IdCalendarEvent IN (
						SELECT IdCalendarEvent
						FROM #CalendarEvent1
						)
			END

			-----Campaign:
			SELECT *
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
				DELETE a
				FROM CampaignEmailImpressions a
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				DELETE
				FROM Campaign_MassEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				DELETE
				FROM Campaign_ListingSearch
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				DELETE
				FROM CampaignEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				DELETE
				FROM Queue_DripEmail
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)

				DELETE a
				FROM Queue_DripEmail a
				INNER JOIN AppUser b ON a.AuthenticationToken = b.AuthenticationToken
				WHERE b.IdAppuser = @IdAppuser

				DELETE
				FROM Campaign
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM #campaign1
						)
			END

			------ListingAlerts
			SELECT *
			INTO #ListingAlerts1
			FROM CRM_ListingAlert.dbo.ListingAlerts
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #ListingAlerts1
					)
			BEGIN
				DELETE
				FROM CRM_ListingAlert.dbo.ListingAlerts
				WHERE idcampaign IN (
						SELECT idcampaign
						FROM #ListingAlerts1
						)
			END

			-------EmailTemplate
			SELECT *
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
				DELETE
				FROM FavoriteEmailTemplates
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				DELETE a
				FROM EmailTemplate_Listings a
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				DELETE a
				FROM EmailTemplate_Users a
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)

				DELETE
				FROM EmailTemplate
				WHERE IdEmailTemplate IN (
						SELECT IdEmailTemplate
						FROM #Emailtemplate1
						)
			END

			-----Document:
			SELECT *
			INTO #PrintDocuments1
			FROM PrintDocuments
			WHERE IdAppuser = @IdAppuser

			IF EXISTS (
					SELECT 1
					FROM #PrintDocuments1
					)
			BEGIN
				DELETE
				FROM Listing_PrintDocuments
				WHERE IdPrintDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments1
						)

				DELETE
				FROM PrintDocuments
				WHERE IdDocument IN (
						SELECT Iddocument
						FROM #PrintDocuments1
						)
			END

			-----Tags:
			SELECT *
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

			IF EXISTS (
					SELECT 1
					FROM #Configuration_Tags1
					)
			BEGIN
				DELETE
				FROM ContactTag
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags1
						)

				DELETE
				FROM Configuration_Tags
				WHERE IdTag IN (
						SELECT IdTag
						FROM #Configuration_Tags1
						)
			END

			-----Appuser
			DELETE a
			FROM AppUser_ExchangeSync a
			WHERE IdAppuser = @IdAppuser

			DELETE a
			FROM AppUser_GoogleSync a
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Facebook_Audit
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AOD_Assistants
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM CrossMarketing_Listings
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Templates
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM Configuration_ContactStatus_AppUser
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Facebook_Tokens
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM BrainTree_Transactions
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Project_Submissions
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM BrainTree_AppUser_Customer
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Project_WorkflowTransitions
			WHERE DefaultAssignee = @IdAppuser

			DELETE
			FROM AppUser_Features
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM PropertyMarketing_Designers
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE UpdatedBy = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE Assignee = @IdAppuser

			DELETE
			FROM AE_Tasks
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM AE_Reviews
			WHERE ReviewBy = @IdAppuser

			DELETE
			FROM AE_Project_Config
			WHERE DefaultAssignee = @IdAppuser

			DELETE
			FROM AE_Submissions
			WHERE CreatedBy = @IdAppuser

			DELETE
			FROM Project_Reviews
			WHERE ReviewBy = @IdAppuser

			DELETE
			FROM Project_ProcessReviewSubmission
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM Contact_Users
			WHERE SharedIdAppUser = @IdAppuser

			DELETE
			FROM Project_Worklog
			WHERE LoggedBy = @IdAppuser

			DELETE
			FROM AE_Worklog
			WHERE LoggedBy = @IdAppuser

			DELETE
			FROM Project_TransitionLog
			WHERE IdAppuser = @IdAppuser

			DELETE
			FROM AppUser_Context_Roles
			WHERE IdAppUserContext IN (
					SELECT IdAppUserContext
					FROM AppUser_Contexts
					WHERE IdAppuser = @IdAppuser
					)

			DELETE
			FROM AppUser_Contexts
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			DELETE
			FROM Appuser
			WHERE IdAppuser = @IdAppuser
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
		END

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		SELECT ERROR_MESSAGE()
	END CATCH
END
GRANT EXEC
	ON [dbo].usp_CRM_RemoveInactiveUserData
	TO [crm]