SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateContact] @IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@FirstName NVARCHAR(100)
	,@LastName NVARCHAR(100)
	,@ContactEmails ContactEmailTVP readonly
	,@ExtraInfo VARCHAR(max) = '[]'
	,@ContactTags ContactTagTVP readonly
	,@IdParentContact INT = NULL
	,@ShowResult CHAR(1) = 'Y'
	,@AllowOverwrite BIT = 0
	,@Consultant VARCHAR(200) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = 0
	,@CommercialBudget DECIMAL(14, 2) = 0
	,@Title VARCHAR(32) = NULL
	,@Birthday DATE = NULL
	,@Anniversary DATE = NULL
	,@IdPurchaseType INT = NULL
	,@PurchaseDate DATE = NULL
	,@SubscribedToEmails BIT = 1
	,@DateModified DATETIME = NULL
	,@ContactPhones ContactPhoneTVP readonly
	,@AutoConvertToLead BIT = 0
	,@AdditionalInfo VARCHAR(max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@IdCompany INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount NVARCHAR(300) = NULL
	,@ContactAddresses ContactAddressTVP readonly
	,@ContactListings ContactListingTVP readonly
	,@ContactFamilyMembers ContactFamilyMemberTVP readonly
	,@ContactTypes CONTACTTYPETVP readonly
	,@Comments NVARCHAR(max) = NULL
	,@IdContactStatus INT = NULL
	,@IdLeadType INT = NULL
	,@LeadFlag VARCHAR(max) = NULL
	,@ConvertToLead BIT = 0
	,@ContactLocations ContactLocationTVP readonly
	,@ContactPropertyTypes ContactPropertyTypeTVP readonly
	,@ContactLifeStyles ContactLifeStyleTVP readonly
	,@ContactChannels ContactChannelTVP readonly
	,@ContactClientCustomerTypes ContactClientCustomerTypeTVP readonly
	,@ContactPropertyDescriptionTypes ContactPropertyDescriptionTypeTVP readonly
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
	,@MinCapRate NUMERIC(5, 2) = NULL
	,@MaxCapRate NUMERIC(5, 2) = NULL
	,@ContactNotes ContactNoteTVP readonly
	,@IdLevelOfInterest INT = NULL
	,@Referral DECIMAL(4, 2) = NULL
	,@IdAppUserContext INT = NULL
	,@SellerPreference ContactPreferenceTVP READONLY
	,@RenterPreference ContactPreferenceTVP READONLY
	,@LandLordPreference ContactPreferenceTVP READONLY
	,@SellerListingPreference ContactListingPreferenceTVP READONLY
	,@RenterListingPreference ContactListingPreferenceTVP READONLY
	,@LandlordListingPreference ContactListingPreferenceTVP READONLY
	,@IdAppUserConsultant INT = NULL
	,@SecondaryOwners SecondaryOwnerTVP readonly
	,@IdPropertyPurpose INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRANSACTION CreateContact;

	BEGIN TRY
		DECLARE @IdContact INT
		DECLARE @Message VARCHAR(4000)
		DECLARE @IdLead INT
			,@ClientIdWebsite INT
			,@UnSubscribed BIT = 0
			,@MinId INT = 0
			,@MaxId INT = 0
			,@TagId INT
			,@EventName VARCHAR(1000)
			,@IsDuplicate BIT = 0
			,@NewIdCompany INT
			,@AccountHierarchy VARCHAR(255)
			,@SecondaryOwnerExists BIT = 0
			,@FeatureConfiguration VARCHAR(MAX)
			,@IdAppuser INT
			,@IdDripMarketingWorkflow INT
			,@IdCalendarEvent INT
			,@IdCampaign INT

		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

		SET @IdAppuser = (
				SELECT TOP 1 IdAppuser
				FROM vw_AppUser_AppUserContexts
				WHERE IdAppUserContext = @IdAppUserContext
				)

		SELECT @FeatureConfiguration = ISNULL(Configuration, '')
		FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

		IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableLeadFunctionality') = 'False'
			SET @ConvertToLead = 1

		IF @IdContactStatus IS NULL
		BEGIN
			SELECT @IdContactStatus = IdContactStatus
			FROM Configuration_ContactStatus
			WHERE [Name] = 'New'
		END

		IF @IdLeadType IS NULL
		BEGIN
			SELECT @IdLeadType = IdLeadType
			FROM Configuration_LeadTypes
			WHERE [Key] = 'web'
		END

		CREATE TABLE #tag (
			idno INT IDENTITY(1, 1)
			,tagname NVARCHAR(100)
			,IdTag INT
			)

		INSERT INTO #tag (
			tagname
			,IdTag
			)
		SELECT NAME
			,IdTag
		FROM @ContactTags
		
		UNION
		
		SELECT b.Name
			,b.IdTag
		FROM Configuration_LeadConversion a
		INNER JOIN Configuration_Tags b ON a.IdTag = b.IdTag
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
			AND a.Title IS NULL

		SELECT @MinId = Min(idno)
			,@MaxId = Max(idno)
		FROM #tag

		DECLARE @EmailCheck VARCHAR(150)

		SELECT @EmailCheck = email
		FROM @ContactEmails
		WHERE [primary] = 1

		IF NOT EXISTS (
				SELECT 1
				FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
			SELECT @IdAccount = IdAccount
			FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = @IdAccountGroup

		IF EXISTS (
				SELECT TOP 1 1
				FROM @SecondaryOwners
				)
			SET @SecondaryOwnerExists = 1

		--------------------------------------------------- 
		-- Check Contact Exists 
		--------------------------------------------------- 
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_ContactSecondaryOwners CS WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
		BEGIN
			SELECT @IdContact = a.IdContact
			FROM dbo.Contact a WITH (NOLOCK)
			INNER JOIN ContactEmails b WITH (NOLOCK) ON a.IdContact = b.IdContact
				AND b.[primary] = 1
			LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON a.IdContact = CS.IdContact
			LEFT JOIN @SecondaryOwners S ON CS.IdAppUser = S.IdAppUser
			WHERE ISNULL(b.Email, '') = ISNULL(@EmailCheck, '')
				AND (
					(
						ISNULL(FirstName, '') = ISNULL(@FirstName, '')
						AND ISNULL(LastName, '') = ISNULL(@LastName, '')
						)
					OR (
						@AllowOverwrite = 1
						AND ISNULL(@EmailCheck, '') <> ''
						)
					)
				AND a.IdAccount = @IdAccount
				AND a.IdAccountGroup = @IdAccountGroup
				AND ISNULL(a.IdAgent, '') = ISNULL(@IdAgent, '')
				AND (
					@SecondaryOwnerExists = 0
					OR S.IdAppUser IS NOT NULL
					)
				AND Active = 1
		END
		ELSE
		BEGIN
			SELECT @IdContact = a.IdContact
			FROM dbo.Contact a WITH (NOLOCK)
			INNER JOIN ContactEmails b WITH (NOLOCK) ON a.IdContact = b.IdContact
				AND b.[primary] = 1
			WHERE ISNULL(b.Email, '') = ISNULL(@EmailCheck, '')
				AND (
					(
						ISNULL(FirstName, '') = ISNULL(@FirstName, '')
						AND ISNULL(LastName, '') = ISNULL(@LastName, '')
						)
					OR (
						@AllowOverwrite = 1
						AND ISNULL(@EmailCheck, '') <> ''
						)
					)
				AND Idaccount = @IdAccount
				AND Idaccountgroup = @IdAccountGroup
				AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
				AND Active = 1
		END

		SELECT @ClientIdWebsite = idwebsite
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_ParentAccounts
		WHERE Idaccountgroup = @IdAccountGroup
			AND Idaccount = dbo.Udf_crm_getprimaryaccount(@IdAccountGroup, @IdAccount)

		IF @ClientIdWebsite = 258
			AND EXISTS (
				SELECT 1
				FROM configuration_unsubscribedemails WITH (NOLOCK)
				WHERE idwebsite = @ClientIdWebsite
					AND email = @EmailCheck
				)
			SET @UnSubscribed = 1

		IF ISNULL(@IdContact, '') <> ''
			AND @AllowOverwrite != 1
			AND @UnSubscribed != 1
		BEGIN
			SET @IsDuplicate = 1
		END

		--------------------------------------------------- 
		-- Contact Exists 
		--------------------------------------------------- 
		IF @AllowOverwrite = 1
			AND Isnull(@IdContact, '') <> ''
			AND Isnull(@EmailCheck, '') <> ''
		BEGIN
			UPDATE dbo.contact
			SET FirstName = Isnull(@FirstName, FirstName)
				,LastName = Isnull(@LastName, LastName)
				,extrainfo = Isnull(@ExtraInfo, extrainfo)
			--Tag=ISNULL(@Tag,Tag) 
			WHERE idcontact = @IdContact

			WHILE @MinId <= @MaxID
			BEGIN
				SELECT @TagId = IdTag
				FROM #tag
				WHERE idno = @MinId

				IF EXISTS (
						SELECT 1
						FROM dbo.contacttag
						WHERE idcontact = @IdContact
							AND IdTag = @TagId
							AND active = 0
						)
					UPDATE contacttag
					SET active = 1
					WHERE idcontact = @IdContact
						AND IdTag = @TagId
						AND active = 0
				ELSE IF NOT EXISTS (
						SELECT 1
						FROM dbo.contacttag
						WHERE idcontact = @IdContact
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

			UPDATE contacttag
			SET active = 0
			WHERE idcontact = @IdContact
				AND IdTag NOT IN (
					SELECT IdTag
					FROM #tag
					)

			SET @Message = 'Contact Updated'
		END
		ELSE
		BEGIN
			IF @IdContact IS NULL
				AND @AllowOverwrite = 0
			BEGIN
				IF @IdContact IS NULL
					AND @UnSubscribed = 0
				BEGIN
					--------------------------------------------------- 
					-- Create Contact 
					--------------------------------------------------- 
					IF @IdParentContact IS NOT NULL
					BEGIN
						SELECT @IdAgent = Isnull(@IdAgent, idagent)
						FROM dbo.contact
						WHERE idcontact = @IdParentContact
					END

					INSERT INTO dbo.Contact (
						idparentcontact
						,idagent
						,idaccount
						,idaccountgroup
						,FirstName
						,LastName
						,extrainfo
						,datecreated
						,active
						,datemodified
						,consultant
						,subscribedtoemails
						,title
						,birthday
						,anniversary
						,idpurchasetype
						,purchasedate
						,additionalinfo
						,website
						,officelocation
						,idcompany
						,IdAppUserConsultant
						,IdContactStatus
						,AccountHierarchy
						)
					VALUES (
						@IdParentContact
						,Isnull(@IdAgent, '')
						,@IdAccount
						,@IdAccountGroup
						,Isnull(@FirstName, '')
						,Isnull(@LastName, '')
						,@ExtraInfo
						,-- ExtraInfo - varchar(max) 
						CASE 
							WHEN (
									@IdAccountGroup = 10
									AND @IdAccount = 601
									)
								THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, Getdate(), NULL)
							ELSE Getdate()
							END
						,-- DateCreated - datetime 
						1
						,-- Active - char(1) 
						Getdate()
						,Isnull(@Consultant, '')
						,@SubscribedToEmails
						,@Title
						,@Birthday
						,@Anniversary
						,@IdPurchaseType
						,@PurchaseDate
						,@AdditionalInfo
						,@Website
						,@OfficeLocation
						,@IdCompany
						,@IdAppUserConsultant
						,@IdContactStatus
						,@AccountHierarchy
						)

					SET @IdContact = Scope_identity()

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
						,ISNULL(DateAssigned, Getdate())
					FROM @SecondaryOwners

					WHILE @MinId <= @MaxID
					BEGIN
						SELECT @TagId = IdTag
						FROM #tag
						WHERE idno = @MinId

						IF EXISTS (
								SELECT 1
								FROM dbo.contacttag
								WHERE idcontact = @IdContact
									AND IdTag = @TagId
									AND active = 0
								)
							UPDATE contacttag
							SET active = 1
							WHERE idcontact = @IdContact
								AND IdTag = @TagId
								AND active = 0
						ELSE IF NOT EXISTS (
								SELECT 1
								FROM dbo.contacttag
								WHERE idcontact = @IdContact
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

					INSERT INTO contactphones (
						idcontact
						,idphonetype
						,phone
						,verified
						,[primary]
						)
					SELECT @IdContact
						,idphonetype
						,phone
						,verified
						,[primary]
					FROM @ContactPhones

					INSERT INTO contactemails (
						idcontact
						,email
						,verified
						,[primary]
						)
					SELECT @IdContact
						,email
						,verified
						,[primary]
					FROM @ContactEmails

					IF Isnull(@CompanyName, '') <> ''
						AND Isnull(@IdCompany, '') = ''
					BEGIN
						INSERT INTO contactcompanies (
							idwebsite
							,NAME
							,employeecount
							)
						SELECT @IdWebsite
							,@CompanyName
							,@CompanyEmployeeCount

						SET @NewIdCompany = Scope_identity()

						UPDATE contact
						SET idcompany = @NewIdCompany
						WHERE idcontact = @Idcontact
					END

					INSERT INTO contactaddresses (
						idcontact
						,address1
						,address2
						,city
						,STATE
						,zip
						,country
						)
					SELECT @Idcontact
						,address1
						,address2
						,city
						,[state]
						,zip
						,country
					FROM @ContactAddresses

					DECLARE @RelationshipFirstName VARCHAR(32)
						,@RelationshipLastName VARCHAR(32)
						,@IdContactRelationshipType INT
						,@RelationBirthday DATE = NULL
						,@RelationNotes VARCHAR(max) = NULL
						,@RelationshipEmail VARCHAR(100)
						,@RelationMin INT
						,@RelationMax INT

					SELECT @RelationMin = Min(Idcontactfamilymember)
						,@RelationMax = Max(IdContactFamilyMember)
					FROM @ContactFamilyMembers

					WHILE @RelationMin <= @RelationMax
					BEGIN
						SELECT @RelationshipFirstName = FirstName
							,@RelationshipLastName = LastName
							,@IdContactRelationshipType = IdContactRelationshipType
							,@RelationBirthday = birthday
							,@RelationNotes = notes
							,@RelationshipEmail = Email
						FROM @ContactFamilyMembers
						WHERE IdContactFamilyMember = @RelationMin

						EXEC [usp_AddContactFamilyMember] @IdContact = @IdContact
							,@FirstName = @RelationshipFirstName
							,@LastName = @RelationshipLastName
							,@IdContactRelationshipType = @IdContactRelationshipType
							,@Birthday = @RelationBirthday
							,@Notes = @RelationNotes
							,@Email = @RelationshipEmail

						SELECT @RelationMin = Min(IdContactFamilyMember)
						FROM @ContactFamilyMembers
						WHERE IdContactFamilyMember > @RelationMin
					END

					INSERT INTO contacttypes (
						idcontact
						,idcontacttype
						)
					SELECT @IdContact
						,idcontacttype
					FROM @ContactTypes

					INSERT INTO contactlocation (
						idcontact
						,NAME
						,IdRegion
						)
					SELECT @Idcontact
						,NAME
						,IdRegion
					FROM @ContactLocations

					INSERT INTO contactpropertytype (
						idcontact
						,idpropertytype
						)
					SELECT @IdContact
						,idpropertytype
					FROM @ContactPropertyTypes

					INSERT INTO contactlifestyle (
						idcontact
						,idlifestyle
						)
					SELECT @IdContact
						,idlifestyle
					FROM @ContactLifeStyles

					INSERT INTO contactchannel (
						idcontact
						,idchannel
						)
					SELECT @IdContact
						,idchannel
					FROM @ContactChannels

					INSERT INTO contactclientcustomertype (
						idcontact
						,idclientcustomertype
						)
					SELECT @IdContact
						,idclientcustomertype
					FROM @ContactClientCustomerTypes

					INSERT INTO contactpropertydescriptiontype (
						idcontact
						,idpropertydescriptiontype
						)
					SELECT @IdContact
						,idpropertydescriptiontype
					FROM @ContactPropertyDescriptionTypes

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType IN (
										SELECT IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType IN (
												'Residential'
												,'Commercial'
												,'Buyer'
												)
										)
								)
							)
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
							INSERT INTO SellerPreference (
								IdContact
								,IdLevelOfInterest
								)
							SELECT @IdContact
								,IdLevelOfInterest
							FROM @SellerPreference
						END
					END

					IF EXISTS (
							SELECT 1
							FROM ContactTypes
							WHERE IdContact = @IdContact
								AND IdContactType = (
									SELECT TOP 1 IdContactType
									FROM Contact_ContactTypes
									WHERE LeadType = 'Renter'
									)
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
							INSERT INTO RenterPreference (
								IdContact
								,IdLevelOfInterest
								,Budget
								)
							SELECT @IdContact
								,IdLevelOfInterest
								,Budget
							FROM @RenterPreference
						END
					END

					IF EXISTS (
							SELECT 1
							FROM ContactTypes
							WHERE IdContact = @IdContact
								AND IdContactType = (
									SELECT TOP 1 IdContactType
									FROM Contact_ContactTypes
									WHERE LeadType = 'Landlord'
									)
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
							INSERT INTO LandlordPreference (
								IdContact
								,IdLevelOfInterest
								)
							SELECT @IdContact
								,IdLevelOfInterest
							FROM @LandlordPreference
						END
					END

					INSERT INTO contact_note (
						idcontact
						,note
						,IdUser
						)
					SELECT @IdContact
						,note
						,@IdAppuser
					FROM @ContactNotes

					INSERT INTO Contact_ExternalSync (
						Idcontact
						,ExternalSyncId
						,SyncProviderType
						)
					SELECT @IdContact
						,''
						,1
					
					UNION
					
					SELECT @IdContact
						,''
						,2
					
					UNION
					
					SELECT @IdContact
						,''
						,3

					--------------------------------------------------- 
					-- Create Lead 
					---------------------------------------------------   
					IF EXISTS (
							SELECT 1
							FROM contact_contacttypes
							WHERE Idcontacttype IN (
									SELECT idcontacttype
									FROM @ContactTypes
									)
								AND ISNULL(LeadType, '') <> ''
							)
						OR @ConvertToLead = 1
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
							@IdLeadType
							,-- IdLeadType - int 
							@LeadFlag
							,@Referral
							)

						-- LeadFlag - varchar(max) 
						SET @IdLead = Scope_identity()

						INSERT INTO RecordLookup (IdRecord)
						SELECT CL.IdListing
						FROM @ContactListings CL
						LEFT JOIN RecordLookup RL WITH (NOLOCK) ON CL.IdListing = RL.IdRecord
						WHERE RL.IdRecord IS NULL

						INSERT INTO LeadRecordAssociation (
							IdLead
							,IdRecord
							,RecordType
							,DateCreated
							)
						SELECT @IdLead
							,idlisting
							,1
							,Getdate()
						FROM @ContactListings

						EXEC Usp_crm_appendleadactivity @IdLead = @IdLead
							,@IdLeadContact = @IdContact
							,@ActivityType = 1000
							,@IdAgent = @IdAgent
							,@IdRecord = ''
							,@Comments = 'AUTO CONTACT CONVERT'
							,@AddedInUI = 1

						IF ISNULL(@IdAgent, '') <> ''
							EXEC Usp_crm_appendleadactivity @IdLead = @IdLead
								,@IdLeadContact = @IdContact
								,@ActivityType = 1
								,@IdAgent = @IdAgent
								,@IdRecord = ''
								,@Comments = 'Lead Assigned'
								,@AddedInUI = 1
					END

					EXEC usp_CRM_ContactListingAddressUpdate @IdContact
						,@IdAccountGroup
						,@IdWebsite
				END

				DECLARE @BirthDate DATE
					,@CurrentYear INT
					,@CurrentMonth INT
					,@CurrentDay INT
					,@StartDate DATETIME
					,@EndDate DATETIME

				SELECT @BirthDate = @Birthday

				IF @Birthday IS NOT NULL
				BEGIN
					DECLARE @Birthday1 INT
						,@BirthMonth INT

					SELECT @CurrentYear = Datepart(year, Getdate())
						,@CurrentMonth = Datepart(month, Getdate())
						,@CurrentDay = Datepart(day, Getdate())

					SELECT @Birthday1 = Datepart(day, @Birthday)
						,@BirthMonth = Datepart(month, @Birthday)

					IF @CurrentMonth <= @BirthMonth
					BEGIN
						IF @CurrentDay <= @Birthday1
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @BirthMonth) + '-' + CONVERT(VARCHAR, @Birthday1) + ' 09:30:00')
					END

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Birthday'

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
				BEGIN
					DECLARE @AnniversaryDay INT
						,@AnniversaryMonth INT

					SELECT @CurrentYear = Datepart(year, Getdate())
						,@CurrentMonth = Datepart(month, Getdate())
						,@CurrentDay = Datepart(day, Getdate())

					SELECT @AnniversaryDay = Datepart(day, @Anniversary)
						,@AnniversaryMonth = Datepart(month, @Anniversary)

					IF @CurrentMonth <= @AnniversaryMonth
					BEGIN
						IF @CurrentDay <= @AnniversaryDay
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @AnniversaryMonth) + '-' + CONVERT(VARCHAR, @AnniversaryDay) + ' 09:30:00')
					END

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Anniversary'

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

				IF @PurchaseDate IS NOT NULL
				BEGIN
					DECLARE @PurchaseDay INT
						,@PurchaseMonth INT

					SELECT @CurrentYear = Datepart(year, Getdate())
						,@CurrentMonth = Datepart(month, Getdate())
						,@CurrentDay = Datepart(day, Getdate())

					SELECT @PurchaseDay = Datepart(day, @PurchaseDate)
						,@PurchaseMonth = Datepart(month, @PurchaseDate)

					IF @CurrentMonth <= @PurchaseMonth
					BEGIN
						IF @CurrentDay <= @PurchaseDay
						BEGIN
							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseDay) + ' 09:30:00')
						END
						ELSE
						BEGIN
							SET @CurrentYear = @CurrentYear + 1

							SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseDay) + ' 09:00:00')

							SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseDay) + ' 09:30:00')
						END
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, CONVERT(VARCHAR, @CurrentYear) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + '-' + CONVERT(VARCHAR, @PurchaseMonth) + ' 09:30:00')
					END

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND IdAgent = @IdAgent
							AND Active = 'Y'

					IF @IdAppUserContext IS NULL
						SELECT @IdAppUserContext = IdAppUserContext
						FROM vw_AppUser_AppUserContexts
						WHERE IdAccountGroup = @IdAccountGroup
							AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND Active = 'Y'

					SET @EventName = CASE 
							WHEN @IdPurchaseType = 1
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Home Purchase Date for "Home" purchase type'
							WHEN @IdPurchaseType = 2
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Lease/Rent Date for "Lease/Rent" purchase type'
							ELSE ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + 'Purchase Date'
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
							,@IdContact = @IdContact

					IF @IdAccountGroup = 680
						AND @IdPurchaseType IN (
							1
							,2
							)
					BEGIN
						SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
						FROM DripMarketingWorkflow
						WHERE NAME = 'Home Purchase or Rent/Lease'
							AND IdAccountGroup = 680
							AND [Status] = 10

						SET @IdAgent = ISNULL(@IdAgent, '')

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
					--------------------------------------------------- 
					-- Contact Already Exists 
					--------------------------------------------------- 
			ELSE
			BEGIN
				IF @AllowOverwrite = 1
					SET @Message = 'No Matching Contact for update : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
				ELSE IF @UnSubscribed = 1
					SET @Message = 'The Contact email is already unsubscribed : ' + @EmailCheck
				ELSE IF @IsDuplicate = 1
					SET @Message = 'Duplicated Contact : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
			END
		END

		--------------------------------------------------- 
		-- Return Results 
		--------------------------------------------------- 
		IF @ShowResult = 'Y'
		BEGIN
			SELECT (
					CASE 
						WHEN @IsDuplicate = 1
							THEN - 1
						ELSE ISNULL(@IdContact, - 1)
						END
					) AS IdContact
				,(
					CASE 
						WHEN @IsDuplicate = 1
							THEN - 1
						ELSE ISNULL(@IdLead, - 1)
						END
					) AS IdLead
				,@Message AS [Message]
				,@IsDuplicate AS IsDuplicate
		END

		COMMIT TRANSACTION CreateContact

		RETURN @IdContact
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION CreateContact

		SELECT @Message = Error_message();

		RAISERROR (
				@Message
				,16
				,1
				);

		SELECT - 1 AS Result;
	END CATCH
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CreateContact
	TO [crm]
