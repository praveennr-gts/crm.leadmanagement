SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateContact] @IdContact INT
	,@SubscribedToEmails BIT = NULL
	,@FirstName NVARCHAR(100) = NULL
	,@LastName NVARCHAR(100) = NULL
	,@ExtraInfo VARCHAR(MAX) = NULL
	,@ContactTags ContactTagTVP READONLY
	,@Active BIT = 1
	,@ExternalSyncId VARCHAR(500) = NULL
	,@IdAgent VARCHAR(500) = NULL
	,@IdAppUserContext INT = NULL
	,@Consultant VARCHAR(200) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = NULL
	,@CommercialBudget DECIMAL(14, 2) = NULL
	,@Title VARCHAR(32) = NULL
	,@Birthday DATETIME = NULL
	,@Anniversary DATETIME = NULL
	,@IdCompany INT = NULL
	,@IdPurchaseType INT = NULL
	,@PurchaseDate DATETIME = NULL
	,@DateModified DATETIME = NULL
	,@ContactPhones ContactPhoneTVP READONLY
	,@ContactEmails ContactEmailTVP READONLY
	,@AdditionalInfo VARCHAR(Max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount NVARCHAR(300) = NULL
	,@ContactAddresses ContactAddressTVP READONLY
	,@ContactListings ContactListingTVP READONLY
	,@ContactFamilyMembers ContactFamilyMemberTVP READONLY
	,@ContactTypes ContactTypeTVP READONLY
	,@Comments NVARCHAR(MAX) = NULL
	,@IdContactStatus INT = 10
	,@IdLeadType INT = 10
	,@LeadFlag VARCHAR(MAX) = NULL
	,@ContactLocations ContactLocationTVP READONLY
	,@ContactPropertyTypes ContactPropertyTypeTVP READONLY
	,@ContactLifeStyles ContactLifeStyleTVP READONLY
	,@ContactChannels ContactChannelTVP READONLY
	,@ContactClientCustomerTypes ContactClientCustomerTypeTVP READONLY
	,@ContactPropertyDescriptionTypes ContactPropertyDescriptionTypeTVP READONLY
	,@Bedrooms INT = NULL
	,@Bathrooms INT = NULL
	,@MinPriceResidential DECIMAL(18, 0) = NULL
	,@MaxPriceResidential DECIMAL(18, 0) = NULL
	,@MinSqFtResidential DECIMAL(18, 0) = NULL
	,@MaxSqFtResidential DECIMAL(18, 0) = NULL
	,@MinPriceCommercial DECIMAL(18, 0) = NULL
	,@MaxPriceCommercial DECIMAL(18, 0) = NULL
	,@MinSqFtCommercial DECIMAL(18, 0) = NULL
	,@MaxSqFtCommercial DECIMAL(18, 0) = NULL
	,@LotAcreage NVARCHAR(25) = NULL
	,@IsDoormanRequired BIT = NULL
	,@PetsAllowed BIT = NULL
	,@IsPrimaryResidence BIT = NULL
	,@IsIncomeProperty BIT = NULL
	,@IsCurrentlyRenting BIT = NULL
	,@MinCeilingHeight DECIMAL(18, 0) = NULL
	,@MaxCeilingHeight DECIMAL(18, 0) = NULL
	,@HasLoadingDock BIT = NULL
	,@MinPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MaxPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MinCapRate DECIMAL(18, 0) = NULL
	,@MaxCapRate DECIMAL(18, 0) = NULL
	,@ContactNotes ContactNoteTVP READONLY
	,@IdLevelOfInterest INT = NULL
	,@Referral DECIMAL(4, 2) = NULL
	,@SellerPreference ContactPreferenceTVP READONLY
	,@RenterPreference ContactPreferenceTVP READONLY
	,@LandlordPreference ContactPreferenceTVP READONLY
	,@SellerListingPreference ContactListingPreferenceTVP READONLY
	,@RenterListingPreference ContactListingPreferenceTVP READONLY
	,@LandlordListingPreference ContactListingPreferenceTVP READONLY
	,@IdAppUserConsultant INT = NULL
	,@SecondaryOwners SecondaryOwnerTVP readonly
	,@SharedIdAppUsers IntTVP readonly
	,@IdPropertyPurpose INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdUser VARCHAR(500)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@MinId INT
		,@MaxId INT
		,@TagId INT
		,@Idlead INT
		,@ExistingExtraInfo VARCHAR(MAX)
		,@ExistingBirthDate DATE
		,@NewBirthDate DATE
		,@EventName VARCHAR(1000)
		,@DisassociateRestrictedGroupAccess BIT = 0
		,@DisassociateRestrictedTag BIT = 0
		,@IdAgentAccount INT = NULL
		,@OldIdAppUserConsultant INT
		,@OldIdAgent VARCHAR(30)
		,@IdContact_Duplicate INT = NULL
		,@IdContactStatusDefault INT = NULL
		,@IdLeadTypeDefault INT = NULL
		,@CurrentStatus AS INT
		,@CompanyLeadFlag VARCHAR(100)
		,@AccountHierarchy VARCHAR(200)
		,@AgentAccountHierarchy VARCHAR(200)
		,@SecondaryOwnerExists BIT = 0
		,@FeatureConfiguration VARCHAR(MAX)
		,@ConvertToLead BIT = 0
		,@ExistingSubscribedToEmails BIT
		,@ClientIdWebsite INT
		,@PrimaryEmail VARCHAR(100) = ''
		,@IdAppuser INT = NULL
		,@IdDripMarketingWorkflow INT
		,@IdCampaign INT
		,@IdCalendarEvent INT
		
	IF @Birthday = '1753-01-01'
	BEGIN
		SET @Birthday = NULL
	END

	IF @Anniversary = '1753-01-01'
	BEGIN
		SET @Anniversary = NULL
	END

	IF @PurchaseDate = '1753-01-01'
	BEGIN
		SET @PurchaseDate = NULL
	END

	SELECT @IdAppuser = IdAppuser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdContactStatusDefault = IdContactStatus
	FROM Configuration_ContactStatus
	WHERE [Name] = 'New'

	SELECT @IdLeadTypeDefault = IdLeadType
	FROM Configuration_LeadTypes
	WHERE [Key] = 'web'

	SELECT @Idlead = IdLead
	FROM dbo.Lead WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @CurrentStatus = IdContactStatus
	FROM Contact WITH (NOLOCK)
	WHERE @IdContact = IdContact

	IF @FirstName IS NULL
	BEGIN
		SELECT @FirstName = FirstName
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact
	END

	IF @LastName IS NULL
	BEGIN
		SELECT @LastName = LastName
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact
	END

	IF @IdAgent IS NULL
	BEGIN
		SELECT @IdAgent = IdAgent
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact
	END

	SELECT @IdAccount = AC.IdAccount
		,@IdAccountGroup = AC.IdAccountGroup
		,@IdUser = CASE 
			WHEN R.IdRole IS NOT NULL
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM [vw_AppUser_AppUserContexts] AC
	LEFT JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	LEFT JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
		AND R.RoleName LIKE '%Agent%'
		AND R.RoleName NOT IN (
			'Agent Manager'
			,'Agent - Admin'
			)
	WHERE AC.IdAppuserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF NOT EXISTS (
			SELECT 1
			FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SELECT @IdAgentAccount = IdAccount
			,@AgentAccountHierarchy = AccountHierarchy
		FROM AppUser_Contexts WITH (NOLOCK)
		WHERE IdAgent = @IdAgent
			AND IdAccountGroup = @IdAccountGroup


	IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableLeadFunctionality') = 'False'
		SET @ConvertToLead = 1

	SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		
	SELECT @FeatureConfiguration = ISNULL(Configuration, '')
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
			
	IF EXISTS (
			SELECT TOP 1 1
			FROM @SecondaryOwners
			)
		SET @SecondaryOwnerExists = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactSecondaryOwners CS WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT @IdContact_Duplicate = a.IdContact
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.ContactEmails b WITH (NOLOCK) ON a.Idcontact = b.IdContact
			AND b.[Primary] = 1
		INNER JOIN @ContactEmails c ON ISNULL(b.Email, '') = c.Email
			AND c.[Primary] = 1
			AND (
				c.[Action] IN (
					'add'
					,'update'
					)
				OR c.[Action] IS NULL
				)
		LEFT JOIN dbo.ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = a.IdContact
		LEFT JOIN @SecondaryOwners S ON S.IdAppUser = CS.IdAppUser
		LEFT JOIN Lead l ON a.IdContact = l.IdContact
		WHERE ISNULL([FirstName], '') = ISNULL(@FirstName, '')
			AND ISNULL([LastName], '') = ISNULL(@LastName, '')
			AND a.IdAccount = CASE 
				WHEN ISNULL(@IdAgentAccount, '') <> ''
					THEN @IdAgentAccount
				ELSE CASE 
						WHEN l.LeadFlag = 'Company Lead'
							THEN a.IdAccount
						ELSE @IdAccount
						END
				END
			AND a.IdAccountGroup = @IdAccountGroup
			AND ISNULL(a.IdAgent, '') = ISNULL(@IdAgent, '')
			AND a.Active = 1
			AND (
				@SecondaryOwnerExists = 0
				OR S.IdAppUser IS NOT NULL
				)
			AND a.IdContact != @IdContact
	END
	ELSE
	BEGIN
		SELECT @IdContact_Duplicate = a.IdContact
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.ContactEmails b WITH (NOLOCK) ON a.Idcontact = b.IdContact
			AND b.[Primary] = 1
		INNER JOIN @ContactEmails c ON ISNULL(b.Email, '') = c.Email
			AND c.[Primary] = 1
			AND (
				c.[Action] IN (
					'add'
					,'update'
					)
				OR c.[Action] IS NULL
				)
		LEFT JOIN Lead l ON a.IdContact = l.IdContact
		WHERE ISNULL([FirstName], '') = ISNULL(@FirstName, '')
			AND ISNULL([LastName], '') = ISNULL(@LastName, '')
			AND a.IdAccount = CASE 
				WHEN ISNULL(@IdAgentAccount, '') <> ''
					THEN @IdAgentAccount
				--ELSE CASE 
				--		WHEN l.LeadFlag = 'Company Lead'
				--			THEN a.IdAccount
						ELSE @IdAccount
						END
				---END
			AND a.IdAccountGroup = @IdAccountGroup
			AND ISNULL(a.IdAgent, '') = ISNULL(@IdAgent, '')
			AND a.Active = 1
			AND a.IdContact != @IdContact
	END

	SELECT @PrimaryEmail = ISNULL(Email, '')
	FROM @ContactEmails
	WHERE [Primary] = 1
		AND (
			[Action] IN (
				'add'
				,'update'
				)
			OR [Action] IS NULL
			)

	IF (@IdContact_Duplicate IS NOT NULL)
	BEGIN
		SELECT - 1 AS IdContact
			,'Duplicated Contact : ' + @FirstName + ' ' + @LastName + ' / ' + @PrimaryEmail AS [Message]
			,1 AS IsDuplicate
	END
	ELSE
	BEGIN
		BEGIN TRANSACTION UpdateContact;

		BEGIN TRY
			SELECT @ExistingExtraInfo = Extrainfo
				,@OldIdAppUserConsultant = IdAppUserConsultant
				,@OldIdAgent = IdAgent
			FROM dbo.Contact WITH (NOLOCK)
			WHERE IdContact = @IdContact

			SET @DisassociateRestrictedTag = dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'disassociate-restricted-tag')

			DECLARE @BirthDate DATE
				,@CurrentYear INT
				,@CurrentMonth INT
				,@CurrentDay INT
				,@StartDate DATETIME
				,@EndDate DATETIME

			SELECT @BirthDate = @Birthday

			IF @Birthday IS NOT NULL
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM Contact
					WHERE (
							IdContact = @IdContact
							AND CONVERT(DATE, Birthday) = CONVERT(DATE, @Birthday)
							)
					)
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						Idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%Birthday%'
					AND @IdAccountGroup <> 680

				IF @IdAccountGroup = 680
				BEGIN
					UPDATE Log_BirthdayEventsCityHome
					SET Active = 0
						,LastUpdatedOn = GETDATE()
					WHERE IdContact = @IdContact
						AND Active = 1
						AND Birthday <> @Birthday

					SELECT IdContact
						,Birthday
						,IdCampaign
						,IdCalendarEvent
					INTO #DeleteBirthday
					FROM Log_BirthdayEventsCityHome
					WHERE Active = 0
						AND ISNULL(Birthday, '') <> ''
						AND IdContact = @IdContact

					IF EXISTS (
							SELECT TOP 1 1
							FROM #DeleteBirthday
							)
					BEGIN
						UPDATE C
						SET C.ACTIVE = 'N'
						FROM #DeleteBirthday D
						INNER JOIN Campaign C ON C.IdCampaign = D.IdCampaign
						WHERE D.IdContact = @IdContact

						UPDATE C
						SET C.IdEventStatus = - 10
						FROM #DeleteBirthday D
						INNER JOIN CalendarEvent C ON C.IdCalendarEvent = D.IdCalendarEvent
						WHERE D.IdContact = @IdContact

						UPDATE Q
						SET Q.ProcessStatus = - 1
						FROM #DeleteBirthday D
						INNER JOIN Queue_DripEmail Q ON Q.IdCampaign = D.IdCampaign
						WHERE D.IdContact = @IdContact
					END
				END

				IF @Birthday >= '1900-01-01'
				BEGIN
					DECLARE @Birthday1 INT
						,@BirthMonth INT

					SELECT @CurrentYear = DATEPART(year, getdate())
						,@CurrentMonth = DATEPART(month, getdate())
						,@CurrentDay = DATEPART(day, getdate())

					SELECT @Birthday1 = DATEPART(day, @Birthday)
						,@BirthMonth = DATEPART(month, @Birthday)

					IF @CurrentMonth <= @BirthMonth
					BEGIN
						IF @CurrentDay <= @Birthday1
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
					END

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName + ' ' + @LastName, '') + ' Birthday'

					IF @IdAccountGroup <> 680
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @IdAgent
							,@IdAppUserContext = @IdAppUserContext
							,@IdEventType = 10
							,@Title = @EventName
							,@Description = @EventName
							,@IsAllDay = 'N'
							,@StartDate = @StartDate
							,@EndDate = @EndDate
							,@IsPrivate = 'Y'
							,@IdLead = @IdLead
							,@Return = 0
							,@IdContact = @IdContact

					IF @IdAccountGroup = 680
						AND DATEPART(DD, GETDATE()) = DATEPART(DD, @Birthday)
						AND DATEPART(MM, GETDATE()) = DATEPART(MM, @Birthday)
					BEGIN
						SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
						FROM DripMarketingWorkflow
						WHERE NAME = 'Happy Birthday'
							AND IdAccountGroup = 680
							AND [Status] = 10

						EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
							,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							,@CreatedBy = @IdAgent
							,@StartDate = @Birthday
							,@IdListing = ''
							,@IdCampaignType = 50
							,@BCCAddress = NULL
							,@IdAppUserContext = @IdAppUserContext
							,@IdAgent = ''
					END
				END
			END

			IF @IdAccountGroup = 680
				AND @Birthday >= '1900-01-01'
			BEGIN
				SELECT TOP 1 @IdCalendarEvent = IdCalendarEvent
					,@IdCampaign = IdCampaign
				FROM CalendarEvent a
				INNER JOIN DripMarketingWorkflowTask b ON a.IdDripMarketingWorkflowTask = b.IdDripMarketingWorkflowTask
				INNER JOIN DripMarketingWorkflow c ON c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
				WHERE (
						IdContact = @Idcontact
						OR Idlead = @Idlead
						)
					AND IdEventStatus = 10
					AND c.IdAccountGroup = 680
					AND c.STATUS = 10
					AND c.Name = 'Happy Birthday'
				ORDER BY IdCalendarEvent DESC

				INSERT INTO Log_BirthdayEventsCityHome (
					IdContact
					,IdCalendarEvent
					,IdCampaign
					,Birthday
					,Active
					,LastUpdatedOn
					)
				SELECT @Idcontact
					,@IdCalendarEvent
					,@IdCampaign
					,@Birthday
					,1
					,GETDATE()
			END

			IF @Anniversary IS NOT NULL
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM Contact
					WHERE (
							IdContact = @IdContact
							AND CONVERT(DATE, Anniversary) = CONVERT(DATE, @Anniversary)
							)
					)
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%Anniversary%'
					AND @IdAccountGroup <> 680

				IF @IdAccountGroup = 680
				BEGIN
					UPDATE Log_AnniversaryEventsCityHome
					SET Active = 0
						,LastUpdatedOn = GETDATE()
					WHERE IdContact = @IdContact
						AND Active = 1
						AND Anniversary <> @Anniversary

					SELECT IdContact
						,Anniversary
						,IdCampaign
						,IdCalendarEvent
					INTO #DeleteAnniversary
					FROM Log_AnniversaryEventsCityHome
					WHERE Active = 0
						AND ISNULL(Anniversary, '') <> ''
						AND IdContact = @IdContact

					IF EXISTS (
							SELECT TOP 1 1
							FROM #DeleteAnniversary
							)
					BEGIN
						UPDATE C
						SET C.ACTIVE = 'N'
						FROM #DeleteAnniversary D
						INNER JOIN Campaign C ON C.IdCampaign = D.IdCampaign
						WHERE D.IdContact = @IdContact

						UPDATE C
						SET C.IdEventStatus = - 10
						FROM #DeleteAnniversary D
						INNER JOIN CalendarEvent C ON C.IdCalendarEvent = D.IdCalendarEvent
						WHERE D.IdContact = @IdContact

						UPDATE Q
						SET Q.ProcessStatus = - 1
						FROM #DeleteAnniversary D
						INNER JOIN Queue_DripEmail Q ON Q.IdCampaign = D.IdCampaign
						WHERE D.IdContact = @IdContact
					END
				END

				IF @Anniversary >= '1900-01-01'
				BEGIN
					DECLARE @AnniversaryDay INT
						,@AnniversaryMonth INT

					SELECT @CurrentYear = DATEPART(year, getdate())
						,@CurrentMonth = DATEPART(month, getdate())
						,@CurrentDay = DATEPART(day, getdate())

					SELECT @AnniversaryDay = DATEPART(day, @Anniversary)
						,@AnniversaryMonth = DATEPART(month, @Anniversary)

					IF @CurrentMonth <= @AnniversaryMonth
					BEGIN
						IF @CurrentDay <= @AnniversaryDay
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @AnniversaryMonth) + '-' + convert(VARCHAR, @AnniversaryDay) + ' 09:30:00')
					END

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName + ' ' + @LastName, '') + ' Anniversary'

					IF @IdAccountGroup <> 680
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @IdAgent
							,@IdAppUserContext = @IdAppUserContext
							,@IdEventType = 10
							,@Title = @EventName
							,@Description = @EventName
							,@IsAllDay = 'N'
							,@StartDate = @StartDate
							,@EndDate = @EndDate
							,@IsPrivate = 'Y'
							,@IdLead = @IdLead
							,@Return = 0
							,@IdContact = @IdContact

					IF @IdAccountGroup = 680
						AND DATEPART(DD, GETDATE()) = DATEPART(DD, @Anniversary)
						AND DATEPART(MM, GETDATE()) = DATEPART(MM, @Anniversary)
					BEGIN
						SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
						FROM DripMarketingWorkflow
						WHERE NAME = 'Happy Anniversary'
							AND IdAccountGroup = 680
							AND [Status] = 10

						EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
							,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							,@CreatedBy = @IdAgent
							,@StartDate = @Anniversary
							,@IdListing = ''
							,@IdCampaignType = 50
							,@BCCAddress = NULL
							,@IdAppUserContext = @IdAppUserContext
							,@IdAgent = ''
					END
				END
			END

			IF @IdAccountGroup = 680
				AND @Anniversary >= '1900-01-01'
			BEGIN
				SELECT TOP 1 @IdCalendarEvent = IdCalendarEvent
					,@IdCampaign = IdCampaign
				FROM CalendarEvent a
				INNER JOIN DripMarketingWorkflowTask b ON a.IdDripMarketingWorkflowTask = b.IdDripMarketingWorkflowTask
				INNER JOIN DripMarketingWorkflow c ON c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
				WHERE (
						IdContact = @Idcontact
						OR Idlead = @Idlead
						)
					AND IdEventStatus = 10
					AND c.IdAccountGroup = 680
					AND c.STATUS = 10
					AND c.Name = 'Happy Anniversary'
				ORDER BY IdCalendarEvent DESC

				INSERT INTO Log_AnniversaryEventsCityHome (
					IdContact
					,IdCalendarEvent
					,IdCampaign
					,Anniversary
					,Active
					,LastUpdatedOn
					)
				SELECT @Idcontact
					,@IdCalendarEvent
					,@IdCampaign
					,@Anniversary
					,1
					,GETDATE()
			END

			IF (@PurchaseDate IS NOT NULL)
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM Contact
					WHERE (
							IdContact = @IdContact
							AND IdPurchaseType = @IdPurchaseType
							AND CONVERT(DATE, PurchaseDate) = CONVERT(DATE, @PurchaseDate)
							)
					)
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%purchase%'
					AND @IdAccountGroup <> 680

				IF @IdAccountGroup = 680
				BEGIN
					SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
					FROM DripMarketingWorkflow
					WHERE NAME = 'Home Purchase or Rent/Lease'
						AND IdAccountGroup = 680
						AND [Status] = 10

					UPDATE Campaign
					SET Active = 'N'
					WHERE IdAccountGroup = 680
						AND Idlead = @IdLead
						AND Active = 'Y'
						AND IDCampaign IN (
							SELECT IDCampaign
							FROM CalendarEvent
							WHERE IDLEAD = @Idlead
								AND IdEventStatus = 10
								AND IdDripMarketingWorkflowTask IN (
									(
										SELECT IdDripMarketingWorkflowTask
										FROM DripMarketingWorkflowTask
										WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
										)
									)
							)

					UPDATE CalendarEvent
					SET IdEventStatus = - 10
					WHERE (
							Idlead = @Idlead
							OR IdContact = @IdContact
							)
						AND IdDripMarketingWorkflowTask IN (
							SELECT IdDripMarketingWorkflowTask
							FROM DripMarketingWorkflowTask
							WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							)

					UPDATE Queue_DripEmail
					SET ProcessStatus = - 1
					WHERE IdContacts = CAST(@IdContact AS VARCHAR)
						AND IdDripMarketingWorkflowTask IN (
							SELECT IdDripMarketingWorkflowTask
							FROM DripMarketingWorkflowTask
							WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							)
				END

				IF @PurchaseDate >= '1900-01-01'
				BEGIN
					DECLARE @PurchaseDay INT
						,@PurchaseMonth INT

					SELECT @CurrentYear = DATEPART(year, getdate())
						,@CurrentMonth = DATEPART(month, getdate())
						,@CurrentDay = DATEPART(day, getdate())

					SELECT @PurchaseDay = DATEPART(day, @PurchaseDate)
						,@PurchaseMonth = DATEPART(month, @PurchaseDate)

					IF @CurrentMonth <= @PurchaseMonth
					BEGIN
						IF @CurrentDay <= @PurchaseDay
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseDay) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseDay) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseMonth) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @PurchaseMonth) + '-' + convert(VARCHAR, @PurchaseMonth) + ' 09:30:00')
					END

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = CASE 
							WHEN @IdPurchaseType = 1
								THEN ISNULL(@FirstName + ' ' + @LastName, '') + ' Home Purchase Date for "Home" purchase type'
							WHEN @IdPurchaseType = 2
								THEN ISNULL(@FirstName + ' ' + @LastName, '') + ' Lease/Rent Date for "Lease/Rent" purchase type'
							ELSE @FirstName + ' ' + @LastName + ' Purchase Date'
							END

					IF @IdAccountGroup <> 680
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @IdAgent
							,@IdAppUserContext = @IdAppUserContext
							,@IdEventType = 10
							,@Title = @EventName
							,@Description = @EventName
							,@IsAllDay = 'N'
							,@StartDate = @StartDate
							,@EndDate = @EndDate
							,@IsPrivate = 'Y'
							,@IdLead = @IdLead
							,@Return = 0
							,@Idcontact = @IdContact

					IF @IdAccountGroup = 680
					BEGIN
						SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
						FROM DripMarketingWorkflow
						WHERE NAME = 'Home Purchase or Rent/Lease'
							AND IdAccountGroup = 680
							AND [Status] = 10

						EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
							,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							,@CreatedBy = @IdAgent
							,@StartDate = @PurchaseDate
							,@IdListing = ''
							,@IdCampaignType = 50
							,@BCCAddress = NULL
							,@IdAppUserContext = @IdAppUserContext
							,@IdAgent = ''
					END
				END
			END

			SELECT IdAgent
			INTO #Cache_AgentTeamIdAgents
			FROM dbo.TeamAgentAssociation WITH (NOLOCK)
			WHERE IdTeam IN (
					SELECT a.IdTeam
					FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
					INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
					WHERE a.IdAgent = ISNULL(@IdUser, '')
						AND a.IsTeamLeader = 'Y'
						AND b.IdAccountGroup = @IdAccountGroup
					)

			CREATE TABLE #Tag (
				IdNo INT Identity(1, 1)
				,TagName NVARCHAR(100)
				,IdTag INT
				,TagAction VARCHAR(20)
				)

			INSERT INTO #Tag (
				TagName
				,TagAction
				,IdTag
				)
			SELECT NAME
				,[Action]
				,IdTag
			FROM @ContactTags
			
			UNION
			
			SELECT b.Name
				,'add'
				,b.IdTag
			FROM Configuration_LeadConversion a
			INNER JOIN Configuration_Tags b ON a.IdTag = b.IdTag
			LEFT JOIN ContactTag c ON b.IdTag = c.IdTag
				AND c.IdContact = @IdContact
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
					OR a.IdAccount = 0
					)
				AND (
					(
						a.IsAgentTag = 1
						AND Isnull(@IdAgent, '') <> ''
						)
					OR a.IsAgentTag = 0
					)
				AND c.Tag IS NULL
				AND a.Title IS NULL

			SELECT @MinId = MIN(IdNo)
				,@MaxId = MAX(IdNo)
			FROM #Tag
			WHERE TagAction = 'add'

			SELECT @ExistingSubscribedToEmails = SubscribedToEmails
			FROM dbo.Contact WITH (NOLOCK)
			WHERE IdContact = @IdContact

			IF (
					@ExistingSubscribedToEmails = 0
					AND @SubscribedToEmails = 1
					)
			BEGIN
				DELETE CU
				FROM Configuration_UnsubscribedEmails CU
				INNER JOIN @ContactEmails CE ON CU.Email = CE.Email
				WHERE CE.[Primary] = 1
					AND (
						CE.Action IS NULL
						OR CE.Action IN (
							'Add'
							,'Update'
							)
						)
					AND CU.IdWebsite = @ClientIdWebsite
					AND CU.IdAgent = ISNULL(@IdAgent, '')
			END

			--------------------------------------
			-- Update Contact			--------------------------------------
			UPDATE a
			SET a.IdAccount = CASE 
					WHEN ISNULL(@IdAgentAccount, '') <> ''
						THEN @IdAgentAccount
					ELSE CASE 
							WHEN C.LeadFlag = 'Company Lead'
								THEN a.IdAccount
							ELSE @IdAccount
							END
					END
				,a.FirstName = COALESCE(@FirstName, a.FirstName, '')
				,a.LastName = COALESCE(@LastName, a.LastName, '')
				,a.SubscribedToEmails = ISNULL(@SubscribedToEmails, a.SubscribedToEmails)
				,a.ExtraInfo = ISNULL(@ExtraInfo, a.ExtraInfo)
				,a.Active = ISNULL(@Active, a.Active)
				,a.DateModified = GetDate()
				,a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
				,a.Consultant = ISNULL(@Consultant, a.Consultant)
				,a.Title = ISNULL(@Title, a.Title)
				,a.Birthday = ISNULL(@Birthday, a.Birthday)
				,a.Anniversary = ISNULL(@Anniversary, a.Anniversary)
				,a.IdCompany = ISNULL(@IdCompany, 0)
				,a.IdPurchaseType = ISNULL(@IdPurchaseType, a.IdPurchaseType)
				,a.PurchaseDate = ISNULL(@PurchaseDate, a.PurchaseDate)
				,a.AdditionalInfo = ISNULL(@AdditionalInfo, a.AdditionalInfo)
				,a.Website = ISNULL(@Website, a.Website)
				,a.OfficeLocation = ISNULL(@OfficeLocation, a.OfficeLocation)
				,a.IdAppUserConsultant = ISNULL(@IdAppUserConsultant, a.IdAppUserConsultant)
				,a.IdContactStatus = ISNULL(@IdContactStatus, a.IdContactStatus)
				,a.AccountHierarchy = ISNULL(@AgentAccountHierarchy, @AccountHierarchy)
			FROM Contact a
			LEFT JOIN Contact_Users b ON a.IdContact = b.IdContact
				AND b.SharedIdAppUser = @IdAppUser
			LEFT JOIN Lead C ON a.IdContact = C.IdContact
			WHERE a.IdContact = @IdContact
				AND (
					a.IdAgent = ISNULL(@IdUser, a.IdAgent)
					OR a.IdAgent IN (
						SELECT IdAgent
						FROM #Cache_AgentTeamIdAgents
						)
					OR a.IdAppUserConsultant = @IdAppUser
					OR b.IdContact IS NOT NULL
					)
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAccountGroup = @IdAccountGroup

			IF @Birthday < '1900-01-01'
			BEGIN
				UPDATE contact
				SET Birthday = NULL
				WHERE IdContact = @IdContact
					AND (
						IdAgent = ISNULL(@IdUser, IdAgent)
						OR IdAgent IN (
							SELECT IdAgent
							FROM #Cache_AgentTeamIdAgents
							)
						OR IdAppUserConsultant = @IdAppUser
						)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
			END

			IF @Anniversary < '1900-01-01'
			BEGIN
				UPDATE contact
				SET Anniversary = NULL
				WHERE IdContact = @IdContact
					AND (
						IdAgent = ISNULL(@IdUser, IdAgent)
						OR IdAgent IN (
							SELECT IdAgent
							FROM #Cache_AgentTeamIdAgents
							)
						OR IdAppUserConsultant = @IdAppUser
						)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
			END

			IF @PurchaseDate < '1900-01-01'
			BEGIN
				UPDATE contact
				SET PurchaseDate = NULL
				WHERE IdContact = @IdContact
					AND (
						IdAgent = ISNULL(@IdUser, IdAgent)
						OR IdAgent IN (
							SELECT IdAgent
							FROM #Cache_AgentTeamIdAgents
							)
						OR IdAppUserConsultant = @IdAppUser
						)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
			END

			UPDATE Contact_ExternalSync
			SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
			WHERE Idcontact = @IdContact
				AND SyncProviderType = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @SecondaryOwners
					)
			BEGIN
				DELETE
				FROM dbo.ContactSecondaryOwners
				WHERE IdContact = @IdContact

				INSERT INTO ContactSecondaryOwners (
					IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					,AccountHierarchy
					,DateAssigned
					)
				SELECT @IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					,AccountHierarchy
					,ISNULL(DateAssigned, GETDATE())
				FROM @SecondaryOwners
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @SharedIdAppUsers
					)
			BEGIN
				DELETE
				FROM dbo.Contact_Users
				WHERE IdContact = @IdContact

				INSERT INTO Contact_Users (
					IdContact
					,SharedIdAppUser
					)
				SELECT @IdContact
					,Value
				FROM @SharedIdAppUsers
			END

			WHILE @MinId <= @MaxID
			BEGIN
				SELECT @TagId = IdTag
				FROM #Tag
				WHERE IdNo = @MinId
					AND TagAction = 'add'

				IF EXISTS (
						SELECT 1
						FROM dbo.ContactTag WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdTag = @TagId
							AND active = 0
						)
					UPDATE ContactTag
					SET Active = 1
					WHERE IdContact = @IdContact
						AND IdTag = @TagId
						AND active = 0
				ELSE IF NOT EXISTS (
						SELECT 1
						FROM dbo.ContactTag WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdTag = @TagId
						)
					INSERT INTO contacttag (
						Idcontact
						,IdTag
						,Active
						)
					VALUES (
						@IdContact
						,@TagId
						,1
						)

				SET @MinId = @MinId + 1
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTags
					)
				UPDATE ContactTag
				SET Active = 0
				WHERE IdContact = @IdContact
					AND IdTag IN (
						SELECT a.IdTag
						FROM #Tag a
						INNER JOIN Configuration_Tags b WITH (NOLOCK) ON a.IdTag = b.IdTag
						WHERE TagAction = 'delete'
							AND (
								@DisassociateRestrictedTag = 1
								OR (
									@DisassociateRestrictedTag = 0
									AND ISNULL(b.IsRestricted, 0) = 0
									)
								)
						)

			---AND ISNULL(Tag, '') <> ''
			----Email
			UPDATE ContactEmails
			SET [Primary] = 0
			WHERE Idcontact = @Idcontact
				AND IdContactEmail NOT IN (
					SELECT IdContactEmail
					FROM @ContactEmails
					WHERE [Primary] = 1
					)

			DELETE
			FROM ContactEmails
			WHERE IdContactEmail IN (
					SELECT IdContactEmail
					FROM @ContactEmails
					WHERE Action = 'delete'
					)

			INSERT INTO ContactEmails (
				IdContact
				,Email
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,Email
				,Verified
				,[Primary]
			FROM @ContactEmails
			WHERE Action = 'add'

			UPDATE a
			SET a.Email = b.Email
				,a.Verified = b.Verified
				,a.[Primary] = b.[Primary]
			FROM ContactEmails a
			INNER JOIN @ContactEmails b ON a.IdContactEmail = b.IdContactEmail
			WHERE b.Action = 'update'

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM ContactEmails WITH (NOLOCK)
					WHERE IDCONTACT = @IdContact
						AND [Primary] = 1
					)
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM @ContactEmails
					WHERE ISNULL(IdContactEmail, 0) > 1
					)
			BEGIN
				UPDATE ContactEmails
				SET [Primary] = 1
				WHERE Idcontact = @IdContact
					AND Email = (
						SELECT TOP 1 Email
						FROM @ContactEmails
						WHERE [Primary] = 1
						)
			END

			-----Phone
			UPDATE ContactPhones
			SET [Primary] = 0
			WHERE Idcontact = @Idcontact
				AND IdContactPhone NOT IN (
					SELECT IdContactPhone
					FROM @ContactPhones
					WHERE [Primary] = 1
					)

			DELETE
			FROM ContactPhones
			WHERE IdContactPhone IN (
					SELECT IdContactPhone
					FROM @ContactPhones
					WHERE Action = 'delete'
					)

			INSERT INTO ContactPhones (
				IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
			FROM @ContactPhones
			WHERE Action = 'add'

			UPDATE a
			SET a.IdPhoneType = b.IdPhoneType
				,a.Phone = b.Phone
				,a.Verified = b.Verified
				,a.[Primary] = b.[Primary]
			FROM ContactPhones a
			INNER JOIN @ContactPhones b ON a.IdContactPhone = b.IdContactPhone
			WHERE b.Action = 'update'

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM ContactPhones WITH (NOLOCK)
					WHERE IDCONTACT = @IdContact
						AND [Primary] = 1
					)
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM @ContactPhones
					WHERE ISNULL(IdContactPhone, 0) > 1
					)
			BEGIN
				UPDATE ContactPhones
				SET [Primary] = 1
				WHERE Idcontact = @IdContact
					AND Phone = (
						SELECT TOP 1 Phone
						FROM @ContactPhones
						WHERE [Primary] = 1
						)
			END

			----address
			DELETE
			FROM ContactAddresses
			WHERE IdContactAddress IN (
					SELECT IdContactAddress
					FROM @ContactAddresses
					WHERE Action = 'delete'
					)

			INSERT INTO ContactAddresses (
				Idcontact
				,Address1
				,Address2
				,City
				,STATE
				,Zip
				,Country
				)
			SELECT @Idcontact
				,Address1
				,Address2
				,City
				,[State]
				,Zip
				,Country
			FROM @ContactAddresses
			WHERE Action = 'add'

			UPDATE a
			SET a.Address1 = b.Address1
				,a.Address2 = b.Address2
				,a.City = b.City
				,a.[State] = b.[State]
				,a.zip = b.zip
				,a.country = b.country
			FROM ContactAddresses a
			INNER JOIN @ContactAddresses b ON a.IdContactAddress = b.IdContactAddress
			WHERE b.Action = 'update'

			----Family
			DECLARE @RelationshipFirstName VARCHAR(32)
				,@RelationshipLastName VARCHAR(32)
				,@IdContactRelationshipType INT
				,@RelationBirthday DATE = NULL
				,@RelationNotes VARCHAR(Max) = NULL
				,@RelationEmail VARCHAR(100) = NULL
				,@RelationMin INT
				,@RelationMax INT
				,@Action VARCHAR(30)

			SELECT @RelationMin = Min(IdContactFamilyMember)
				,@RelationMax = Max(IdContactFamilyMember)
			FROM @ContactFamilyMembers

			WHILE @RelationMin <= @RelationMax
			BEGIN
				SELECT @RelationshipFirstName = FirstName
					,@RelationshipLastName = LastName
					,@IdContactRelationshipType = IdContactRelationshipType
					,@RelationBirthday = Birthday
					,@RelationNotes = Notes
					,@Action = [Action]
					,@RelationEmail = Email
				FROM @ContactFamilyMembers
				WHERE IdContactFamilyMember = @RelationMin

				IF @Action = 'add'
					EXEC [usp_AddcontactFamilyMember] @IdContact = @IdContact
						,@FirstName = @RelationshipFirstName
						,@LastName = @RelationshipLastName
						,@IdContactRelationshipType = @IdContactRelationshipType
						,@Birthday = @RelationBirthday
						,@Notes = @RelationNotes
						,@Email = @RelationEmail
				ELSE IF @Action = 'delete'
					EXEC [usp_RemoveContactFamilyMember] @IdContactFamilyMember = @RelationMin
				ELSE IF @Action = 'update'
					EXEC [usp_UpdateContactFamilyMember] @IdContactFamilyMember = @RelationMin
						,@FirstName = @RelationshipFirstName
						,@LastName = @RelationshipLastName
						,@IdContactRelationshipType = @IdContactRelationshipType
						,@Birthday = @RelationBirthday
						,@Notes = @RelationNotes
						,@Email = @RelationEmail

				SELECT @RelationMin = Min(IdContactFamilyMember)
				FROM @ContactFamilyMembers
				WHERE IdContactFamilyMember > @RelationMin
			END

			---contact type
			DELETE
			FROM ContactTypes
			WHERE Idcontact = @IdContact
				AND IdContactType IN (
					SELECT IdContactType
					FROM @ContactTypes
					WHERE Action = 'delete'
					)

			IF EXISTS (
					SELECT 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Landlord'
					)
			BEGIN
				DELETE
				FROM LandlordPreference
				WHERE IdContact = @IdContact

				DELETE
				FROM LandlordListingPreference
				WHERE IdContact = @IdContact
			END

			IF EXISTS (
					SELECT 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Renter'
					)
			BEGIN
				DELETE
				FROM RenterPreference
				WHERE IdContact = @IdContact

				DELETE
				FROM RenterListingPreference
				WHERE IdContact = @IdContact
			END

			IF EXISTS (
					SELECT 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Seller'
					)
			BEGIN
				DELETE
				FROM SellerPreference
				WHERE IdContact = @IdContact

				DELETE
				FROM SellerListingPreference
				WHERE IdContact = @IdContact
			END

			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,A.IdContactType
			FROM @ContactTypes A
			LEFT JOIN ContactTypes B ON A.IdContactType = B.IdContactType
				AND B.IdContact = @IdContact
			WHERE A.Action = 'add'
				AND B.IdContactType IS NULL

			IF ISNULL(@Idlead, '') = ''
				AND (
					EXISTS (
						SELECT TOP 1 1
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE IdContactType IN (
								SELECT IdContactType
								FROM ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
								)
							AND ISNULL(LeadType, '') <> ''
						)
					OR @ConvertToLead = 1
					)
			BEGIN
				INSERT INTO dbo.Lead (
					idwebsite
					,idcontact
					,iduser
					,idleadtype
					,leadflag
					,referral
					)
				VALUES (
					0
					,-- IdWebsite - int 
					@IdContact
					,-- IdContact - int 
					0
					,-- IdUser - int 
					ISNULL(@IdLeadType, @IdLeadTypeDefault)
					,-- IdLeadType - int 
					@LeadFlag
					,@Referral
					)

				SET @IdLead = SCOPE_IDENTITY()

				IF @IdAgent <> @OldIdAgent
					EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
						,@IdLeadContact = @IdContact
						,@ActivityType = 1
						,@IdAgent = @IdAgent
						,@IdRecord = ''
						,@Comments = 'Lead Assigned'
						,@AddedInUI = 1
			END

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Contact_ContactTypes a WITH (NOLOCK)
					INNER JOIN ContactTypes b WITH (NOLOCK) ON a.IdContactType = b.IdContactType
					WHERE b.IdContact = @IdContact
						AND a.NAME IN (
							'Commercial Buyer'
							,'Residential Buyer'
							,'Buyer'
							)
					)
				DELETE
				FROM BuyerPreference
				WHERE IdContact = @IdContact

			---contact listing
			DELETE
			FROM LeadRecordAssociation
			WHERE IdLead = @Idlead
				AND IdRecord IN (
					SELECT IdListing
					FROM @ContactListings
					WHERE Action = 'delete'
					)

			INSERT INTO RecordLookup (IdRecord)
			SELECT CL.IdListing
			FROM @ContactListings CL
			LEFT JOIN RecordLookup RL WITH (NOLOCK) ON CL.IdListing = RL.IdRecord
			WHERE CL.Action = 'add'
				AND RL.IdRecord IS NULL

			INSERT INTO LeadRecordAssociation (
				IdLead
				,IdRecord
				,RecordType
				,DateCreated
				)
			SELECT @Idlead
				,IdListing
				,1
				,Getdate()
			FROM @ContactListings
			WHERE Action = 'add'

			---contact Locations
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME IN (
							'Residential Buyer'
							,'Buyer'
							)
					)
			BEGIN
				DELETE
				FROM ContactLocation
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactLocation
			WHERE IdContact = @IdContact
				AND IdContactLocation IN (
					SELECT IdContactLocation
					FROM @ContactLocations
					WHERE Action = 'delete'
					)

			INSERT INTO ContactLocation (
				IdContact
				,NAME
				,IdRegion
				)
			SELECT @Idcontact
				,NAME
				,IdRegion
			FROM @ContactLocations
			WHERE Action = 'add'

			---Contact PropertyType
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME IN (
							'Residential Buyer'
							,'Buyer'
							)
					)
			BEGIN
				DELETE
				FROM ContactPropertyType
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactPropertyType
			WHERE Idcontact = @IdContact
				AND IdPropertyType IN (
					SELECT IdPropertyType
					FROM @ContactPropertyTypes
					WHERE Action = 'delete'
					)

			INSERT INTO ContactPropertyType (
				IdContact
				,IdPropertyType
				)
			SELECT @IdContact
				,IdPropertyType
			FROM @ContactPropertyTypes
			WHERE Action = 'add'

			---Contact LifeStyle
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME IN (
							'Residential Buyer'
							,'Buyer'
							)
					)
			BEGIN
				DELETE
				FROM ContactLifeStyle
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactLifeStyle
			WHERE Idcontact = @IdContact
				AND IdLifeStyle IN (
					SELECT IdLifeStyle
					FROM @ContactLifeStyles
					WHERE Action = 'delete'
					)

			INSERT INTO ContactLifeStyle (
				IdContact
				,IdLifeStyle
				)
			SELECT @IdContact
				,IdLifeStyle
			FROM @ContactLifeStyles
			WHERE Action = 'add'

			---Contact Channel
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME IN (
							'Residential Buyer'
							,'Buyer'
							)
					)
			BEGIN
				DELETE
				FROM ContactChannel
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactChannel
			WHERE Idcontact = @IdContact
				AND IdChannel IN (
					SELECT IdChannel
					FROM @ContactChannels
					WHERE Action = 'delete'
					)

			INSERT INTO ContactChannel (
				IdContact
				,IdChannel
				)
			SELECT @IdContact
				,IdChannel
			FROM @ContactChannels
			WHERE Action = 'add'

			---Contact CustomerType
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Commercial Buyer'
					)
			BEGIN
				DELETE
				FROM ContactClientCustomerType
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactClientCustomerType
			WHERE Idcontact = @IdContact
				AND IdClientCustomerType IN (
					SELECT IdClientCustomerType
					FROM @ContactClientCustomerTypes
					WHERE Action = 'delete'
					)

			INSERT INTO ContactClientCustomerType (
				IdContact
				,IdClientCustomerType
				)
			SELECT @IdContact
				,IdClientCustomerType
			FROM @ContactClientCustomerTypes
			WHERE Action = 'add'

			---Contact PropertyDescription
			IF EXISTS (
					SELECT TOP 1 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Commercial Buyer'
					)
			BEGIN
				DELETE
				FROM ContactPropertyDescriptionType
				WHERE IdContact = @IdContact
			END

			DELETE
			FROM ContactPropertyDescriptionType
			WHERE Idcontact = @IdContact
				AND IdPropertyDescriptionType IN (
					SELECT IdPropertyDescriptionType
					FROM @ContactPropertyDescriptionTypes
					WHERE Action = 'delete'
					)

			INSERT INTO ContactPropertyDescriptionType (
				IdContact
				,IdPropertyDescriptionType
				)
			SELECT @IdContact
				,IdPropertyDescriptionType
			FROM @ContactPropertyDescriptionTypes
			WHERE Action = 'add'

			---Contact Note
			DELETE
			FROM Contact_Note
			WHERE Idcontact = @IdContact
				AND IdContactNote IN (
					SELECT IdContactNote
					FROM @ContactNotes
					WHERE [Action] = 'delete'
					)

			UPDATE a
			SET a.Note = b.note
			FROM Contact_Note a
			INNER JOIN @ContactNotes b ON a.IdContactNote = b.IdContactNote
			WHERE b.Action = 'update'
				AND a.IdContact = @IdContact

			INSERT INTO Contact_Note (
				IdContact
				,Note
				,IdUser
				)
			SELECT @IdContact
				,Note
				,@IdAppuser
			FROM @ContactNotes
			WHERE [Action] = 'add'

			---Contact Preference
			IF EXISTS (
					SELECT TOP 1 1
					FROM dbo.BuyerPreference WITH (NOLOCK)
					WHERE IdContact = @IdContact
					)
				OR EXISTS (
					SELECT TOP 1 1
					FROM dbo.ContactTypes C WITH (NOLOCK)
					INNER JOIN Contact_ContactTypes CT WITH (NOLOCK) ON C.IdContactType = CT.IdContactType
					WHERE C.IdContact = @IdContact
						AND CT.LeadType IN (
							'Residential'
							,'Commercial'
							,'Buyer'
							)
					)
			BEGIN
				EXEC usp_CRM_AddUpdateBuyerPreference @IdContact = @IdContact
					,@Bedrooms = @Bedrooms
					,@Bathrooms = @Bathrooms
					,@MinPriceResidential = @MinPriceResidential
					,@MaxPriceResidential = @MaxPriceResidential
					,@MinSqFtResidential = @MinSqFtResidential
					,@MaxSqFtResidential = @MaxSqFtResidential
					,@MinPriceCommercial = @MinPriceCommercial
					,@MaxPriceCommercial = @MaxPriceCommercial
					,@MinSqFtCommercial = @MinSqFtCommercial
					,@MaxSqFtCommercial = @MaxSqFtCommercial
					,@LotAcreage = @LotAcreage
					,@IsDoormanRequired = @IsDoormanRequired
					,@PetsAllowed = @PetsAllowed
					,@IsPrimaryResidence = @IsPrimaryResidence
					,@IsIncomeProperty = @IsIncomeProperty
					,@IsCurrentlyRenting = @IsCurrentlyRenting
					,@MinCeilingHeight = @MinCeilingHeight
					,@MaxCeilingHeight = @MaxCeilingHeight
					,@HasLoadingDock = @HasLoadingDock
					,@MinPercentageOfOffice = @MinPercentageOfOffice
					,@MaxPercentageOfOffice = @MaxPercentageOfOffice
					,@MinCapRate = @MinCapRate
					,@MaxCapRate = @MaxCapRate
					,@IdLevelOfInterest = @IdLevelOfInterest
					,@ResidentialBudget = @ResidentialBudget
					,@CommercialBudget = @CommercialBudget
					,@IdPropertyPurpose = @IdPropertyPurpose
			END

			---Contact SellerPreference
			IF EXISTS (
					SELECT 1
					FROM ContactTypes
					WHERE IdContact = @IdContact
						AND IdContactType = (
							SELECT TOP 1 IdContactType
							FROM Contact_ContactTypes
							WHERE LeadType = 'Seller'
							)
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM @SellerListingPreference
						)
				BEGIN
					EXEC usp_CRM_AddUpdateContactListingPreference @IdContact = @IdContact
						,@PreferenceType = 'Seller'
						,@ContactListingPreference = @SellerListingPreference
				END

				IF EXISTS (
						SELECT TOP 1 1
						FROM @SellerPreference
						)
				BEGIN
					IF EXISTS (
							SELECT TOP 1 1
							FROM dbo.SellerPreference
							WHERE IdContact = @IdContact
							)
						UPDATE M
						SET M.IdLevelOfInterest = T.IdLevelOfInterest
						FROM dbo.SellerPreference M
						INNER JOIN @SellerPreference T ON M.IdContact = @IdContact
					ELSE
						INSERT INTO SellerPreference (
							IdContact
							,IdLevelOfInterest
							)
						SELECT @IdContact
							,IdLevelOfInterest
						FROM @SellerPreference
				END
			END

			---Contact RenterPreference
			IF EXISTS (
					SELECT TOP 1 1
					FROM dbo.ContactTypes C WITH (NOLOCK)
					INNER JOIN Contact_ContactTypes CT WITH (NOLOCK) ON C.IdContactType = CT.IdContactType
					WHERE C.IdContact = @IdContact
						AND CT.LeadType = 'Renter'
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM @RenterListingPreference
						)
				BEGIN
					EXEC usp_CRM_AddUpdateContactListingPreference @IdContact = @IdContact
						,@PreferenceType = 'Renter'
						,@ContactListingPreference = @RenterListingPreference
				END

				IF EXISTS (
						SELECT TOP 1 1
						FROM @RenterPreference
						)
				BEGIN
					IF EXISTS (
							SELECT TOP 1 1
							FROM dbo.RenterPreference
							WHERE IdContact = @IdContact
							)
						UPDATE M
						SET M.IdLevelOfInterest = T.IdLevelOfInterest
							,M.Budget = T.Budget
						FROM dbo.RenterPreference M
						INNER JOIN @RenterPreference T ON M.IdContact = @IdContact
					ELSE
						INSERT INTO RenterPreference (
							IdContact
							,IdLevelOfInterest
							)
						SELECT @IdContact
							,IdLevelOfInterest
						FROM @RenterPreference
				END
			END

			---Contact LandlordPreference
			IF EXISTS (
					SELECT TOP 1 1
					FROM dbo.ContactTypes C WITH (NOLOCK)
					INNER JOIN Contact_ContactTypes CT WITH (NOLOCK) ON C.IdContactType = CT.IdContactType
					WHERE C.IdContact = @IdContact
						AND CT.LeadType = 'Landlord'
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM @LandlordListingPreference
						)
				BEGIN
					EXEC usp_CRM_AddUpdateContactListingPreference @IdContact = @IdContact
						,@PreferenceType = 'Landlord'
						,@ContactListingPreference = @LandlordListingPreference
				END

				IF EXISTS (
						SELECT TOP 1 1
						FROM @LandlordPreference
						)
				BEGIN
					IF EXISTS (
							SELECT TOP 1 1
							FROM dbo.LandlordPreference
							WHERE IdContact = @IdContact
							)
						UPDATE M
						SET M.IdLevelOfInterest = T.IdLevelOfInterest
						FROM dbo.LandlordPreference M
						INNER JOIN @LandlordPreference T ON M.IdContact = @IdContact
					ELSE
						INSERT INTO LandlordPreference (
							IdContact
							,IdLevelOfInterest
							)
						SELECT @IdContact
							,IdLevelOfInterest
						FROM @LandlordPreference
				END
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM ContactTypes CT
					INNER JOIN Contact_ContactTypes CCT ON CT.IdContactType = CCT.IdContactType
					LEFT JOIN Configuration_MyPortfolioUsers CP ON CT.IdContactType = CP.IdContactType
					LEFT JOIN Configuration_CorpRegionWebsiteMapping CW ON CW.CorpIdWebsite = CP.IdWebsite
						AND (
							CP.IdWebsite = @IdWebsite
							OR CW.RegionIdWebsite = @IdWebsite
							)
					WHERE CT.IdContact = @IdContact
						AND ISNULL(CCT.LeadType, '') <> ''
						AND CP.IdContactType IS NULL
					)
			BEGIN
				DELETE CT
				FROM ContactTypes CT
				INNER JOIN Configuration_MyPortfolioUsers CP ON CT.IdContactType = CP.IdContactType
				LEFT JOIN Configuration_CorpRegionWebsiteMapping CW ON CW.CorpIdWebsite = CP.IdWebsite
				WHERE CT.IdContact = @IdContact
					AND (
						CP.IdWebsite = @IdWebsite
						OR CW.RegionIdWebsite = @IdWebsite
						)
			END

			---Contact Company
			IF ISNULL(@IdCompany, '') <> ''
			BEGIN
				UPDATE ContactCompanies
				SET [Name] = @CompanyName
					,EmployeeCount = @CompanyEmployeeCount
				WHERE IdCompany = @IdCompany
			END
			ELSE IF ISNULL(@CompanyName, '') <> ''
			BEGIN
				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM ContactCompanies
						WHERE IdWebsite = @IdWebsite
							AND [Name] = @CompanyName
						)
				BEGIN
					INSERT INTO ContactCompanies (
						IdWebsite
						,[Name]
						,EmployeeCount
						)
					SELECT @IdWebsite
						,@CompanyName
						,@CompanyEmployeeCount

					SET @IdCompany = SCOPE_IDENTITY()
				END
				ELSE
				BEGIN
					SELECT @IdCompany = IdCompany
					FROM ContactCompanies
					WHERE IdWebsite = @IdWebsite
						AND [Name] = @CompanyName
				END

				UPDATE Contact
				SET IdCompany = @IdCompany
				WHERE IdContact = @IdContact
			END

			EXEC usp_CRM_ContactListingAddressUpdate @IdContact
				,@IdAccountGroup
				,@IdWebsite

			----Lead Update
			SET @LeadFlag = CASE 
					WHEN ISNULL(@IdUser, '') = ''
						THEN @LeadFlag
					ELSE NULL
					END --Only Broker-level users can set LeadFlag			

			SELECT @CompanyLeadFlag = ISNULL(LeadFlag, '')
			FROM dbo.Lead
			WHERE IdLead = @IdLead

			UPDATE dbo.Lead
			SET IdLeadType = ISNULL(@IdLeadType,@IdLeadTypeDefault)
				,LeadFlag = ISNULL(@LeadFlag, LeadFlag)
				,Referral = ISNULL(@Referral, Referral)
				,DateLastActive = Getdate()
			WHERE IdLead = @IdLead

			--------------------------------------------
			-- Update Lead Activity
			--------------------------------------------
			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 1010
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = @Comments
				,@IdContact = @IdContact
				,@IdAppUser = @IdAppUser

			IF @CurrentStatus <> @IdContactStatus
			BEGIN
				DECLARE @ContactStatusName NVARCHAR(100)

				SELECT @ContactStatusName = [Name]
				FROM dbo.Configuration_ContactStatus
				WHERE IdContactStatus = @IdContactStatus

				EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
					,@IdLeadContact = @IdContact
					,@ActivityType = 40
					,@IdAgent = @IdAgent
					,@IdRecord = ''
					,@Comments = @ContactStatusName
					,@IdContact = @IdContact
			END

			----Kuper Automated Lead Assignment KUPER-409
			IF @IdAccountGroup = 10
				AND @IdAccount = 874
				IF ISNULL(@IdAgent, '') <> ''
					AND @IdContactStatus = 50
					AND @CompanyLeadFlag = 'Company Lead'
				BEGIN
					EXEC usp_CRM_ReassignLead @IdLead = @IdLead
						,@IdAgent = ''
						,@Comments = 'Automated Lead Reassignment - Marked as Cold by Agent'
				END

			IF @IdAccountGroup = 434
				AND @IdAppUserConsultant <> @OldIdAppUserConsultant
				AND ISNULL(@IdAppUserConsultant, '') <> ''
				EXEC [usp_GTS_ConsultantAssignedNotification] @IdContact = @IdContact
					,@IdAppUserConsultant = @IdAppUserConsultant

			SELECT @IdContact AS IdContact
				,'Updated Contact : ' + @FirstName + ' ' + @LastName + ' / ' + @PrimaryEmail AS [Message]
				,0 AS IsDuplicate

			COMMIT TRANSACTION UpdateContact
		END TRY

		BEGIN CATCH
			ROLLBACK TRANSACTION UpdateContact

			DECLARE @ErrorMessage VARCHAR(MAX)

			SELECT @ErrorMessage = ERROR_MESSAGE();

			RAISERROR (
					@ErrorMessage
					,16
					,1
					);

			SELECT - 1 AS Result;
		END CATCH
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_UpdateContact
	TO [crm]
	
