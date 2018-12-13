IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'Address1'
		)
	ALTER TABLE LeadRecordAssociation ADD Address1 [nvarchar] (300)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'Address2'
		)
	ALTER TABLE LeadRecordAssociation ADD Address2 [nvarchar] (300)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'Country'
		)
	ALTER TABLE LeadRecordAssociation ADD Country [nvarchar] (60)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'State'
		)
	ALTER TABLE LeadRecordAssociation ADD [State] [nvarchar] (100)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'City'
		)
	ALTER TABLE LeadRecordAssociation ADD City [nvarchar] (100)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'Zip'
		)
	ALTER TABLE LeadRecordAssociation ADD Zip [nvarchar] (100)
GO

INSERT INTO RecordLookup (
	IdRecord
	,Address
	)
SELECT DISTINCT Idlisting
	,ListingAddress
FROM ContactListings WITH (NOLOCK)
WHERE IdListing NOT IN (
		SELECT idrecord
		FROM RecordLookup WITH (NOLOCK)
		)
GO

INSERT INTO LeadRecordAssociation (
	IdLead
	,IdRecord
	,RecordType
	,Address1
	,Address2
	,Country
	,[State]
	,City
	,Zip
	,DateCreated
	)
SELECT b.IdLead
	,a.IdListing
	,1
	,Address1
	,Address2
	,Country
	,[State]
	,City
	,Zip
	,Getdate()
FROM ContactListings a WITH (NOLOCK)
INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
WHERE NOT EXISTS (
		SELECT 1
		FROM LeadRecordAssociation WITH (NOLOCK)
		WHERE IdLead = b.IdLead
			AND IdRecord = a.IdListing
		)
GO
IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
DROP PROCEDURE usp_CRM_CreateContact
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
DROP PROCEDURE usp_CRM_UpdateContact
GO

DROP TYPE [dbo].[ContactListingTVP]
GO

/****** Object:  UserDefinedTableType [dbo].[ContactListingTVP]    Script Date: 11/20/2018 6:12:19 AM ******/
CREATE TYPE [dbo].[ContactListingTVP] AS TABLE (
	[IdListing] [varchar](30) NULL
	,[Action] [varchar](20) NULL
	)
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContact] @IdContactGroup INT
	,@IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@Name NVARCHAR(100)
	,@ContactEmails CONTACTEMAILTVP readonly
	,@ExtraInfo VARCHAR(max) = '[]'
	,@ContactTags CONTACTTAGTVP readonly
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
	,@ExternalSyncId VARCHAR(200) = NULL
	,@ContactPhones CONTACTPHONETVP readonly
	,@AutoConvertToLead BIT = 0
	,@AdditionalInfo VARCHAR(max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@IdCompany INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount INT = NULL
	,@ContactAddresses CONTACTADDRESSTVP readonly
	,@ContactListings CONTACTLISTINGTVP readonly
	,@ContactFamilyMembers CONTACTFAMILYMEMBERTVP readonly
	,@ContactTypes CONTACTTYPETVP readonly
	,@Comments NVARCHAR(max) = NULL
	,@IdLeadStatus INT = 10
	,@IdLeadType INT = 10
	,@AuthenticationToken VARCHAR(500) = NULL
	,@LeadFlag VARCHAR(max) = NULL
	,@ConvertToLead BIT = 0
	,@ContactLocations CONTACTLOCATIONTVP readonly
	,@ContactAreas CONTACTAREATVP readonly
	,@ContactPropertyTypes CONTACTPROPERTYTYPETVP readonly
	,@ContactLifeStyles CONTACTLIFESTYLETVP readonly
	,@ContactChannels CONTACTCHANNELTVP readonly
	,@ContactClientCustomerTypes CONTACTCLIENTCUSTOMERTYPETVP readonly
	,@ContactPropertyDescriptionTypes CONTACTPROPERTYDESCRIPTIONTYPETVP readonly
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
	,@ContactNotes CONTACTNOTETVP readonly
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

		SELECT @MinId = Min(idno)
			,@MaxId = Max(idno)
		FROM #tag

		DECLARE @EmailCheck VARCHAR(150)

		SELECT @EmailCheck = email
		FROM @ContactEmails
		WHERE [primary] = 1

		--------------------------------------------------- 
		-- Check Contact Exists 
		--------------------------------------------------- 
		SELECT @IdContact = a.idcontact
		FROM dbo.contact a
		INNER JOIN contactemails b ON a.idcontact = b.idcontact
			AND b.[primary] = 1
		WHERE Isnull(b.email, '') = Isnull(@EmailCheck, '')
			AND (
				Isnull(NAME, '') = Isnull(@Name, '')
				OR (
					@AllowOverwrite = 1
					AND Isnull(@EmailCheck, '') <> ''
					)
				)
			AND idaccount = @IdAccount
			AND idaccountgroup = @IdAccountGroup
			AND Isnull(idagent, '') = Isnull(@IdAgent, '')
			AND active = 1

		SELECT @ClientIdWebsite = idwebsite
		FROM cache_parentaccounts
		WHERE idaccountgroup = @IdAccountGroup
			AND idaccount = dbo.Udf_crm_getprimaryaccount(@IdAccountGroup, @IdAccount)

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
			SET NAME = Isnull(@Name, NAME)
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

					INSERT INTO dbo.contact (
						idcontactgroup
						,idparentcontact
						,idagent
						,idaccount
						,idaccountgroup
						,NAME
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
						,externalsyncid
						,additionalinfo
						,website
						,officelocation
						,idcompany
						,IdAppUserConsultant
						)
					VALUES (
						@IdContactGroup
						,@IdParentContact
						,Isnull(@IdAgent, '')
						,@IdAccount
						,@IdAccountGroup
						,Isnull(@Name, '')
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
						@DateModified
						,Isnull(@Consultant, '')
						,@SubscribedToEmails
						,@Title
						,@Birthday
						,@Anniversary
						,@IdPurchaseType
						,@PurchaseDate
						,@ExternalSyncId
						,@AdditionalInfo
						,@Website
						,@OfficeLocation
						,@IdCompany
						,@IdAppUserConsultant
						)

					SET @IdContact = Scope_identity()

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
						SELECT @RelationName = NAME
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
						INSERT INTO contactpreference (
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
							,idleadstatus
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
							,ISNULL(@IdLeadStatus, 10)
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
							,idleadstatus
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
							ISNULL(@IdLeadStatus, 10)
							,
							-- IdLeadStatus - int 
							@IdLeadType
							,-- IdLeadType - int 
							@LeadFlag
							,@Referral
							)

						-- LeadFlag - varchar(max) 
						SET @IdLead = Scope_identity()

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

					SET @EventName = @Name + ' Birthday'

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

					SET @EventName = @Name + ' Anniversary'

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
								THEN @Name + ' Home Purchase Date for "Home" purchase type'
							WHEN @IdPurchaseType = 2
								THEN @Name + ' Lease/Rent Date for "Lease/Rent" purchase type'
							ELSE @Name + 'Purchase Date'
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
					SET @Message = 'No Matching Contact for update : ' + @Name + ' / ' + @EmailCheck
				ELSE IF @UnSubscribed = 1
					SET @Message = 'The Contact email is already unsubscribed : ' + @EmailCheck
				ELSE
				BEGIN
					SET @Message = 'Duplicated Contact : ' + @Name + ' / ' + @EmailCheck
					SET @IsDuplicate = 1
				END
			END
		END

		--------------------------------------------------- 
		-- Return Results 
		--------------------------------------------------- 
		IF @ShowResult = 'Y'
		BEGIN
			SELECT Isnull(@IdContact, - 1) AS IdContact
				,Isnull(@IdLead, - 1) AS IdLead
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

GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContact] @IdContact INT
	,@SubscribedToEmails BIT = NULL
	,@IdContactGroup INT = NULL
	,@Name NVARCHAR(100) = NULL
	,@ExtraInfo VARCHAR(MAX) = NULL
	,@ContactTags ContactTagTVP READONLY
	,@Active BIT = 1
	,@ExternalSyncId VARCHAR(500) = NULL
	,@IdAgent VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@ContactType VARCHAR(100) = NULL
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
	,@IdLeadStatus INT = 10
	,@IdLeadType INT = 10
	,@LeadFlag VARCHAR(MAX) = NULL
	,@ContactLocations ContactLocationTVP READONLY
	,@ContactAreas ContactAreaTVP READONLY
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
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRANSACTION UpdateContact;

	BEGIN TRY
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
			,@IdAppUser INT = NULL
			,@DisassociateRestrictedGroupAccess BIT = 0
			,@DisassociateRestrictedTag BIT = 0
			,@CurrentContactGroupRestriction BIT
			,@CurrentContactGroup INT

		SELECT @Idlead = IdLead
		FROM dbo.Lead WITH (NOLOCK)
		WHERE IdContact = @IdContact

		SELECT @ExistingExtraInfo = Extrainfo
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact

		SELECT @IdAccount = IdAccount
			,@IdAccountGroup = IdAccountGroup
			,@IdUser = CASE 
				WHEN RecordType = 2
					THEN IdRecord
				ELSE NULL
				END
			,@IdAppUser = IdAppUser
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE AuthenticationToken = @AuthenticationToken

		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
		SET @DisassociateRestrictedGroupAccess = dbo.udf_IsUserAuthorized(@IdAppUser, 'disassociate-restricted-contact-group')
		SET @DisassociateRestrictedTag = dbo.udf_IsUserAuthorized(@IdAppUser, 'disassociate-restricted-tag')

		SELECT @CurrentContactGroupRestriction = ISNULL(IsRestricted, 0)
			,@CurrentContactGroup = a.IdContactGroup
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN ContactGroup b WITH (NOLOCK) ON a.IdContactGroup = b.IdContactGroup
		WHERE a.IdContact = @IdContact

		IF @DisassociateRestrictedGroupAccess = 0
			AND @CurrentContactGroupRestriction = 1
			SET @IdContactGroup = @CurrentContactGroup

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
					idlead = @Idlead
					OR IdContact = @IdContact
					)
				AND Title LIKE '%Birthday%'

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

			SET @EventName = ISNULL(@Name, '') + ' Birthday'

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

		IF @Anniversary IS NOT NULL
		BEGIN
			UPDATE CalendarEvent
			SET IdEventStatus = - 10
			WHERE (
					idlead = @Idlead
					OR IdContact = @IdContact
					)
				AND Title LIKE '%Anniversary%'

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

			SET @EventName = ISNULL(@Name, '') + ' Anniversary'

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

		IF @PurchaseDate IS NOT NULL
		BEGIN
			UPDATE CalendarEvent
			SET IdEventStatus = - 10
			WHERE (
					idlead = @Idlead
					OR IdContact = @IdContact
					)
				AND Title LIKE '%purchase%'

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
						THEN ISNULL(@Name, '') + ' Home Purchase Date for "Home" purchase type'
					WHEN @IdPurchaseType = 2
						THEN ISNULL(@Name, '') + ' Lease/Rent Date for "Lease/Rent" purchase type'
					ELSE @Name + 'Purchase Date'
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

		SELECT @MinId = MIN(IdNo)
			,@MaxId = MAX(IdNo)
		FROM #Tag
		WHERE TagAction = 'add'

		--------------------------------------
		-- Update Contact
		--------------------------------------
		UPDATE dbo.Contact
		SET IdContactGroup = ISNULL(@IdContactGroup, IdContactGroup)
			,NAME = COALESCE(@Name, NAME, '')
			,SubscribedToEmails = ISNULL(@SubscribedToEmails, SubscribedToEmails)
			,ExtraInfo = ISNULL(@ExtraInfo, ExtraInfo)
			,Active = ISNULL(@Active, Active)
			,DateModified = @DateModified
			,ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
			,IdAgent = ISNULL(@IdAgent, IdAgent)
			,Consultant = ISNULL(@Consultant, Consultant)
			,Title = ISNULL(@Title, Title)
			,Birthday = ISNULL(@Birthday, Birthday)
			,Anniversary = ISNULL(@Anniversary, Anniversary)
			,IdCompany = @IdCompany
			,IdPurchaseType = ISNULL(@IdPurchaseType, IdPurchaseType)
			,PurchaseDate = ISNULL(@PurchaseDate, PurchaseDate)
			,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
			,Website = ISNULL(@Website, Website)
			,OfficeLocation = ISNULL(@OfficeLocation, OfficeLocation)
			,IdAppUserConsultant = ISNULL(@IdAppUserConsultant, IdAppUserConsultant)
		WHERE IdContact = @IdContact
			AND (
				IdAgent = ISNULL(@IdUser, IdAgent)
				OR IdAgent IN (
					SELECT IdAgent
					FROM #Cache_AgentTeamIdAgents
					)
				)
			AND (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND IdAccountGroup = @IdAccountGroup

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
		DECLARE @RelationName VARCHAR(32)
			,@IdContactRelationshipType INT
			,@RelationBirthday DATE = NULL
			,@RelationNotes VARCHAR(Max) = NULL
			,@RelationMin INT
			,@RelationMax INT
			,@Action VARCHAR(30)

		SELECT @RelationMin = Min(IdContactFamilyMember)
			,@RelationMax = Max(IdContactFamilyMember)
		FROM @ContactFamilyMembers

		WHILE @RelationMin <= @RelationMax
		BEGIN
			SELECT @RelationName = NAME
				,@IdContactRelationshipType = IdContactRelationshipType
				,@RelationBirthday = Birthday
				,@RelationNotes = Notes
				,@Action = [Action]
			FROM @ContactFamilyMembers
			WHERE IdContactFamilyMember = @RelationMin

			IF @Action = 'add'
				EXEC [usp_AddcontactFamilyMember] @IdContact = @IdContact
					,@Name = @RelationName
					,@IdContactRelationshipType = @IdContactRelationshipType
					,@Birthday = @RelationBirthday
					,@Notes = @RelationNotes
			ELSE IF @Action = 'delete'
				EXEC [usp_RemoveContactFamilyMember] @IdContactFamilyMember = @RelationMin
			ELSE IF @Action = 'update'
				EXEC [usp_UpdateContactFamilyMember] @IdContactFamilyMember = @RelationMin
					,@Name = @RelationName
					,@IdContactRelationshipType = @IdContactRelationshipType
					,@Birthday = @RelationBirthday
					,@Notes = @RelationNotes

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
			AND EXISTS (
				SELECT 1
				FROM Contact_ContactTypes WITH (NOLOCK)
				WHERE IdContactType IN (
						SELECT IdContactType
						FROM ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					AND ISNULL(LeadType, '') <> ''
				)
		BEGIN
			INSERT INTO dbo.lead (
				idwebsite
				,idcontact
				,iduser
				,idleadstatus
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
				ISNULL(@IdLeadStatus, 10)
				,
				-- IdLeadStatus - int 
				ISNULL(@IdLeadType, 10)
				,-- IdLeadType - int 
				@LeadFlag
				,@Referral
				)
		END

		IF NOT EXISTS (
				SELECT 1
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

		---contact Area
		DELETE
		FROM ContactArea
		WHERE Idcontact = @Idcontact
			AND IdContactArea IN (
				SELECT IdContactArea
				FROM @ContactAreas
				WHERE Action = 'delete'
				)

		INSERT INTO ContactArea (
			IdContact
			,NAME
			,Region
			)
		SELECT @IdContact
			,NAME
			,Region
		FROM @ContactAreas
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
				,IdLeadStatus = ISNULL(@IdLeadStatus, IdLeadStatus)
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
				,idleadstatus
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
				,ISNULL(@IdLeadStatus, 10)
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

		---Contact Company
		IF ISNULL(@IdCompany, '') <> ''
		BEGIN
			UPDATE ContactCompanies
			SET NAME = @CompanyName
				,EmployeeCount = @CompanyEmployeeCount
			WHERE IdCompany = @IdCompany
		END

		IF ISNULL(@CompanyName, '') <> ''
			AND ISNULL(@IdCompany, '') = ''
		BEGIN
			INSERT INTO ContactCompanies (
				IdWebsite
				,NAME
				,EmployeeCount
				)
			SELECT @IdWebsite
				,@CompanyName
				,@CompanyEmployeeCount

			SET @IdCompany = SCOPE_IDENTITY()

			UPDATE Contact
			SET IdCompany = @IdCompany
			WHERE Idcontact = @Idcontact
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

		DECLARE @CurrentStatus AS INT
			,@CompanyLeadFlag VARCHAR(100)

		SELECT @CurrentStatus = IdLeadStatus
			,@CompanyLeadFlag = ISNULL(LeadFlag, '')
		FROM dbo.Lead
		WHERE IdLead = @IdLead

		UPDATE dbo.Lead
		SET IdLeadStatus = @IdLeadStatus
			,IdLeadType = @IdLeadType
			,LeadFlag = ISNULL(@LeadFlag, LeadFlag)
			,Referral = ISNULL(@Referral, Referral)
			,DateLastActive = Getdate()
		WHERE IdLead = @IdLead

		IF @IdAccountGroup = 10
			AND @IdAccount = 1145
			AND @CurrentStatus <> ISNULL(@IdLeadStatus, 0)
			AND @IdLeadStatus IN (
				50
				,700
				)
		BEGIN
			EXEC usp_CRM_DamianosSIR_LeadStatus_Notification @IdContact
				,@IdLeadStatus
		END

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

		IF @CurrentStatus <> @IdLeadStatus
		BEGIN
			DECLARE @LeadStatusName NVARCHAR(100)
				,@IdCampaign INT

			SELECT @LeadStatusName = NAME
			FROM dbo.LeadStatus
			WHERE IdLeadStatus = @IdLeadStatus

			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 40
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = @LeadStatusName
				,@IdContact = @IdContact
		END

		----Kuper Automated Lead Assignment KUPER-409
		IF @IdAccountGroup = 10
			AND @IdAccount = 874
			IF ISNULL(@IdAgent, '') <> ''
				AND @IdLeadStatus = 50
				AND @CompanyLeadFlag = 'Company Lead'
			BEGIN
				EXEC usp_CRM_ReassignLead @IdLead = @IdLead
					,@IdAgent = ''
					,@Comments = 'Automated Lead Reassignment - Marked as Cold by Agent'
			END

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
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContact
	TO [crm]