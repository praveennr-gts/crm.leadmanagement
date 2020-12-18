SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactsCountWithFilter') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactsCountWithFilter
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactsCountWithFilter] 
	@IdAccountGroup INT = NULL
	,@IdAgent NVarCharTVP READONLY
	,@IdAccount INT = NULL
	,@IdContacts VARCHAR(MAX) = NULL
	,@ExcludeUnsubscribedContacts CHAR(1) = 'N'
	,@EnableAgentContactGroup CHAR(1) = 'N'
	,@IdStatusGroups VARCHAR(500) = NULL
	,@IdLeadTypeGroups VARCHAR(500) = NULL
	,@IdLead INT = NULL
	,@IdTagGroups VARCHAR(MAX) = NULL
	,@IncludeCompanyDetails BIT = 0
	,@IncludeLeadDetails BIT = 0
	,@IdAppUserContext INT = NULL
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
		,@AllowBrokerAccessAgentContact CHAR(1) = 'Y'
		,@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
		,@IdAppUserContext_IdAgent NVARCHAR(50) = NULL
		,@SendEmailOnBehalf BIT = 0
		,@AccountHierarchy VARCHAR(200)
		,@IdAppUser INT
		,@ChildRole VARCHAR(255)

	SELECT @IdAppuser = IdAppUser
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAccountGroup = A.IdAccountGroup
		,@IdAppUserContext_IdAgent = CA.IdAgent
		,@AccountHierarchy = A.AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
	LEFT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND A.IdAgent = CA.IdAgent
	WHERE A.IdAppUserContext = @IdAppUserContext

	SET @SendEmailOnBehalf = CASE 
			WHEN (
					dbo.[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'send-eblast-behalf-multiple-agents') = 1
					OR dbo.[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'send-eblast-behalf-single-agent') = 1
					)
				AND EXISTS (
					SELECT 1
					FROM @IdAgent
					WHERE ISNULL([VALUE], '') <> ''
					)
				THEN 1
			ELSE 0
			END
	-- max number of records allowed to be returned
	---DECLARE @MaxAllowedRecords INT = 100
	---SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)
	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	--SET @IdAgent=CASE WHEN @IdAgent='0' THEN '' END
	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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

	SELECT @AllowAgentAccessBrokerContacts = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'AllowAgentAccessBrokerContacts') = 'true'
				THEN 'Y'
			ELSE 'N'
			END
	FROM Configuration_Feature
	WHERE (
			IdAccount = @IdAccount
			OR IdAccount = 0
			OR @IdAccount = 0
			AND @IdAccountGroup = IdAccountGroup
			)

	SELECT @AllowBrokerAccessAgentContact = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'AllowBrokerAccessAgentContact') = 'false'
				THEN 'N'
			ELSE 'Y'
			END
	FROM Configuration_Feature
	WHERE (
			IdAccount = @IdAccount
			OR IdAccount = 0
			OR @IdAccount = 0
			)
		AND @IdAccountGroup = IdAccountGroup

	SELECT COUNT(DISTINCT ce.email) AS 'Count'
	FROM dbo.Contact a WITH (NOLOCK)
	LEFT JOIN dbo.Lead d WITH (NOLOCK) ON a.IdContact = d.IdContact
		AND d.IdLeadStatus > 0
	LEFT JOIN dbo.LeadStatus LS WITH (NOLOCK) ON d.IdLeadStatus = LS.IdLeadStatus
	LEFT JOIN dbo.Configuration_LeadTypes LT WITH (NOLOCK) ON d.IdLeadType = LT.IdLeadType
	LEFT JOIN dbo.ContactTag CT WITH (NOLOCK) ON a.IdContact = CT.IdContact
		AND CT.Active = 1
	LEFT JOIN dbo.Configuration_Tags CTS WITH(NOLOCK) ON CT.IdTag=CTS.IdTag AND CTS.IsCompanySendOnly=1
	INNER JOIN ContactEmails ce ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN Configuration_UnSubscribedEmails c WITH (NOLOCK) ON ce.Email = c.Email
		AND c.IdWebsite = @IdWebsite
		AND (
			(
				c.Idagent IN (
					SELECT a.Value
					FROM @IdAgent a
					WHERE ISNULL(a.Value, '') <> ''
					)
				AND @SendEmailOnBehalf = 1
				)
			OR ISNULL(c.IdAgent, '') = ''
			OR (
				@SendEmailOnBehalf = 0
				AND c.IdAgent = @IdAppUserContext_IdAgent
				)
			)
	LEFT JOIN ContactSecondaryOwners CSO WITH (NOLOCK) ON a.IdContact = CSO.IdContact
		AND (
			CSO.IdAppUser = @IdAppUser
			OR (
				@ChildRole IS NOT NULL
				AND CSO.IdAppUser IN (
					SELECT AC.IdAppuser
					FROM vw_AppUser_AppUserContexts AC WITH (NOLOCK)
					INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
					INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
					WHERE R.IdWebsite = @IdWebsite
						AND R.RoleName = @ChildRole
						AND AC.IdAccountGroup = @IdAccountGroup
						AND AC.IdAccount = @IdAccount
					)
				)
			)
	WHERE (
			@AllowAgentAccessBrokerContacts = 'Y'
			OR CTS.IsCompanySendOnly = 1
			OR (
				a.IdAgent IN (
					SELECT a.Value
					FROM @IdAgent a
					WHERE ISNULL(a.Value, '') <> ''
					)
				AND @SendEmailOnBehalf = 1
				)
			OR (
				a.IdAgent = @IdAppUserContext_IdAgent
				AND @SendEmailOnBehalf = 0
				)
			OR (
				(
					ISNULL(@IdAppUserContext_IdAgent, '') = ''
					AND @SendEmailOnBehalf = 0
					)
				AND (
					@AllowBrokerAccessAgentContact = 'Y'
					OR d.LeadFlag = 'Company Lead'
					)
				)
			OR (CSO.IdAppUser IS NOT NULL)
			)
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.Active = 1
		AND (
			@ExcludeUnsubscribedContacts = 'N'
			OR (
				a.SubscribedToEmails = 1
				AND c.Email IS NULL
				)
			)
		AND (
			(',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%') -- If @IdContacts is NOT NULL
			OR (',' + @IdStatusGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, LS.IdLeadStatus) + ',%')
			OR (',' + @IdLeadTypeGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, LT.IdLeadType) + ',%')
			OR CT.IdTag IN (
				SELECT a.Value
				FROM dbo.Split(@IdTagGroups, ',') a
				WHERE ISNULL(a.Value, '') <> ''
				)
			)
		AND 1 = CASE 
			WHEN ISNULL(@Idlead, '') <> ''
				AND d.IdLead = @IdLead
				THEN 1
			WHEN ISNULL(@Idlead, '') = ''
				THEN 1
			END
		AND 1 = CASE 
			WHEN @EnableAgentContactGroup = 'N'
				AND (
					(
						a.IdAgent IN (
							SELECT a.Value
							FROM @IdAgent a
							WHERE ISNULL(a.Value, '') <> ''
							)
						AND @SendEmailOnBehalf = 1
						)
					OR (
						a.IdAgent = @IdAppUserContext_IdAgent
						AND @SendEmailOnBehalf = 0
						)
					OR CSO.IdAppUser IS NOT NULL
					)
				THEN 1
			WHEN @EnableAgentContactGroup = 'N'
				AND ISNULL(@IdAppUserContext_IdAgent, '') = ''
				AND @SendEmailOnBehalf = 0
				THEN 1
			WHEN @EnableAgentContactGroup = 'Y'
				THEN 1
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactsCountWithFilter
	TO [crm]