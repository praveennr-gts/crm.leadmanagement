SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactsCountWithFilter') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactsCountWithFilter
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactsCountWithFilter] @IdAccountGroup INT = NULL
	,@IdAgent NVarCharTVP READONLY
	,@IdAccount INT = NULL
	,@IdContacts VARCHAR(MAX) = NULL
	,@ExcludeUnsubscribedContacts CHAR(1) = 'N'
	,@EnableAgentContactGroup CHAR(1) = 'N'
	,@IdStatusGroups VARCHAR(500) = NULL
	,@IdGroups VARCHAR(500) = NULL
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
		,@IdAppUser INT
		,@IdAppUsers IntTVP

	SELECT @IdAppUserContext_IdAgent = CASE 
			WHEN RecordType <> 2
				THEN NULL
			ELSE IdRecord
			END
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM AppUser
	WHERE IdAppUser IN (
			SELECT IdAppUser
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @IdAppUserContext
			)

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

	SELECT @IdAppuser = IdAppUser
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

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

	--------------------------------------------------------------------------------------
	-- Special Logic
	--------------------------------------------------------------------------------------
	-- Mauritius SIR: Agents can access Broker's contacts
	IF @IdAccountGroup = 10
		AND @IdAccount = 4246
	BEGIN
		SET @AllowAgentAccessBrokerContacts = 'Y'
	END

	-- BHHS Result to stop broker viewing agent contacts
	IF @IdAccountGroup = 530
		AND @IdAccount = 1
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	-- Venture SIR to stop broker viewing agent contacts
	IF @IdAccountGroup = 10
		AND @IdAccount = 4033
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	SELECT COUNT(DISTINCT ce.email) AS 'Count'
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactGroup b WITH (NOLOCK) ON a.IdContactGroup = b.IdContactGroup
	LEFT JOIN dbo.Lead d WITH (NOLOCK) ON a.IdContact = d.IdContact
		AND d.IdLeadStatus > 0
	LEFT JOIN dbo.LeadStatus LS WITH (NOLOCK) ON d.IdLeadStatus = LS.IdLeadStatus
	LEFT JOIN dbo.LeadType LT WITH (NOLOCK) ON d.IdLeadType = LT.IdLeadType
	LEFT JOIN dbo.ContactTag CT WITH (NOLOCK) ON a.IdContact = CT.IdContact
		AND CT.Active = 1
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
	LEFT JOIN ContactSecondaryOwners CSO WITH (NOLOCK) ON CSO.IdAccountGroup = @IdAccountGroup AND CSO.IdAccount = @IdAccount AND (CSO.IdAppUser = @IdAppUser OR CSO.IdAppUser IN(SELECT Value FROM @IdAppusers))
	WHERE (
			@AllowAgentAccessBrokerContacts = 'Y'
			OR b.IsShared = 'Y'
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
			OR (',' + @IdGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, b.IdContactGroup) + ',%')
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