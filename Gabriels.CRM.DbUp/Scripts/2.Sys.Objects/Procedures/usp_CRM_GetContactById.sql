SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactById] @IdContact INT
	,@IdAppUser INT = NULL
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
		,@VerificationCode VARCHAR(4000)
		,@LatestNotifiedAgent VARCHAR(50)
		,@RoutingAgents VARCHAR(4000)
		,@Idlead INT = NULL
		,@RoutingMode INT
		,@AuthenticationToken VARCHAR(500) = NULL

	SELECT @Idlead = IdLead
	FROM Lead WITH (NOLOCK)
	WHERE IdContact = @IdContact

	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------
	IF (@IsAdminMode = 0)
	BEGIN
		SELECT @IdAccount = IdAccount
			,@IdAccountGroup = IdAccountGroup
			,@IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdRecord
				ELSE NULL
				END
			,@AuthenticationToken = AuthenticationToken
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM Contact
		WHERE IdContact = @IdContact
			--	SELECT TOP 1 @AuthenticationToken = AuthenticationToken
			--	FROM AppUser 
			--	WHERE IdAccountGroup = @IdAccountGroup AND dbo.[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount
			--		AND RecordType = 3 AND Active='Y'
			--	IF(@AuthenticationToken IS NULL)
			--	BEGIN 
			--		SELECT TOP 1 @AuthenticationToken = AuthenticationToken
			--		FROM AppUser 
			--		WHERE IdAccountGroup = @IdAccountGroup
			--			AND RecordType = 3 AND Active='Y'
			--	END
	END

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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

	DECLARE @IdAppUsers IntTVP

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts AC WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			WHERE R.IdWebsite = @IdWebsite
				AND R.RoleName = 'City Realty Manager'
			)
		INSERT INTO @IdAppUsers
		SELECT AC.IdAppUser
		FROM AppUser_Contexts AC WITH (NOLOCK)
		INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
		WHERE R.IdWebsite = @IdWebsite
			AND R.RoleName = 'City Realty Consultant'
			AND AC.IdAccount = @IdAccount
			AND AC.IdAccountGroup = @IdAccountGroup

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts AC WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			WHERE R.IdWebsite = @IdWebsite
				AND R.RoleName = 'Clearing Center Manager'
			)
		INSERT INTO @IdAppUsers
		SELECT AC.IdAppUser
		FROM AppUser_Contexts AC WITH (NOLOCK)
		INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
		WHERE R.IdWebsite = @IdWebsite
			AND R.RoleName = 'Clearing Center Consultant'
			AND AC.IdAccount = @IdAccount
			AND AC.IdAccountGroup = @IdAccountGroup

	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT IdContact = a.IdContact
			,IdContactGroup = a.IdContactGroup
			,ContactGroupName = b.NAME
			,b.[Key] AS 'ContactGroupKey'
			,IsContactGroupRestricted = b.IsRestricted
			,IdParentContact = a.IdParentContact
			,ParentContactName = ISNULL(c.NAME, '')
			,IdAccount = a.IdAccount
			,IdAccountGroup = a.IdAccountGroup
			,IdAgent = a.IdAgent
			,AgentName = cag.AgentNameFirst + ' ' + cag.AgentNameLast
			,NAME = a.NAME
			,Email = cee.Email
			,Phone = cp.Phone
			,ExtraInfo = a.ExtraInfo
			,Tag = ce1.tag
			,DateCreated = a.DateCreated
			,Active = a.Active
			,IdLead = COALESCE(d.IdLead, e.IdLead, - 1)
			,IdLeadStatus = d.IdLeadStatus
			,SubscribedToEmails = CASE 
				WHEN (
						cee.Email = CU.Email
						AND (
							CU.IdAgent = ISNULL(@IdAgent, '')
							OR CU.IdAgent = ''
							)
						)
					THEN 0
				ELSE a.SubscribedToEmails
				END
			,(
				SELECT (
						CASE 
							WHEN ISNULL(IdAgent, '') <> ''
								THEN CAST(IdAgent AS VARCHAR)
							ELSE 'from-company'
							END
						) + ','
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
					THEN dbo.udf_CRM_SavedEntryCount(d.IdUser, d.IdWebsite, 'Listing', NULL)
				ELSE 0
				END
			,SavedSearchesCount = CASE 
				WHEN (@IsAdminMode = 0)
					THEN dbo.udf_CRM_SavedEntryCount(d.IdUser, d.IdWebsite, 'Search', NULL)
				ELSE 0
				END
			,IdUser = d.IdUser
			,IdLeadStatus = d.IdLeadStatus
			,LeadStatusName = s.NAME
			,IdLeadType = d.IdLeadType
			,LeadRoutingVerificationCode = ISNULL(CASE 
					WHEN @IdAgent IS NULL
						THEN NULL
					ELSE p.VerificationCode
					END, '')
			,Flag = d.LeadFlag
			,RecommendedLeadToken = ISNULL(r.RecommendedLeadToken, '')
			,LeadRoutingVertificationCode = @VerificationCode
			,Referral = d.Referral
			,LeadTypeName = ltt.NAME
			,a.IdAppUserConsultant
			,d.DateAssigned
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.ContactGroup b WITH (NOLOCK) ON a.IdContactGroup = b.IdContactGroup
		LEFT JOIN dbo.Contact c WITH (NOLOCK) ON a.IdParentContact = c.IdContact
		LEFT JOIN dbo.Lead d WITH (NOLOCK) ON a.IdContact = d.IdContact
		--AND d.IdLeadStatus > 0
		LEFT JOIN dbo.LeadStatus s WITH (NOLOCK) ON d.IdLeadStatus = s.IdLeadStatus
		LEFT JOIN dbo.Process_LeadRouting p WITH (NOLOCK) ON @IsAdminMode = 0
			AND d.IdLead = p.IdLead
		LEFT JOIN dbo.RecommendedLeadTokens r WITH (NOLOCK) ON @IsAdminMode = 0
			AND d.IdLead = r.IdLead
		LEFT JOIN dbo.Lead e WITH (NOLOCK) ON c.IdContact = e.IdContact
		--AND e.IdLeadStatus > 0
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
					PARTITION BY IdContactAddress ORDER BY IdContactAddress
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
		LEFT JOIN dbo.LeadType ltt WITH (NOLOCK) ON @IsAdminMode = 0
			AND d.IdLeadType = ltt.IdLeadType
		LEFT JOIN Cache_Agent cag WITH (NOLOCK) ON a.IdAgent = cag.IdAgent
			AND cag.IdWebsite = @IdWebsite
		LEFT JOIN ContactSecondaryOwners CSO WITH (NOLOCK) ON a.IdContact = CSO.IdContact
			AND (
				CSO.IdAppUser = @IdAppUser
				OR CSO.IdAppUser IN (
					SELECT Value
					FROM @IdAppusers
					)
				)
		WHERE a.IdContact = @IdContact
			AND (
				@IsAdminMode = 1
				OR (
					(
						a.IdAccount = @IdAccount
						OR @IdAccount = 0
						)
					AND a.IdAccountGroup = @IdAccountGroup
					AND (
						a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
						OR d.IdLeadStatus >= 1000
						OR e.IdLeadStatus >= 1000
						OR (
							LEN(@RoutingAgents) > 0
							AND ',' + @RoutingAgents + ',' LIKE '%,' + @IdAgent + ',%'
							)
						OR a.IdAgent IN (
							SELECT IdAgent
							FROM #Cache_AgentTeamIdAgents
							)
						OR b.IsShared = 'Y'
						OR a.IdAppUserConsultant = @IdAppUser
						OR CSO.IdAppUser IS NOT NULL
						)
					AND a.Active = 1
					)
				)
		ORDER BY a.NAME
	END

	EXEC [usp_GetContactTypesByIdContact] @IdContact

	EXEC [usp_GetContactPhonesByIdContact] @IdContact

	EXEC [usp_GetContactEmailsByIdContact] @IdContact

	EXEC [usp_GetContactAddressByIdContact] @IdContact

	EXEC usp_GetContactListingsByIdcontact @IdContact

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
		,Region
	FROM ContactLocation WITH (NOLOCK)
	WHERE Idcontact = @IdContact
	ORDER BY NAME

	SELECT IdContactArea
		,NAME
		,Region
	FROM ContactArea WITH (NOLOCK)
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
		,c.IdLeadStatus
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
		,IdLevelOfInterest
		,s.NAME AS LevelOfInterest
		,ResidentialBudget
		,CommercialBudget
		,dbo.[udf_CRM_GetContactBuyersRank](c.IdContact, NULL) AS 'Rank'
	FROM ContactPreference c WITH (NOLOCK)
	LEFT JOIN dbo.LeadStatus s WITH (NOLOCK) ON c.IdLevelOfInterest = s.IdLeadStatus
	WHERE Idcontact = @IdContact
	ORDER BY LevelOfInterest

	SELECT IdListing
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
	FROM SellerPreference WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY Address1

	SELECT IdListing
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
	FROM RenterPreference WITH (NOLOCK)
	WHERE IdContact = @IdContact
	ORDER BY Address1

	SELECT IdListing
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
	FROM LandlordPreference WITH (NOLOCK)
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
			,@AuthenticationToken

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetCampaignByIdLead @IdLead
			,10
			,@AuthenticationToken

	IF (@IsAdminMode = 0)
		EXEC usp_CRM_GetCampaignByIdLead @IdLead
			,50
			,@AuthenticationToken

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
			)
	WHERE a.IdContact = @IdContact
		AND a.Active = 1
	ORDER BY b.NAME

	SELECT IdAppUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,AssignmentType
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
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactById
	TO [crm]