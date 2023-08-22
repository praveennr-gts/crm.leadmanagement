SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactsWithFilter] @IdAccountGroup INT = NULL
	,-- IdAgent is uniquely identified under each IdAccountGroup
	@IdAgent NVARCHAR(50) = NULL
	,@IdAccount INT = NULL
	,@IdContacts VARCHAR(MAX) = NULL
	,@IncludeExtraInfo BIT = 0
	,@ExcludeUnsubscribedContacts BIT = 0
	,@EnableAgentContactGroup BIT = 0
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@Tag VARCHAR(100) = NULL
	,@IdLead INT = NULL
	,@IncludeCompanyDetails BIT = 0
	,@IncludeLeadDetails BIT = 0
	,@ContactTypes ContactTypeTVP readonly
	,@LeadStatuses IntTVP readonly
	,@ExcludedContactTypes ContactTypeTVP readonly
	,@LeadTypes IntTVP readonly
	,@LeadFlag NVARCHAR(50) = NULL
	,@IncludeBudgets BIT = 0
	,@IdAppUserConsultant INT = NULL
	,@IdAppUserContext INT = NULL
	WITH RECOMPILE
AS
BEGIN
	SET NOCOUNT ON;

	--------------------------------------------------------------------------------------
	-- Temp Variables
	--------------------------------------------------------------------------------------
	DECLARE @AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@OfficeName VARCHAR(500)
		,@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
		,@AllowBrokerAccessAgentContact CHAR(1) = 'Y'
		,@MaxAllowedRecords INT = 100
		,@TotalCount INT
		,@IdAppuser INT
		,@ChildRole VARCHAR(255)
		,@AccountHierarchy NVARCHAR(400)

	SELECT @IdAppuser = IdAppUser
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	---,@IdAppUser INT
	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)
	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = ClientIdWebsite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @AllowAgentAccessBrokerContacts = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'AllowAgentAccessBrokerContacts') = 'true'
				THEN 'Y'
			ELSE 'N'
			END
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

	SELECT @AllowBrokerAccessAgentContact = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'AllowBrokerAccessAgentContact') = 'false'
				THEN 'N'
			ELSE 'Y'
			END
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

	SELECT @ChildRole = CASE 
			WHEN P.[Key] = 'has-clearing-center-manager-behavior'
				THEN 'Clearing Center Consultant'
			WHEN P.[Key] = 'has-city-realty-manager-behavior'
				THEN 'City Realty Consultant'
			END
	FROM AppUser_Context_Roles ACR WITH (NOLOCK)
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = RP.IdPermission
	WHERE P.[Key] IN (
			'has-clearing-center-manager-behavior'
			,'has-city-realty-manager-behavior'
			)
		AND ACR.IdAppUserContext = @IdAppUserContext

	IF ISNULL(@IdAgent, '') <> ''
		AND ISNULL(@IdContacts, '') = ''
	BEGIN
		SET @IdContacts = STUFF((
					SELECT ',' + Convert(VARCHAR, IdContact)
					FROM Contact WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @IdAccount
							OR AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						AND IdAgent = @IdAgent
						AND Active = 1
					FOR XML PATH('')
					), 1, 1, '')
	END

	DECLARE @SQL NVARCHAR(MAX);
	DECLARE @PARAMDEFINITION NVARCHAR(MAX);

	SET @SQL = 
		'
		
		IF @IdAppuser IS NULL
		SELECT @IdAppUser=IdAppUser
	FROM dbo.AppUser_Contexts WITH(NOLOCK)
	WHERE IdAccountGroup=@IdAccountGroup AND IdAgent=@IdAgent


		;WITH CTEResults AS
	(SELECT 
		IdContact				= a.IdContact,	
		IdParentContact				= a.IdParentContact,
		IdAccount				= a.IdAccount,
		IdAccountGroup				= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		FirstName					= a.FirstName,
		LastName					= a.LastName,
		Email					= cee.Email,
		Emails					= a.Email,
		Phone					= cp.Phone,
		Phones					= a.Phone,
		ExtraInfo				= a.ExtraInfo,
		Tag					=  a.Tag,
		DateCreated				= a.DateCreated,
		Active					= a.Active,
		IdLead					= ISNULL(d.IdLead, -1),
		IdLeadStatus				= d.IdLeadStatus,
		IdLeadType				= d.IdLeadType,
		SubscribedToEmails 			= a.SubscribedToEmails ,
		DateLastActive				= d.DateLastActive,
		CompanyName				= cc.Name,
		EmployeeCount				= cc.EmployeeCount,
		Flag					= d.LeadFlag,
		ContactListingsCount			= NULL, 
		SavedListingsCount			= NULL, 
		SavedSearchesCount			= NULL, 
		ListingSearchesCount			= NULL, 
		Address1				= ca.Address1,
		Address2				= ca.Address2,
		City					= ca.City,
		State					= ca.State,
		Zip					= ca.Zip,
		Country					= ca.Country,
		IdWebsite				= d.IdWebSite,
		IdUser					= d.IdUser,
		LeadStatusName				= ls.Name,
		Consultant = CASE WHEN ISNULL(a.IdAppUSerConsultant,'''')<>'''' THEN ap.[FirstName] + '' '' + ap.[LastName] ELSE a.Consultant END,
		cag.AgentNameFirst + '' '' + cag.AgentNameLast as AgentName,
		ContactTypeIds = STUFF(
			(SELECT ''^'' + CONVERT(VARCHAR, CT.IdContactType)
				FROM ContactTypes CT With(nolock)
				WHERE CT.IdContact = a.IdContact
				FOR XML PATH('''')),1,1,''''),
		CommercialBudget		= cop.CommercialBudget,
		ResidentialBudget		= cop.ResidentialBudget,
		RenterBudget			= rep.Budget,
		a.IdAppUSerConsultant,
		ROW_NUMBER() OVER (ORDER BY '

	IF (@OrderBy = 'Name')
		SET @SQL = @SQL + 'a.[FirstName]+'' ''+a.[LastName]'
	ELSE IF (@OrderBy = 'IdContactGroup')
		SET @SQL = @SQL + 'b.[Name]'
	ELSE IF (@OrderBy = 'Email')
		SET @SQL = @SQL + 'cee.[Email]'
	ELSE IF (@OrderBy = 'LeadStatusName')
		SET @SQL = @SQL + 'ls.[Name]'
	ELSE IF (@OrderBy = 'LastActive')
		SET @SQL = @SQL + 'CONVERT(CHAR(20), d.[DateLastActive], 120)'
	ELSE IF (@OrderBy = 'AgentName')
		SET @SQL = @SQL + 'cag.[AgentNameFirst] + '' '' + cag.[AgentNameLast]'
	ELSE
		SET @SQL = @SQL + 'CONVERT(CHAR(20), a.[DateCreated], 120)'

	IF (@OrderAscending = 1)
		SET @SQL = @SQL + ' ASC'
	ELSE
		SET @SQL = @SQL + ' DESC'

	SET @SQL = @SQL + 
		'	
	) AS RowNumber
	FROM dbo.vw_ContactDetails a WITH(NOLOCK)
		LEFT JOIN dbo.Lead d WITH(NOLOCK)
			ON a.IdContact = d.IdContact AND d.IdLeadStatus > 0
		LEFT JOIN ContactCompanies cc WITH(NOLOCK)
			ON a.IdCompany = cc.IdCompany AND @IncludeCompanyDetails = 1
		LEFT JOIN ContactEmails cee WITH(NOLOCK)
			ON a.IdContact = cee.IdContact AND cee.[Primary] = 1
		LEFT JOIN ContactPhones cp WITH(NOLOCK)
			ON a.IdContact = cp.IdContact AND cp.[Primary] = 1

		OUTER APPLY (SELECT TOP 1 ca.IdContact, ca.Address1, ca.Address2, ca.City, ca.State, ca.Zip, ca.Country                  
                FROM ContactAddresses ca WITH(NOLOCK) WHERE a.IdContact = ca.IdContact ORDER BY ca.IdContactAddress ) ca

		LEFT JOIN (Select Top 1 ct.IdContact,cts.IsCompanySendOnly
				FROM ContactTag ct 
					Inner Join Configuration_Tags cts
						on ct.IdTag=cts.IdTag AND cts.IsCompanySendOnly=1) cont
			ON a.IdContact = cont.IdContact 

		LEFT JOIN LeadStatus ls WITH(NOLOCK)
			ON d.IdLeadStatus = ls.IdLeadStatus			
		LEFT JOIN Cache_Agent cag WITH(NOLOCK)
			ON a.IdAgent = cag.IdAgent AND (cag.IdWebsite = @IdWebsite	OR cag.IdWebsite IN(SELECT RegionIdWebsite FROM Configuration_CorpRegionWebsiteMapping WHERE CorpIdWebsite = @IdWebsite) )
		LEFT JOIN ContactPreference cop WITH(NOLOCK)
			ON a.IdContact=cop.IdContact AND @IncludeBudgets=1
		LEFT JOIN RenterPreference rep WITH(NOLOCK)
			ON a.IdContact=rep.IdContact AND @IncludeBudgets=1
		LEFT JOIN [vw_AppUser_AppUserContexts] ap WITH(NOLOCK)
			ON a.IdAppUSerConsultant=ap.IdAppUser
		LEFT JOIN ContactSecondaryOwners CSO WITH (NOLOCK) ON a.IdContact = CSO.IdContact AND (CSO.IdAppUser = @IdAppUser OR (
				@ChildRole IS NOT NULL
				AND CSO.IdAppUser IN (
					SELECT AC.IdAppuser
					FROM AppUser_Contexts AC WITH (NOLOCK)
					INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
					INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
					WHERE R.IdWebsite = @IdWebsite
						AND R.RoleName = @ChildRole
						AND AC.IdAccountGroup = @IdAccountGroup
						AND AC.IdAccount = @IdAccount
					)
				)
				)
	WHERE '

	IF (@AllowAgentAccessBrokerContacts = 'N')
		SET @SQL = @SQL + '(cont.IsCompanySendOnly=1
		OR a.IdAppUserConsultant = @IdAppUser
		OR a.IdAgent = ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentContact=''Y'' OR d.LeadFlag=''Company Lead'' THEN a.IdAgent ELSE '''' END)
		OR CSO.IdAppUser IS NOT NULL)'

	IF (@IdAccount <> 0)
		SET @SQL = @SQL + 'AND (a.IdAccount = @IdAccount OR a.AccountHierarchy LIKE @AccountHierarchy + ''%'') '

	IF (@ExcludeUnsubscribedContacts <> 0)
		SET @SQL = @SQL + 'AND (a.SubscribedToEmails  = 1 
									AND NOT EXISTS (SELECT *
													FROM dbo.Configuration_UnSubscribedEmails WITH(NOLOCK)
													WHERE IdWebsite = @IdWebsite AND Email = cee.Email AND (Idagent=@IdAgent OR ISNULL(IdAgent,'''')='''')
									)) '

	IF (@IdContacts IS NOT NULL)
		SET @SQL = @SQL + 'AND ('','' + @IdContacts + '','') LIKE (''%,'' + CONVERT(VARCHAR, a.IdContact) + '',%'') '

	IF (
			@EnableAgentContactGroup = 0
			AND @IdAgent IS NOT NULL
			)
		SET @SQL = @SQL + 'AND (a.IdAgent = @IdAgent OR CSO.IdAppUser IS NOT NULL)'

	IF (@SearchTerm IS NOT NULL)
		SET @SQL = @SQL + ' AND ((ISNULL(a.FirstName,'''')+'' ''+(ISNULL(a.FirstName,'''')+ ''^''+ ISNULL(cee.email,'''') + ''^'' + ISNULL(ca.Address1,'''') + ''^'' + ISNULL(ca.Address2,'''') + ''^'' + ISNULL(ca.City,'''') + ''^'' + ISNULL(ca.State,'''') + ''^'' + ISNULL(ca.Zip,'''') + ''^'' + ISNULL(ca.Country,'''') + ''^'' + ISNULL(cp.Phone,'''')  ) like ''%'' + @SearchTerm + ''%'')'

	IF (@Tag IS NOT NULL)
		AND @Tag <> '-1'
		SET @SQL = @SQL + 'AND @Tag<>'''' AND EXISTS(SELECT 1 FROM dbo.ContactTag CT WITH(NOLOCK)
												 WHERE IdContact=a.IdContact AND IdTag IN(SELECT a.Value
												FROM dbo.Split(@Tag,'','') a
													WHERE a.Value<>'''') AND CT.Active=1) '

	IF @Tag = '-1'
		SET @SQL = @SQL + 'AND NOT EXISTS(SELECT 1 FROM dbo.ContactTag CT WITH(NOLOCK)
												 WHERE IdContact=a.IdContact AND CT.Active=1) '

	IF (
			EXISTS (
				SELECT 1
				FROM @ContactTypes
				)
			)
		SET @SQL = @SQL + 'AND EXISTS (SELECT 1 FROM ContactTypes a1 WITH(NOLOCK) INNER JOIN @ContactTypes b1
									ON a1.IdContactType = b1.IdContactType
									WHERE a1.IdContact = a.IdContact) '

	IF (
			EXISTS (
				SELECT 1
				FROM @LeadStatuses
				)
			)
		SET @SQL = @SQL + 'AND EXISTS (SELECT 1 FROM Lead WITH(NOLOCK) WHERE IdLead = d.IdLead AND IdLeadStatus IN (SELECT Value FROM @LeadStatuses)) '

	IF (
			EXISTS (
				SELECT 1
				FROM @ExcludedContactTypes
				)
			)
		SET @SQL = @SQL + 'AND NOT EXISTS(SELECT 1 FROM ContactTypes a1 WITH(NOLOCK) INNER JOIN @ExcludedContactTypes b1
										ON a1.IdContactType = b1.IdContactType
										WHERE a1.IdContact = a.IdContact) '

	IF (
			EXISTS (
				SELECT 1
				FROM @LeadTypes
				)
			)
		SET @SQL = @SQL + 'AND EXISTS(SELECT 1 FROM @LeadTypes WHERE Value = d.IdLeadType) '

	IF (@LeadFlag IS NOT NULL)
		SET @SQL = @SQL + 'AND ISNULL(d.LeadFlag,'''') = @LeadFlag '
	SET @SQL = @SQL + CAST(
			'
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.Active = 1
		AND ISNULL(a.IdAppUserConsultant,'''')=ISNULL(@IdAppUserConsultant,'''')		
		)

	
	SELECT IdContact, IdParentContact
		, CASE IdParentContact WHEN NULL THEN NULL ELSE (SELECT ISNULL(FirstName,'''')+''''+ISNULL(LastName,'''') FROM Contact WHERE IdContact = CTEResults.IdParentContact) END AS ParentContactName
		, IdLead, IdAgent, IdAccount, IdAccountGroup, FirstName ContactFirstName, LastName ContactLastName, Email, Phone, ExtraInfo, DateCreated, Tag
		, CompanyName, EmployeeCount, Flag, ContactListingsCount, SavedListingsCount, SavedSearchesCount, ListingSearchesCount
		, Address1, Address2, City, State, Zip, Country, IdWebsite, IdUser, DateLastActive as LastActive, IdLeadStatus, LeadStatusName, IdLeadType
		, SubscribedToEmails, Consultant, AgentName, ContactTypeIds, CommercialBudget, ResidentialBudget, RenterBudget, IdAppUSerConsultant 
		, RowNumber, (SELECT COUNT(*) FROM CTEResults) AS [TotalResults]
	
	FROM CTEResults WITH (NOLOCK) 
	
	WHERE RowNumber BETWEEN @RecordsFrom AND @RecordsTo 
	ORDER BY RowNumber;' 
			AS NVARCHAR(MAX))
	---PRINT @EnableAgentContactGroup
	SET @PARAMDEFINITION = 
		'@IdAccountGroup INT = NULL
							,@IdAgent nvarchar(50) = NULL
							,@IdAccount INT = NULL
							,@IdContacts VARCHAR(MAX) = NULL
							,@IncludeExtraInfo Bit=0
							,@ExcludeUnsubscribedContacts Bit=0
							,@EnableAgentContactGroup Bit=0
							,@RecordsFrom INT = 0
							,@RecordsTo INT = NULL
							,@SearchTerm VARCHAR(128) = NULL
							,@OrderBy NVARCHAR(64)
							,@OrderAscending BIT = 0
							,@Tag VARCHAR(100)=NULL
							,@IdLead INT =NULL
							,@IncludeCompanyDetails Bit=0
							,@IncludeLeadDetails Bit=0
							,@ContactTypes ContactTypeTVP readonly
							,@ExcludedContactTypes ContactTypeTVP readonly
							,@LeadStatuses IntTVP readonly
							,@IdWebsite INT
							,@AllowAgentAccessBrokerContacts CHAR(1) = ''N''
							,@AllowBrokerAccessAgentContact CHAR(1) = ''Y''
							,@LeadTypes IntTVP readonly
							,@LeadFlag NVARCHAR(50) = NULL
							,@IncludeBudgets BIT = 0
							,@IdAppUserConsultant INT = NULL
							,@IdAppuser INT = NULL
							,@ChildRole VARCHAR(255)
							,@AccountHierarchy NVARCHAR(455)
						'

	EXECUTE SP_EXECUTESQL @SQL
		,@PARAMDEFINITION
		,@EnableAgentContactGroup = @EnableAgentContactGroup
		,@IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
		,@IdAgent = @IdAgent
		,@IdContacts = @IdContacts
		,@Tag = @Tag
		,@RecordsFrom = @RecordsFrom
		,@RecordsTo = @RecordsTo
		,@SearchTerm = @SearchTerm
		,@OrderBy = @OrderBy
		,@OrderAscending = @OrderAscending
		,@IncludeCompanyDetails = @IncludeCompanyDetails
		,@ContactTypes = @ContactTypes
		,@ExcludedContactTypes = @ExcludedContactTypes
		,@LeadStatuses = @LeadStatuses
		,@IdWebsite = @IdWebsite
		,@AllowAgentAccessBrokerContacts = @AllowAgentAccessBrokerContacts
		,@AllowBrokerAccessAgentContact = @AllowBrokerAccessAgentContact
		,@LeadTypes = @LeadTypes
		,@LeadFlag = @LeadFlag
		,@IncludeBudgets = @IncludeBudgets
		,@IncludeExtraInfo = @IncludeExtraInfo
		,@IdAppUserConsultant = @IdAppUserConsultant
		,@IdAppuser = @IdAppuser
		,@ChildRole = @ChildRole
		,@AccountHierarchy = @AccountHierarchy
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetContactsWithFilter
	TO [crm]