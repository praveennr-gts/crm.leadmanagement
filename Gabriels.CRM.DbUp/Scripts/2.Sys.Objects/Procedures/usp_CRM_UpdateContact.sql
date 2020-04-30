SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContact] @IdContact INT
	,@SubscribedToEmails BIT = NULL
	,@FirstName NVARCHAR(100) = NULL
	,@LastName NVARCHAR(100) = NULL
	,@ExtraInfo VARCHAR(MAX) = NULL
	,@ContactTags ContactTagTVP READONLY
	,@Active BIT = 1
	,@ExternalSyncId VARCHAR(500) = NULL
	,@IdAgent VARCHAR(500) = NULL
	,@IdAppUser INT = NULL
	,@Consultant VARCHAR(200) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = NULL
	,@CommercialBudget DECIMAL(14, 2) = NULL
	,@RenterBudget DECIMAL(14, 2) = NULL
	,@Title VARCHAR(32) = NULL
	,@Birthday DATE = NULL
	,@Anniversary DATE = NULL
	,@IdCompany INT = NULL
	,@IdPurchaseType INT = NULL
	,@PurchaseDate DATE = NULL
	,@DateModified DATETIME = NULL
	,@ContactPhones ContactPhoneTVP READONLY
	,@ContactEmails ContactEmailTVP READONLY
	,@AdditionalInfo VARCHAR(Max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount INT = NULL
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
	,@SellerIdListing NVARCHAR(25) = NULL
	,@SellerAddress1 NVARCHAR(150) = NULL
	,@SellerAddress2 NVARCHAR(150) = NULL
	,@SellerCountry NVARCHAR(30) = NULL
	,@SellerState NVARCHAR(50) = NULL
	,@SellerCity NVARCHAR(50) = NULL
	,@SellerZip NVARCHAR(20) = NULL
	,@SellerBedrooms INT = NULL
	,@SellerBathrooms INT = NULL
	,@SellerMinPrice DECIMAL(18, 0) = NULL
	,@SellerMaxPrice DECIMAL(18, 0) = NULL
	,@RenterIdListing NVARCHAR(25) = NULL
	,@RenterAddress1 NVARCHAR(150) = NULL
	,@RenterAddress2 NVARCHAR(150) = NULL
	,@RenterCountry NVARCHAR(30) = NULL
	,@RenterState NVARCHAR(50) = NULL
	,@RenterCity NVARCHAR(50) = NULL
	,@RenterZip NVARCHAR(20) = NULL
	,@RenterBedrooms INT = NULL
	,@RenterBathrooms INT = NULL
	,@RenterMinPrice DECIMAL(18, 0) = NULL
	,@RenterMaxPrice DECIMAL(18, 0) = NULL
	,@LandlordIdListing NVARCHAR(25) = NULL
	,@LandlordAddress1 NVARCHAR(150) = NULL
	,@LandlordAddress2 NVARCHAR(150) = NULL
	,@LandlordCountry NVARCHAR(30) = NULL
	,@LandlordState NVARCHAR(50) = NULL
	,@LandlordCity NVARCHAR(50) = NULL
	,@LandlordZip NVARCHAR(20) = NULL
	,@LandlordBedrooms INT = NULL
	,@LandlordBathrooms INT = NULL
	,@LandlordMinPrice DECIMAL(18, 0) = NULL
	,@LandlordMaxPrice DECIMAL(18, 0) = NULL
	,@IdAppUserConsultant INT = NULL
	,@SecondaryOwners SecondaryOwnerTVP readonly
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

	SELECT @IdContactStatusDefault = IdContactStatus
	FROM Configuration_ContactStatus
	WHERE [Name] = 'New'

	SELECT @IdLeadTypeDefault = IdLeadType
	FROM LeadType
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

	SELECT @IdAccount = A.IdAccount
		,@IdAccountGroup = A.IdAccountGroup
		,@IdUser = CASE 
			WHEN R.IdRole IS NOT NULL
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser A WITH (NOLOCK)
	LEFT JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	LEFT JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	LEFT JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
		AND R.RoleName LIKE '%Agent%'
	WHERE A.IdAppUser = @IdAppUser

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF NOT EXISTS (
			SELECT 1
			FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SELECT @IdAgentAccount = IdAccount
			,@AgentAccountHierarchy = AccountHierarchy
		FROM Appuser WITH (NOLOCK)
		WHERE IdRecord = @IdAgent
			AND IdAccountGroup = @IdAccountGroup

	SELECT @FeatureConfiguration = ISNULL(Configuration, '')
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableLeadFunctionality') = 'False'
		SET @ConvertToLead = 1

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
		WHERE ISNULL([FirstName], '') = ISNULL(@FirstName, '')
			AND ISNULL([LastName], '') = ISNULL(@LastName, '')
			AND a.IdAccount = ISNULL(@IdAgentAccount, @IdAccount)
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
		WHERE ISNULL([FirstName], '') = ISNULL(@FirstName, '')
			AND ISNULL([LastName], '') = ISNULL(@LastName, '')
			AND a.IdAccount = ISNULL(@IdAgentAccount, @IdAccount)
			AND a.IdAccountGroup = @IdAccountGroup
			AND ISNULL(a.IdAgent, '') = ISNULL(@IdAgent, '')
			AND a.Active = 1
			AND a.IdContact != @IdContact
	END

	IF (@IdContact_Duplicate IS NOT NULL)
	BEGIN
		SELECT - 1 AS IdContact
			,'Duplicated Contact : ' + @FirstName + ' ' + @LastName + ' / ' + Email AS [Message]
			,1 AS IsDuplicate
		FROM @ContactEmails
		WHERE [Primary] = 1
			AND (
				[Action] IN (
					'add'
					,'update'
					)
				OR [Action] IS NULL
				)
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

			SET @DisassociateRestrictedTag = dbo.udf_IsUserAuthorized(@IdAppUser, 'disassociate-restricted-tag')

			DECLARE @BirthDate DATE
				,@CurrentYear INT
				,@CurrentMonth INT
				,@CurrentDay INT
				,@StartDate DATETIME
				,@EndDate DATETIME

			SELECT @BirthDate = @Birthday

			IF @Birthday IS NOT NULL
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						Idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%Birthday%'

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
						FROM AppUser WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdRecord = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM AppUser WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName + ' ' + @LastName, '') + ' Birthday'

					EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
						,@IdAccount = @IdAccount
						,@IdAgent = @IdAgent
						,@IdAppUser = @IdAppUser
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
				END
			END

			IF @Anniversary IS NOT NULL
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%Anniversary%'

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
						FROM AppUser WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdRecord = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM AppUser WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName + ' ' + @LastName, '') + ' Anniversary'

					EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
						,@IdAccount = @IdAccount
						,@IdAgent = @IdAgent
						,@IdAppUser = @IdAppUser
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
				END
			END

			IF @PurchaseDate IS NOT NULL
			BEGIN
				UPDATE CalendarEvent
				SET IdEventStatus = - 10
				WHERE (
						idlead = @Idlead
						OR IdContact = @IdContact
						)
					AND Title LIKE '%purchase%'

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
						FROM AppUser WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdRecord = @IdAgent
							AND Active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = IdAppUser
						FROM AppUser WITH (NOLOCK)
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

					EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
						,@IdAccount = @IdAccount
						,@IdAgent = @IdAgent
						,@IdAppUser = @IdAppUser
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

			SELECT @MinId = MIN(IdNo)
				,@MaxId = MAX(IdNo)
			FROM #Tag
			WHERE TagAction = 'add'

			--------------------------------------
			-- Update Contact			--------------------------------------
			UPDATE dbo.Contact
			SET IdAccount = ISNULL(@IdAgentAccount, @IdAccount)
				,FirstName = COALESCE(@FirstName, FirstName, '')
				,LastName = COALESCE(@LastName, LastName, '')
				,SubscribedToEmails = ISNULL(@SubscribedToEmails, SubscribedToEmails)
				,ExtraInfo = ISNULL(@ExtraInfo, ExtraInfo)
				,Active = ISNULL(@Active, Active)
				,DateModified = GetDate()
				,IdAgent = ISNULL(@IdAgent, IdAgent)
				,Consultant = ISNULL(@Consultant, Consultant)
				,Title = ISNULL(@Title, Title)
				,Birthday = ISNULL(@Birthday, Birthday)
				,Anniversary = ISNULL(@Anniversary, Anniversary)
				,IdCompany = ISNULL(@IdCompany, 0)
				,IdPurchaseType = ISNULL(@IdPurchaseType, IdPurchaseType)
				,PurchaseDate = ISNULL(@PurchaseDate, PurchaseDate)
				,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
				,Website = ISNULL(@Website, Website)
				,OfficeLocation = ISNULL(@OfficeLocation, OfficeLocation)
				,IdAppUserConsultant = ISNULL(@IdAppUserConsultant, IdAppUserConsultant)
				,IdContactStatus = ISNULL(@IdContactStatus, IdContactStatus)
				,AccountHierarchy = ISNULL(@AgentAccountHierarchy, @AccountHierarchy)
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
				DELETE
				FROM LandlordPreference
				WHERE IdContact = @IdContact

			IF EXISTS (
					SELECT 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Renter'
					)
				DELETE
				FROM RenterPreference
				WHERE IdContact = @IdContact

			IF EXISTS (
					SELECT 1
					FROM @ContactTypes
					WHERE Action = 'delete'
						AND NAME = 'Seller'
					)
				DELETE
				FROM SellerPreference
				WHERE IdContact = @IdContact

			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,IdContactType
			FROM @ContactTypes
			WHERE Action = 'add'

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
				INSERT INTO dbo.lead (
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
							)
					)
				DELETE
				FROM ContactPreference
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
				,Region
				)
			SELECT @Idcontact
				,NAME
				,Region
			FROM @ContactLocations
			WHERE Action = 'add'

			---Contact PropertyType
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
				)
			SELECT @IdContact
				,Note
			FROM @ContactNotes
			WHERE [Action] = 'add'

			---Contact Preference
			IF (
					EXISTS (
						SELECT 1
						FROM dbo.ContactPreference WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					)
			BEGIN
				UPDATE ContactPreference
				SET Bedrooms = ISNULL(@Bedrooms, Bedrooms)
					,Bathrooms = ISNULL(@Bathrooms, Bathrooms)
					,MinPriceResidential = CASE 
						WHEN @MinPriceResidential >= 0
							THEN ISNULL(@MinPriceResidential, MinPriceResidential)
						ELSE NULL
						END
					,MaxPriceResidential = CASE 
						WHEN @MaxPriceResidential >= 0
							THEN ISNULL(@MaxPriceResidential, MaxPriceResidential)
						ELSE NULL
						END
					,MinSqFtResidential = CASE 
						WHEN @MinSqFtResidential >= 0
							THEN ISNULL(@MinSqFtResidential, MinSqFtResidential)
						ELSE NULL
						END
					,MaxSqFtResidential = CASE 
						WHEN @MaxSqFtResidential >= 0
							THEN ISNULL(@MaxSqFtResidential, MaxSqFtResidential)
						ELSE NULL
						END
					,MinPriceCommercial = CASE 
						WHEN @MinPriceCommercial >= 0
							THEN ISNULL(@MinPriceCommercial, MinPriceCommercial)
						ELSE NULL
						END
					,MaxPriceCommercial = CASE 
						WHEN @MaxPriceCommercial >= 0
							THEN ISNULL(@MaxPriceCommercial, MaxPriceCommercial)
						ELSE NULL
						END
					,MinSqFtCommercial = CASE 
						WHEN @MinSqFtCommercial >= 0
							THEN ISNULL(@MinSqFtCommercial, MinSqFtCommercial)
						ELSE NULL
						END
					,MaxSqFtCommercial = CASE 
						WHEN @MaxSqFtCommercial >= 0
							THEN ISNULL(@MaxSqFtCommercial, MaxSqFtCommercial)
						ELSE NULL
						END
					,LotAcreage = ISNULL(@LotAcreage, LotAcreage)
					,IsDoormanRequired = ISNULL(@IsDoormanRequired, IsDoormanRequired)
					,PetsAllowed = ISNULL(@PetsAllowed, PetsAllowed)
					,IsPrimaryResidence = ISNULL(@IsPrimaryResidence, IsPrimaryResidence)
					,IsIncomeProperty = ISNULL(@IsIncomeProperty, IsIncomeProperty)
					,IsCurrentlyRenting = ISNULL(@IsCurrentlyRenting, IsCurrentlyRenting)
					,MinCeilingHeight = CASE 
						WHEN @MinCeilingHeight >= 0
							THEN ISNULL(@MinCeilingHeight, MinCeilingHeight)
						ELSE NULL
						END
					,MaxCeilingHeight = CASE 
						WHEN @MaxCeilingHeight >= 0
							THEN ISNULL(@MaxCeilingHeight, MaxCeilingHeight)
						ELSE NULL
						END
					,HasLoadingDock = ISNULL(@HasLoadingDock, HasLoadingDock)
					,MinPercentageOfOffice = CASE 
						WHEN @MinPercentageOfOffice >= 0
							THEN ISNULL(@MinPercentageOfOffice, MinPercentageOfOffice)
						ELSE NULL
						END
					,MaxPercentageOfOffice = CASE 
						WHEN @MaxPercentageOfOffice >= 0
							THEN ISNULL(@MaxPercentageOfOffice, MaxPercentageOfOffice)
						ELSE NULL
						END
					,MinCapRate = CASE 
						WHEN @MinCapRate >= 0
							THEN ISNULL(@MinCapRate, MinCapRate)
						ELSE NULL
						END
					,MaxCapRate = CASE 
						WHEN @MaxCapRate >= 0
							THEN ISNULL(@MaxCapRate, MaxCapRate)
						ELSE NULL
						END
					,IdLevelOfInterest = ISNULL(@IdLevelOfInterest, IdLevelOfInterest)
					,ResidentialBudget = CASE 
						WHEN @ResidentialBudget >= 0
							THEN ISNULL(@ResidentialBudget, ResidentialBudget)
						ELSE NULL
						END
					,CommercialBudget = CASE 
						WHEN @CommercialBudget >= 0
							THEN ISNULL(@CommercialBudget, CommercialBudget)
						ELSE NULL
						END
					,IdPropertyPurpose = CASE 
						WHEN @IdPropertyPurpose = - 1
							THEN NULL
						ELSE ISNULL(@IdPropertyPurpose, IdPropertyPurpose)
						END
				WHERE IdContact = @IdContact
			END
			ELSE IF (
					EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType IN (
								SELECT IdContactType
								FROM dbo.Contact_ContactTypes WITH (NOLOCK)
								WHERE LeadType IN (
										'Residential'
										,'Commercial'
										)
								)
						)
					)
			BEGIN
				INSERT INTO ContactPreference (
					idcontact
					,bedrooms
					,bathrooms
					,minpriceresidential
					,maxpriceresidential
					,minsqftresidential
					,maxsqftresidential
					,lotacreage
					,isdoormanrequired
					,petsallowed
					,isprimaryresidence
					,isincomeproperty
					,iscurrentlyrenting
					,minceilingheight
					,maxceilingheight
					,hasloadingdock
					,minpercentageofoffice
					,maxpercentageofoffice
					,mincaprate
					,maxcaprate
					,minpricecommercial
					,maxpricecommercial
					,minsqftcommercial
					,maxsqftcommercial
					,idlevelofinterest
					,ResidentialBudget
					,CommercialBudget
					,IdPropertyPurpose
					)
				SELECT @IdContact
					,@Bedrooms
					,@Bathrooms
					,@MinPriceResidential
					,@MaxPriceResidential
					,@MinSqFtResidential
					,@MaxSqFtResidential
					,@LotAcreage
					,@IsDoormanRequired
					,@PetsAllowed
					,@IsPrimaryResidence
					,@IsIncomeProperty
					,@IsCurrentlyRenting
					,@MinCeilingHeight
					,@MaxCeilingHeight
					,@HasLoadingDock
					,@MinPercentageOfOffice
					,@MaxPercentageOfOffice
					,@MinCapRate
					,@MaxCapRate
					,@MinPriceCommercial
					,@MaxPriceCommercial
					,@MinSqFtCommercial
					,@MaxSqFtCommercial
					,@IdLevelOfInterest
					,@ResidentialBudget
					,@CommercialBudget
					,NULLIF(@IdPropertyPurpose, - 1)
			END

			---Contact SellerPreference
			IF (
					EXISTS (
						SELECT 1
						FROM dbo.SellerPreference WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					)
			BEGIN
				UPDATE SellerPreference
				SET Bedrooms = ISNULL(@SellerBedrooms, Bedrooms)
					,Bathrooms = ISNULL(@SellerBathrooms, Bathrooms)
					,MinPrice = CASE 
						WHEN @SellerMinPrice >= 0
							THEN ISNULL(@SellerMinPrice, MinPrice)
						ELSE NULL
						END
					,MaxPrice = CASE 
						WHEN @SellerMaxPrice >= 0
							THEN ISNULL(@SellerMaxPrice, MaxPrice)
						ELSE NULL
						END
					,IdListing = ISNULL(@SellerIdListing, IdListing)
					,Address1 = ISNULL(@SellerAddress1, Address1)
					,Address2 = ISNULL(@SellerAddress2, Address2)
					,Country = ISNULL(@SellerCountry, Country)
					,STATE = ISNULL(@SellerState, STATE)
					,City = ISNULL(@SellerCity, City)
					,Zip = ISNULL(@SellerZip, Zip)
				WHERE IdContact = @IdContact
			END
			ELSE IF (
					EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = (
								SELECT TOP 1 IdContactType
								FROM dbo.Contact_ContactTypes WITH (NOLOCK)
								WHERE LeadType = 'Seller'
								)
						)
					)
			BEGIN
				INSERT INTO SellerPreference (
					IdContact
					,IdListing
					,Address1
					,Address2
					,Country
					,STATE
					,City
					,Zip
					,Bedrooms
					,Bathrooms
					,MinPrice
					,MaxPrice
					)
				SELECT @IdContact
					,@SellerIdListing
					,@SellerAddress1
					,@SellerAddress2
					,@SellerCountry
					,@SellerState
					,@SellerCity
					,@SellerZip
					,@SellerBedrooms
					,@SellerBathrooms
					,@SellerMinPrice
					,@SellerMaxPrice
			END

			---Contact RenterPreference
			IF (
					EXISTS (
						SELECT 1
						FROM dbo.RenterPreference WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					)
			BEGIN
				UPDATE RenterPreference
				SET Bedrooms = ISNULL(@RenterBedrooms, Bedrooms)
					,Bathrooms = ISNULL(@RenterBathrooms, Bathrooms)
					,MinPrice = CASE 
						WHEN @RenterMinPrice >= 0
							THEN ISNULL(@RenterMinPrice, MinPrice)
						ELSE NULL
						END
					,MaxPrice = CASE 
						WHEN @RenterMaxPrice >= 0
							THEN ISNULL(@RenterMaxPrice, MaxPrice)
						ELSE NULL
						END
					,IdListing = ISNULL(@RenterIdListing, IdListing)
					,Address1 = ISNULL(@RenterAddress1, Address1)
					,Address2 = ISNULL(@RenterAddress2, Address2)
					,Country = ISNULL(@RenterCountry, Country)
					,STATE = ISNULL(@RenterState, STATE)
					,City = ISNULL(@RenterCity, City)
					,Zip = ISNULL(@RenterZip, Zip)
					,Budget = CASE 
						WHEN @RenterBudget >= 0
							THEN ISNULL(@RenterBudget, Budget)
						ELSE NULL
						END
				WHERE IdContact = @IdContact
			END
			ELSE IF (
					EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = (
								SELECT TOP 1 IdContactType
								FROM dbo.Contact_ContactTypes WITH (NOLOCK)
								WHERE LeadType = 'Renter'
								)
						)
					)
			BEGIN
				INSERT INTO RenterPreference (
					IdContact
					,IdListing
					,Address1
					,Address2
					,Country
					,STATE
					,City
					,Zip
					,Bedrooms
					,Bathrooms
					,MinPrice
					,MaxPrice
					,Budget
					)
				SELECT @IdContact
					,@RenterIdListing
					,@RenterAddress1
					,@RenterAddress2
					,@RenterCountry
					,@RenterState
					,@RenterCity
					,@RenterZip
					,@RenterBedrooms
					,@RenterBathrooms
					,@RenterMinPrice
					,@RenterMaxPrice
					,@RenterBudget
			END

			---Contact LandlordPreference
			IF (
					EXISTS (
						SELECT 1
						FROM dbo.LandlordPreference WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					)
			BEGIN
				UPDATE LandlordPreference
				SET Bedrooms = ISNULL(@LandlordBedrooms, Bedrooms)
					,Bathrooms = ISNULL(@LandlordBathrooms, Bathrooms)
					,MinPrice = CASE 
						WHEN @LandlordMinPrice >= 0
							THEN ISNULL(@LandlordMinPrice, MinPrice)
						ELSE NULL
						END
					,MaxPrice = CASE 
						WHEN @LandlordMaxPrice >= 0
							THEN ISNULL(@LandlordMaxPrice, MaxPrice)
						ELSE NULL
						END
					,IdListing = ISNULL(@LandlordIdListing, IdListing)
					,Address1 = ISNULL(@LandlordAddress1, Address1)
					,Address2 = ISNULL(@LandlordAddress2, Address2)
					,Country = ISNULL(@LandlordCountry, Country)
					,STATE = ISNULL(@LandlordState, STATE)
					,City = ISNULL(@LandlordCity, City)
					,Zip = ISNULL(@LandlordZip, Zip)
				WHERE IdContact = @IdContact
			END
			ELSE IF (
					EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = (
								SELECT TOP 1 IdContactType
								FROM dbo.Contact_ContactTypes WITH (NOLOCK)
								WHERE LeadType = 'Landlord'
								)
						)
					)
			BEGIN
				INSERT INTO LandlordPreference (
					IdContact
					,IdListing
					,Address1
					,Address2
					,Country
					,STATE
					,City
					,Zip
					,Bedrooms
					,Bathrooms
					,MinPrice
					,MaxPrice
					)
				SELECT @IdContact
					,@LandlordIdListing
					,@LandlordAddress1
					,@LandlordAddress2
					,@LandlordCountry
					,@LandlordState
					,@LandlordCity
					,@LandlordZip
					,@LandlordBedrooms
					,@LandlordBathrooms
					,@LandlordMinPrice
					,@LandlordMaxPrice
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM ContactTypes CT
					INNER JOIN Contact_ContactTypes CCT ON CT.IdContactType = CCT.IdContactType
					WHERE CT.IdContact = @IdContact
						AND ISNULL(CCT.LeadType, '') <> ''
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
			SET IdLeadType = @IdLeadType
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
					,@IdCampaign INT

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
				,'Updated Contact : ' + @FirstName + ' ' + @LastName + ' / ' + ISNULL(Email, '') AS [Message]
				,0 AS IsDuplicate
			FROM @ContactEmails
			WHERE [Primary] = 1
				AND (
					[Action] IN (
						'add'
						,'update'
						)
					OR [Action] IS NULL
					)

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