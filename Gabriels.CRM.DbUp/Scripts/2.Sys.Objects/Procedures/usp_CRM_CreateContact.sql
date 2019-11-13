
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContact] @IdAgent VARCHAR(50)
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
	,@RenterBudget DECIMAL(14, 2) = 0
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
	,@CompanyEmployeeCount INT = NULL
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
	,@ContactAreas ContactAreaTVP readonly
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
	,@IdAppUser INT = NULL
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

		IF @IdContactStatus IS NULL
		BEGIN
			SELECT @IdContactStatus = IdContactStatus
			FROM Configuration_ContactStatus
			WHERE [Name] = 'New'
		END

		IF @IdLeadType IS NULL
		BEGIN
			SELECT @IdLeadType = IdLeadType
			FROM LeadType
			WHERE [Key] = 'web'
		END

		IF (
				dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-consultant-behavior') = 1
				OR dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-consultant-behavior') = 1
				)
		BEGIN
			SET @IdAgent = ''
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
		Inner Join Configuration_Tags b
		ON a.IdTag=b.IdTag
		Where a.IdAccountGroup=@IdAccountGroup
		AND (a.IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount) OR a.IdAccount=0)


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
			FROM AppUser WITH (NOLOCK)
			WHERE IdRecord = @IdAgent
				AND IdAccountGroup = @IdAccountGroup

		--------------------------------------------------- 
		-- Check Contact Exists 
		--------------------------------------------------- 
		SELECT @IdContact = a.idcontact
		FROM dbo.contact a
		INNER JOIN contactemails b ON a.idcontact = b.idcontact
			AND b.[primary] = 1
		WHERE Isnull(b.email, '') = Isnull(@EmailCheck, '')
			AND (
				(
					Isnull(FirstName, '') = Isnull(@FirstName, '')
					AND Isnull(LastName, '') = Isnull(@LastName, '')
					)
				OR (
					@AllowOverwrite = 1
					AND Isnull(@EmailCheck, '') <> ''
					)
				)
			AND Idaccount = @IdAccount
			AND Idaccountgroup = @IdAccountGroup
			AND Isnull(idagent, '') = Isnull(@IdAgent, '')
			AND Active = 1

		SELECT @ClientIdWebsite = idwebsite
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_ParentAccounts
		WHERE Idaccountgroup = @IdAccountGroup
			AND Idaccount =  dbo.Udf_crm_getprimaryaccount(@IdAccountGroup, @IdAccount)

		IF @ClientIdWebsite = 258
			AND EXISTS (
				SELECT 1
				FROM configuration_unsubscribedemails WITH (NOLOCK)
				WHERE idwebsite = @ClientIdWebsite
					AND email = @EmailCheck
				)
			SET @UnSubscribed = 1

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
						)
					SELECT @IdContact
						,IdAppUser
						,IdAccountGroup
						,IdAccount
						,IdAgent
						,AssignmentType
						,AccountHierarchy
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

					DECLARE @RelationName VARCHAR(32)
						,@IdContactRelationshipType INT
						,@RelationBirthday DATE = NULL
						,@RelationNotes VARCHAR(max) = NULL
						,@RelationMin INT
						,@RelationMax INT

					SELECT @RelationMin = Min(idcontactfamilymember)
						,@RelationMax = Max(idcontactfamilymember)
					FROM @ContactFamilyMembers

					WHILE @RelationMin <= @RelationMax
					BEGIN
						SELECT @RelationName = ISNULL(FirstName,'')+' '+ISNULL(LastName,'')
							,@IdContactRelationshipType = idcontactrelationshiptype
							,@RelationBirthday = birthday
							,@RelationNotes = notes
						FROM @ContactFamilyMembers
						WHERE idcontactfamilymember = @RelationMin

						EXEC [Usp_addcontactfamilymember] @IdContact = @IdContact
							,@Name = @RelationName
							,@IdContactRelationshipType = @IdContactRelationshipType
							,@Birthday = @RelationBirthday
							,@Notes = @RelationNotes

						SELECT @RelationMin = Min(idcontactfamilymember)
						FROM @ContactFamilyMembers
						WHERE idcontactfamilymember > @RelationMin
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
						,Region
						)
					SELECT @Idcontact
						,NAME
						,Region
					FROM @ContactLocations

					INSERT INTO contactarea (
						idcontact
						,NAME
						,Region
						)
					SELECT @IdContact
						,NAME
						,Region
					FROM @ContactAreas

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
												)
										)
								)
							)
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
							,@IdPropertyPurpose

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Seller'
										)
								)
							)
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
							,ISNULL(@SellerAddress1, '')
							,@SellerAddress2
							,ISNULL(@SellerCountry, '')
							,@SellerState
							,ISNULL(@SellerCity, '')
							,ISNULL(@SellerZip, '')
							,ISNULL(@SellerBedrooms, 0)
							,ISNULL(@SellerBathrooms, 0)
							,@SellerMinPrice
							,@SellerMaxPrice

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Renter'
										)
								)
							)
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
							,ISNULL(@RenterAddress1, '')
							,@RenterAddress2
							,@RenterCountry
							,@RenterState
							,@RenterCity
							,ISNULL(@RenterZip, '')
							,ISNULL(@RenterBedrooms, 0)
							,ISNULL(@RenterBathrooms, 0)
							,@RenterMinPrice
							,@RenterMaxPrice
							,@RenterBudget

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Landlord'
										)
								)
							)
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
							,ISNULL(@LandlordAddress1, '')
							,@LandlordAddress2
							,ISNULL(@LandlordCountry, '')
							,@LandlordState
							,ISNULL(@LandlordCity, '')
							,ISNULL(@LandlordZip, '')
							,ISNULL(@LandlordBedrooms, 0)
							,ISNULL(@LandlordBathrooms, 0)
							,@LandlordMinPrice
							,@LandlordMaxPrice

					INSERT INTO contact_note (
						idcontact
						,note
						)
					SELECT @IdContact
						,note
					FROM @ContactNotes

					EXEC usp_CRM_ContactListingAddressUpdate @IdContact
						,@IdAccountGroup
						,@IdWebsite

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
					BEGIN
						SET @LeadFlag = CASE 
								WHEN Isnull(@IdAgent, '') = ''
									THEN @LeadFlag
								ELSE NULL
								END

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

						IF ISNULL(@IdAgent, '') <> ''
							EXEC Usp_crm_appendleadactivity @IdLead = @IdLead
								,@IdLeadContact = @IdContact
								,@ActivityType = 1
								,@IdAgent = @IdAgent
								,@IdRecord = ''
								,@Comments = 'Lead Assigned'
					END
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Birthday'

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Anniversary'

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = CASE 
							WHEN @IdPurchaseType = 1
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Home Purchase Date for "Home" purchase type'
							WHEN @IdPurchaseType = 2
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Lease/Rent Date for "Lease/Rent" purchase type'
							ELSE ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + 'Purchase Date'
							END

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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
					--------------------------------------------------- 
					-- Contact Already Exists 
					--------------------------------------------------- 
			ELSE
			BEGIN
				IF @AllowOverwrite = 1
					SET @Message = 'No Matching Contact for update : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
				ELSE IF @UnSubscribed = 1
					SET @Message = 'The Contact email is already unsubscribed : ' + @EmailCheck
				ELSE
				BEGIN
					SET @Message = 'Duplicated Contact : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
					SET @IsDuplicate = 1
				END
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
	ON [dbo].
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContact] @IdAgent VARCHAR(50)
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
	,@RenterBudget DECIMAL(14, 2) = 0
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
	,@CompanyEmployeeCount INT = NULL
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
	,@ContactAreas ContactAreaTVP readonly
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
	,@IdAppUser INT = NULL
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

		IF @IdContactStatus IS NULL
		BEGIN
			SELECT @IdContactStatus = IdContactStatus
			FROM Configuration_ContactStatus
			WHERE [Name] = 'New'
		END

		IF @IdLeadType IS NULL
		BEGIN
			SELECT @IdLeadType = IdLeadType
			FROM LeadType
			WHERE [Key] = 'web'
		END

		IF (
				dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-consultant-behavior') = 1
				OR dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-consultant-behavior') = 1
				)
		BEGIN
			SET @IdAgent = ''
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
		Inner Join Configuration_Tags b
		ON a.IdTag=b.IdTag
		Where a.IdAccountGroup=@IdAccountGroup
		AND (a.IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount) OR a.IdAccount=0)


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
			FROM AppUser WITH (NOLOCK)
			WHERE IdRecord = @IdAgent
				AND IdAccountGroup = @IdAccountGroup

		--------------------------------------------------- 
		-- Check Contact Exists 
		--------------------------------------------------- 
		SELECT @IdContact = a.idcontact
		FROM dbo.contact a
		INNER JOIN contactemails b ON a.idcontact = b.idcontact
			AND b.[primary] = 1
		WHERE Isnull(b.email, '') = Isnull(@EmailCheck, '')
			AND (
				(
					Isnull(FirstName, '') = Isnull(@FirstName, '')
					AND Isnull(LastName, '') = Isnull(@LastName, '')
					)
				OR (
					@AllowOverwrite = 1
					AND Isnull(@EmailCheck, '') <> ''
					)
				)
			AND Idaccount = @IdAccount
			AND Idaccountgroup = @IdAccountGroup
			AND Isnull(idagent, '') = Isnull(@IdAgent, '')
			AND Active = 1

		SELECT @ClientIdWebsite = idwebsite
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_ParentAccounts
		WHERE Idaccountgroup = @IdAccountGroup
			AND Idaccount =  dbo.Udf_crm_getprimaryaccount(@IdAccountGroup, @IdAccount)

		IF @ClientIdWebsite = 258
			AND EXISTS (
				SELECT 1
				FROM configuration_unsubscribedemails WITH (NOLOCK)
				WHERE idwebsite = @ClientIdWebsite
					AND email = @EmailCheck
				)
			SET @UnSubscribed = 1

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
						)
					SELECT @IdContact
						,IdAppUser
						,IdAccountGroup
						,IdAccount
						,IdAgent
						,AssignmentType
						,AccountHierarchy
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

					DECLARE @RelationName VARCHAR(32)
						,@IdContactRelationshipType INT
						,@RelationBirthday DATE = NULL
						,@RelationNotes VARCHAR(max) = NULL
						,@RelationMin INT
						,@RelationMax INT

					SELECT @RelationMin = Min(idcontactfamilymember)
						,@RelationMax = Max(idcontactfamilymember)
					FROM @ContactFamilyMembers

					WHILE @RelationMin <= @RelationMax
					BEGIN
						SELECT @RelationName = ISNULL(FirstName,'')+' '+ISNULL(LastName,'')
							,@IdContactRelationshipType = idcontactrelationshiptype
							,@RelationBirthday = birthday
							,@RelationNotes = notes
						FROM @ContactFamilyMembers
						WHERE idcontactfamilymember = @RelationMin

						EXEC [Usp_addcontactfamilymember] @IdContact = @IdContact
							,@Name = @RelationName
							,@IdContactRelationshipType = @IdContactRelationshipType
							,@Birthday = @RelationBirthday
							,@Notes = @RelationNotes

						SELECT @RelationMin = Min(idcontactfamilymember)
						FROM @ContactFamilyMembers
						WHERE idcontactfamilymember > @RelationMin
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
						,Region
						)
					SELECT @Idcontact
						,NAME
						,Region
					FROM @ContactLocations

					INSERT INTO contactarea (
						idcontact
						,NAME
						,Region
						)
					SELECT @IdContact
						,NAME
						,Region
					FROM @ContactAreas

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
												)
										)
								)
							)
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
							,@IdPropertyPurpose

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Seller'
										)
								)
							)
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
							,ISNULL(@SellerAddress1, '')
							,@SellerAddress2
							,ISNULL(@SellerCountry, '')
							,@SellerState
							,ISNULL(@SellerCity, '')
							,ISNULL(@SellerZip, '')
							,ISNULL(@SellerBedrooms, 0)
							,ISNULL(@SellerBathrooms, 0)
							,@SellerMinPrice
							,@SellerMaxPrice

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Renter'
										)
								)
							)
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
							,ISNULL(@RenterAddress1, '')
							,@RenterAddress2
							,@RenterCountry
							,@RenterState
							,@RenterCity
							,ISNULL(@RenterZip, '')
							,ISNULL(@RenterBedrooms, 0)
							,ISNULL(@RenterBathrooms, 0)
							,@RenterMinPrice
							,@RenterMaxPrice
							,@RenterBudget

					IF (
							EXISTS (
								SELECT 1
								FROM ContactTypes
								WHERE IdContact = @IdContact
									AND IdContactType = (
										SELECT TOP 1 IdContactType
										FROM Contact_ContactTypes
										WHERE LeadType = 'Landlord'
										)
								)
							)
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
							,ISNULL(@LandlordAddress1, '')
							,@LandlordAddress2
							,ISNULL(@LandlordCountry, '')
							,@LandlordState
							,ISNULL(@LandlordCity, '')
							,ISNULL(@LandlordZip, '')
							,ISNULL(@LandlordBedrooms, 0)
							,ISNULL(@LandlordBathrooms, 0)
							,@LandlordMinPrice
							,@LandlordMaxPrice

					INSERT INTO contact_note (
						idcontact
						,note
						)
					SELECT @IdContact
						,note
					FROM @ContactNotes

					EXEC usp_CRM_ContactListingAddressUpdate @IdContact
						,@IdAccountGroup
						,@IdWebsite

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
					BEGIN
						SET @LeadFlag = CASE 
								WHEN Isnull(@IdAgent, '') = ''
									THEN @LeadFlag
								ELSE NULL
								END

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

						IF ISNULL(@IdAgent, '') <> ''
							EXEC Usp_crm_appendleadactivity @IdLead = @IdLead
								,@IdLeadContact = @IdContact
								,@ActivityType = 1
								,@IdAgent = @IdAgent
								,@IdRecord = ''
								,@Comments = 'Lead Assigned'
					END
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Birthday'

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Anniversary'

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND idrecord = @IdAgent
							AND active = 'Y'

					IF @IdAppUser IS NULL
						SELECT @IdAppUser = idappuser
						FROM appuser
						WHERE idaccountgroup = @IdAccountGroup
							AND dbo.Udf_crm_getprimaryaccount(idaccountgroup, idaccount) = @IdAccount
							AND dbo.Udf_isuserauthorized(idappuser, 'view-calendar') = 1
							AND active = 'Y'

					SET @EventName = CASE 
							WHEN @IdPurchaseType = 1
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Home Purchase Date for "Home" purchase type'
							WHEN @IdPurchaseType = 2
								THEN ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' Lease/Rent Date for "Lease/Rent" purchase type'
							ELSE ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + 'Purchase Date'
							END

					EXEC Usp_crm_createcalendarevent @IdAccountGroup = @IdAccountGroup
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
					--------------------------------------------------- 
					-- Contact Already Exists 
					--------------------------------------------------- 
			ELSE
			BEGIN
				IF @AllowOverwrite = 1
					SET @Message = 'No Matching Contact for update : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
				ELSE IF @UnSubscribed = 1
					SET @Message = 'The Contact email is already unsubscribed : ' + @EmailCheck
				ELSE
				BEGIN
					SET @Message = 'Duplicated Contact : ' + ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' / ' + @EmailCheck
					SET @IsDuplicate = 1
				END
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



	TO [crm]


