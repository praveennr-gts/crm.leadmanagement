SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactById] @IdContact INT
	,@IdAppUserContext INT = NULL
	,@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
	,@IncludeCustomerInfo BIT = 0
	,@IsAdminMode BIT = 0
AS
BEGIN
	--08/21/15: Adjust DateCreated with UTC offset for display
	------------------------------------------------------------------
	-- Temporary Variables
	------------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@VerificationCode VARCHAR(4000)
		,@LatestNotifiedAgent VARCHAR(50)
		,@RoutingAgents VARCHAR(4000)
		,@Idlead INT = NULL
		,@RoutingMode INT
		,@AuthenticationToken VARCHAR(500) = NULL
		,@ChildRole VARCHAR(255) = NULL
		,@IsShared BIT = 0
		,@IdWebsite_Status INT = 0
		,@AccountHierarchy NVARCHAR(255)
		,@CompanyLeadFlag INT = NULL
		,@IsDefault BIT = 1
		,@IdAppUser INT

	SELECT @Idlead = IdLead
	FROM Lead a WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdAgent = IdAgent
	FROM Contact a WITH (NOLOCK)
	WHERE IdContact = @IdContact

	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------
	IF (@IsAdminMode = 0)
	BEGIN
		SELECT @IdAccount = A.IdAccount
			,@IdAccountGroup = A.IdAccountGroup
			,@AuthenticationToken = A.AuthenticationToken
			,@IdAgent = CASE 
				WHEN A.RecordType = 2
					THEN A.IdAgent
				ELSE NULL
				END
			,@AccountHierarchy = A.AccountHierarchy
			,@IdAppUser = A.IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
		WHERE A.IdAppUserContext = @IdAppUserContext

		SELECT @CompanyLeadFlag = AC.IdAppUserContext
		FROM AppUser_Contexts AC WITH (NOLOCK)
		INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN ROLES R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			AND R.IdWebsite = 526
			AND R.RoleName IN (
				'City Realty Manager'
				,'City Realty Consultant'
				,'Clearing Center Manager'
				,'Clearing Center Consultant'
				)
		WHERE AC.IdAppUserContext = @IdAppUserContext
	END
	ELSE
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@AccountHierarchy = AccountHierarchy
		FROM Contact
		WHERE IdContact = @IdContact
	END

	SELECT @IdWebsite = IdWebsite
		,@ClientIdWebsite = ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite_Status = @IdWebsite

	IF (
			(@IsAdminMode = 0)
			AND EXISTS (
				SELECT 1
				FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
				INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
				WHERE a.IdAgent = @IdAgent
					AND a.IsTeamLeader = 'Y'
					AND b.IdAccountGroup = @IdAccountGroup
				)
			)
		SET @IdAgent = NULL

	IF (
			@IsAdminMode = 0
			AND @AllowAgentAccessBrokerContacts = 'Y'
			)
	BEGIN
		SET @IdAgent = NULL
	END

	SELECT IdAgent
	INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation WITH (NOLOCK)
	WHERE IdTeam IN (
			SELECT a.IdTeam
			FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
			INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
			WHERE a.IdAgent = @IdAgent
				AND a.IsTeamLeader = 'Y'
				AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
			)

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	-------------------------------------------------------------------------------------------------------------------------
	-- Lead Routing Details
	-------------------------------------------------------------------------------------------------------------------------
	IF (@IsAdminMode = 0)
	BEGIN
		SELECT @RoutingMode = RoutingMode
		FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SELECT @LatestNotifiedAgent = LatestNotifiedAgent
			,@VerificationCode = VerificationCode
		FROM dbo.Process_LeadRouting WITH (NOLOCK)
		WHERE IdLead = @IdLead

		IF @RoutingMode = 1
		BEGIN
			SELECT @RoutingAgents = STUFF((
						SELECT ',' + b.IdAgent
						FROM dbo.Team a WITH (NOLOCK)
						INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
						INNER JOIN dbo.AppUser c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
							AND a.IdAccount = c.IdAccount
							AND b.IdAgent = c.IdRecord
						WHERE a.IdTeam = @LatestNotifiedAgent
							AND c.RecordType = 2
							AND ISNULL(c.LeadRoutingEnabled, 'Y') = 'Y'
						FOR XML PATH('')
						), 1, 1, '')
		END
		ELSE
		BEGIN
			SELECT @RoutingAgents = IdRecord
			FROM dbo.AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdRecord = @LatestNotifiedAgent
				AND RecordType = 2
				AND ISNULL(LeadRoutingEnabled, 'Y') = 'Y'
		END
	END

	SELECT @ChildRole = CASE 
			WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-manager-behavior') = 1
				THEN 'Clearing Center Consultant'
			WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-manager-behavior') = 1
				THEN 'City Realty Consultant'
			END

	IF EXISTS (
			SELECT 1
			FROM ContactTag a WITH (NOLOCK)
			INNER JOIN Configuration_Tags b WITH (NOLOCK) ON a.IdTag = b.IdTag
				AND b.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdAccount = @IdAccount
					OR b.IdAccount = 0
					OR b.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
			WHERE a.IdContact = @IdContact
				AND a.Active = 1
				AND b.IsCompanySendOnly = 1
			)
		SET @IsShared = 1

	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_Website_LeadTypes WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
			SET @IsDefault = 0

		SELECT TOP 1 IdContact = a.IdContact
			,IdParentContact = a.IdParentContact
			,ParentContactName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
			,IdAgent = a.IdAgent
			,IdAccount = a.IdAccount
			,IdAccountGroup = a.IdAccountGroup
			,AccountHierarchy = a.AccountHierarchy
			,AgentName = ISNULL(cag.AgentNameFirst, '') + ' ' + ISNULL(cag.AgentNameLast, '')
			,FirstName = ISNULL(a.FirstName, '')
			,LastName = ISNULL(a.LastName, '')
			,ContactFirstName = ISNULL(a.FirstName, '')
			,Email = cee.Email
			,Phone = cp.Phone
			,ExtraInfo = a.ExtraInfo
			,Tag = ce1.tag
			,DateCreated = a.DateCreated
			,DateModified = a.DateModified
			,Active = a.Active
			,IdLead = COALESCE(d.IdLead, e.IdLead, - 1)
			,IdContactStatus = a.IdContactStatus
			,SubscribedToEmails = a.SubscribedToEmails
			,(
				SELECT STUFF(',' + (
							CASE 
								WHEN ISNULL(IdAgent, '') <> ''
									THEN CAST(IdAgent AS VARCHAR)
								ELSE 'from-company'
								END
							), 1, 1, '')
				FROM Configuration_UnsubscribedEmails
				WHERE IdWebsite = @IdWebsite
					AND Email = cee.Email
				FOR XML PATH('')
				) AS UnsubscribedFrom
			,a.Title
			,a.Birthday
			,a.Anniversary
			,cpt.IdPurchaseType
			,cpt.NAME AS PurchaseName
			,a.PurchaseDate
			,Address1 = ca.Address1
			,Address2 = ca.Address2
			,City = ca.City
			,STATE = ca.STATE
			,Zip = ca.Zip
			,Country = ca.Country
			,a.Consultant
			,a.AdditionalInfo
			,a.Website
			,a.OfficeLocation
			,IdWebsite = d.IdWebsite
			,LastActive = d.DateLastActive
			,ContactListingsCount = CASE 
				WHEN (@IsAdminMode = 0)
					THEN dbo.udf_CRM_GetContactListingsCount(d.IdLead)
				ELSE 0
				END
			,SavedListingsCount = CASE 
				WHEN (@IsAdminMode = 0)
					THEN dbo.udf_CRM_SavedEntryCount(d.IdUser, @IdWebsite, 'Listing', NULL)
				ELSE 0
				END
			,SavedSearchesCount = CASE 
				WHEN (@IsAdminMode = 0)
					THEN dbo.udf_CRM_SavedEntryCount(d.IdUser, @IdWebsite, 'Search', NULL)
				ELSE 0
				END
			,IdUser = d.IdUser
			,IdContactStatus = a.IdContactStatus
			,IdLeadType = d.IdLeadType
			,LeadRoutingVerificationCode = ISNULL(CASE 
					WHEN @IdAgent IS NULL
						THEN NULL
					ELSE p.VerificationCode
					END, '')
			,Flag = d.LeadFlag
			,LeadRoutingVertificationCode = @VerificationCode
			,Referral = d.Referral
			,LeadTypeName = ltt.NAME
			,a.IdAppUserConsultant
			,d.DateAssigned
			,a.IsAssignedThroughRouting
			,a.Unengaged
		FROM dbo.Contact a WITH (NOLOCK)
		LEFT JOIN dbo.Contact c WITH (NOLOCK) ON a.IdParentContact = c.IdContact
		LEFT JOIN dbo.Lead d WITH (NOLOCK) ON a.IdContact = d.IdContact
		LEFT JOIN dbo.Process_LeadRouting p WITH (NOLOCK) ON @IsAdminMode = 0
			AND d.IdLead = p.IdLead
		LEFT JOIN dbo.Lead e WITH (NOLOCK) ON c.IdContact = e.IdContact
		LEFT JOIN ContactPurchaseType cpt WITH (NOLOCK) ON a.IdPurchaseType = cpt.IdPurchaseType
		LEFT JOIN ContactEmails cee WITH (NOLOCK) ON a.IdContact = cee.Idcontact
			AND cee.[Primary] = 1
		INNER JOIN [vw_ContactDetails] ce1 ON a.IdContact = ce1.IdContact
		LEFT JOIN ContactPhones cp WITH (NOLOCK) ON @IsAdminMode = 0
			AND a.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		LEFT JOIN (
			SELECT Idcontact
				,Address1
				,Address2
				,City
				,STATE
				,Zip
				,Country
				,ROW_NUMBER() OVER (
					PARTITION BY IdContact ORDER BY IdContactAddress
					) AS RowNo
			FROM ContactAddresses WITH (NOLOCK)
			) ca ON @IsAdminMode = 0
			AND a.IdContact = ca.IdContact
			AND RowNo = 1
		LEFT JOIN dbo.Configuration_UnsubscribedEmails CU WITH (NOLOCK) ON cee.Email = CU.Email
			AND CU.IdWebsite = @IdWebsite
			AND (
				ISNULL(@IdAgent, '') = CU.IdAgent
				OR CU.IdAgent = ''
				)
		LEFT JOIN dbo.Configuration_Website_LeadTypes ltt WITH (NOLOCK) ON @IsAdminMode = 0
			AND d.IdLeadType = ltt.IdLeadType
			AND ltt.IdWebsite = CASE 
				WHEN @IsDefault = 0 AND EXISTS(SELECT 1 FROM Configuration_Website_LeadTypes WHERE IdLeadType = d.IdLeadType AND IdWebsite = @IdWebsite)
					THEN @IdWebsite
				ELSE 0
				END
		LEFT JOIN Cache_Agent cag WITH (NOLOCK) ON a.IdAgent = cag.IdAgent
			AND (
				(cag.IdWebsite = @IdWebsite)
				OR (cag.AccountHierarchy LIKE @AccountHierarchy + '%')
				)
		LEFT JOIN ContactSecondaryOwners CSO WITH (NOLOCK) ON a.IdContact = CSO.IdContact
			AND CSO.IdAppUser = @IdAppUser
		LEFT JOIN Contact_Users cou WITH (NOLOCK) ON a.IdContact = cou.IdContact
			AND cou.SharedIdAppUser = @IdAppUser
		WHERE a.IdContact = @IdContact
			AND a.IdAccountGroup = @IdAccountGroup
			AND (
				@IsAdminMode = 1
				OR @ChildRole IS NOT NULL
				OR (
					(
						a.IdAccount = @IdAccount
						OR @IdAccount = 0
						OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
						OR cou.IdContact IS NOT NULL
						)
					AND a.IdAccountGroup = @IdAccountGroup
					AND (
						a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
						OR a.IdContactStatus >= 1000
						OR c.IdContactStatus >= 1000
						OR (
							LEN(@RoutingAgents) > 0
							AND ',' + @RoutingAgents + ',' LIKE '%,' + @IdAgent + ',%'
							)
						OR a.IdAgent IN (
							SELECT IdAgent
							FROM #Cache_AgentTeamIdAgents
							)
						OR @IsShared = 1
						OR a.IdAppUserConsultant = @IdAppUser
						OR CSO.IdContact IS NOT NULL
						OR cou.IdContact IS NOT NULL
						)
					AND a.Active = 1
					)
				)
			AND 1 = (
				CASE 
					WHEN @CompanyLeadFlag IS NOT NULL
						AND d.IdLead IS NOT NULL
						AND ISNULL(d.LeadFlag, '') <> 'Company Lead'
						THEN 0
					ELSE 1
					END
				)
	END

	EXEC [usp_GetContactTypesByIdContact] @IdContact

	EXEC [usp_GetContactPhonesByIdContact] @IdContact

	EXEC [usp_GetContactEmailsByIdContact] @IdContact

	EXEC [usp_GetContactAddressByIdContact] @IdContact

	EXEC usp_GetContactListingsByIdContact @IdContact

	EXEC usp_GetContactFamilyMembersByIdContact @IdContact

	SELECT cc.IdCompany
		,cc.NAME
		,cc.EmployeeCount
	FROM ContactCompanies cc WITH (NOLOCK)
	INNER JOIN Contact a ON a.IdCompany = cc.IdCompany
	WHERE a.IdContact = @IdContact
	ORDER BY cc.NAME

	SELECT IdContactLocation
		,NAME
		,IdRegion
	FROM ContactLocation WITH (NOLOCK)
	WHERE Idcontact = @IdContact
	ORDER BY NAME

	SELECT a.IdPropertyType
		,b.NAME
	FROM ContactPropertyType a WITH (NOLOCK)
	INNER JOIN Configuration_PropertyType b WITH (NOLOCK) ON a.IdPropertyType = b.IdPropertyType
	WHERE Idcontact = @IdContact
	ORDER BY b.NAME

	SELECT a.IdLifeStyle
		,b.NAME
	FROM ContactLifeStyle a WITH (NOLOCK)
	INNER JOIN Configuration_LifeStyle b WITH (NOLOCK) ON a.IdLifeStyle = b.IdLifeStyle
	WHERE Idcontact = @IdContact
	ORDER BY b.NAME

	SELECT a.IdChannel
		,b.NAME
	FROM ContactChannel a WITH (NOLOCK)
	INNER JOIN Configuration_Channel b WITH (NOLOCK) ON a.IdChannel = b.IdChannel
	WHERE Idcontact = @IdContact
	ORDER BY b.NAME

	SELECT a.IdClientCustomerType
		,b.NAME
	FROM ContactClientCustomerType a WITH (NOLOCK)
	INNER JOIN Configuration_ClientCustomerType b WITH (NOLOCK) ON a.IdClientCustomerType = b.IdClientCustomerType
	WHERE Idcontact = @IdContact
	ORDER BY b.NAME

	SELECT a.IdPropertyDescriptionType
		,b.NAME
	FROM ContactPropertyDescriptionType a WITH (NOLOCK)
	INNER JOIN Configuration_PropertyDescriptionType b WITH (NOLOCK) ON a.IdPropertyDescriptionType = b.IdPropertyDescriptionType
	WHERE Idcontact = @IdContact
	ORDER BY b.NAME

	SELECT Bedrooms
		,Bathrooms
		,MinPriceResidential
		,MaxPriceResidential
		,MinSqFtResidential
		,MaxSqFtResidential
		,LotAcreage
		,IsDoormanRequired
		,PetsAllowed
		,IsPrimaryResidence
		,IsIncomeProperty
		,IsCurrentlyRenting
		,MinCeilingHeight
		,MaxCeilingHeight
		,HasLoadingDock
		,MinPercentageOfOffice
		,MaxPercentageOfOffice
		,MinCapRate
		,MaxCapRate
		,MinPriceCommercial
		,MaxPriceCommercial
		,MinSqFtCommercial
		,MaxSqFtCommercial
		,ResidentialBudget
		,CommercialBudget
		,IdPropertyPurpose
		,IdLevelOfInterest
		,dbo.[udf_CRM_GetContactBuyersRank](IdContact, NULL) AS 'Rank'
	FROM BuyerPreference

	SELECT IdLevelOfInterest
	FROM LandlordPreference
	WHERE IdContact = @IdContact

	SELECT IdLevelOfInterest
	FROM RenterPreference
	WHERE IdContact = @IdContact

	SELECT IdLevelOfInterest
	FROM SellerPreference
	WHERE IdContact = @IdContact

	SELECT Budget
	FROM RenterPreference
	WHERE IdContact = @IdContact

	SELECT IdListingPreference AS LandlordPreference_IdListingPreference
		,IdListing AS LandlordPreference_IdListing
		,Address1 AS LandlordPreference_Address1
		,Address2 AS LandlordPreference_Address2
		,Country AS LandlordPreference_Country
		,[State] AS LandlordPreference_State
		,City AS LandlordPreference_City
		,Zip AS LandlordPreference_Zip
		,Bedrooms AS LandlordPreference_Bedrooms
		,Bathrooms AS LandlordPreference_Bathrooms
		,MinPrice AS LandlordPreference_MinPrice
		,MaxPrice AS LandlordPreference_MaxPrice
		,CASE 
			WHEN ISNULL(IdListing, '') <> ''
				THEN 1
			ELSE 0
			END AS LandlordPreference_Active
	FROM LandlordListingPreference WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY Address1

	SELECT IdListingPreference AS SellerPreference_IdListingPreference
		,IdListing AS SellerPreference_IdListing
		,Address1 AS SellerPreference_Address1
		,Address2 AS SellerPreference_Address2
		,Country AS SellerPreference_Country
		,[State] AS SellerPreference_State
		,City AS SellerPreference_City
		,Zip AS SellerPreference_Zip
		,Bedrooms AS SellerPreference_Bedrooms
		,Bathrooms AS SellerPreference_Bathrooms
		,MinPrice AS SellerPreference_MinPrice
		,MaxPrice AS SellerPreference_MaxPrice
		,CASE 
			WHEN ISNULL(IdListing, '') <> ''
				THEN 1
			ELSE 0
			END AS SellerPreference_Active
	FROM SellerListingPreference WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY Address1

	SELECT IdListingPreference AS RenterPreference_IdListingPreference
		,IdListing AS RenterPreference_IdListing
		,Address1 AS RenterPreference_Address1
		,Address2 AS RenterPreference_Address2
		,Country AS RenterPreference_Country
		,[State] AS RenterPreference_State
		,City AS RenterPreference_City
		,Zip AS RenterPreference_Zip
		,Bedrooms AS RenterPreference_Bedrooms
		,Bathrooms AS RenterPreference_Bathrooms
		,MinPrice AS RenterPreference_MinPrice
		,MaxPrice AS RenterPreference_MaxPrice
		,CASE 
			WHEN ISNULL(IdListing, '') <> ''
				THEN 1
			ELSE 0
			END AS RenterPreference_Active
	FROM RenterListingPreference WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY Address1

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetContactListings @IdLead

	IF (@IsAdminMode = 0)
		EXEC [usp_CRM_GetContactByParentContactId] @IdContact

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetSavedListings @IdLead
			,@IdWebsite

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetSavedSearches @IdLead
			,@IdWebsite

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetContactCalendarEvents @IdContact
			,@IdAppUserContext

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetCampaignByIdLead @IdLead
			,10
			,@IdAppUserContext

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetCampaignByIdLead @IdLead
			,50
			,@IdAppUserContext

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetLeadActivities @IdLead

	SELECT b.IdTag AS IdTag
		,b.NAME AS NAME
		,b.IsPredefined AS IsPredefined
		,ISNULL(b.IsRestricted, 0) AS IsRestricted
		,b.[Key] AS 'Key'
	FROM ContactTag a WITH (NOLOCK)
	INNER JOIN Configuration_Tags b WITH (NOLOCK) ON a.IdTag = b.IdTag
		AND b.IdAccountGroup = @IdAccountGroup
		AND (
			b.IdAccount = @IdAccount
			OR b.IdAccount = 0
			OR b.AccountHierarchy LIKE @AccountHierarchy + '%'
			OR @AccountHierarchy LIKE b.AccountHierarchy + '%'
			)
	WHERE a.IdContact = @IdContact
		AND a.Active = 1
	ORDER BY b.NAME

	SELECT IdAppUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,AccountHierarchy
		,AssignmentType
		,DateAssigned
	FROM ContactSecondaryOwners WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY AssignmentType

	IF (
			@IsAdminMode = 0
			AND @IncludeCustomerInfo = 1
			)
	BEGIN
		EXEC usp_GTS_GetCustomerLaunchStatus @IdLead

		EXEC [usp_File_GetProtectedFiles] @AuthenticationToken
			,2
			,@Idlead
	END

	DECLARE @ExternalSync AS TABLE (
		ExchangeOffice365 VARCHAR(200)
		,Google VARCHAR(200)
		,ExchangeServer VARCHAR(200)
		,[ReSource] VARCHAR(200)
		)

	INSERT INTO @ExternalSync
	SELECT [1] AS ExchangeOffice365
		,[2] AS Google
		,[3] AS ExchangeServer
		,[4] AS [ReSource]
	FROM (
		SELECT ExternalSyncId
			,SyncProviderType
		FROM contact_externalsync
		WHERE IdContact = @IdContact
		) d
	PIVOT(MAX(ExternalSyncId) FOR SyncProviderType IN (
				[1]
				,[2]
				,[3]
				,[4]
				)) PIV

	------ To Satisfy Code side. Code side except a row to be returned
	IF (
			NOT EXISTS (
				SELECT *
				FROM @ExternalSync
				)
			)
	BEGIN
		INSERT INTO @ExternalSync
		SELECT ''
			,''
			,''
			,''
	END

	SELECT *
	FROM @ExternalSync
	ORDER BY [ReSource] DESC

	SELECT SharedIdAppUser AS Value
	FROM Contact_Users
	WHERE IdContact = @IdContact
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactById
	TO [crm]