SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactsByIdDripEmail] @IdDripEmail INT
AS
BEGIN
	DECLARE @DeduplicationPolicy INT
		,@IdContacts VARCHAR(MAX)
		,@IdStatusGroups VARCHAR(MAX)
		,@IdLeadTypeGroups VARCHAR(MAX)
		,@IdContactTypeGroups VARCHAR(MAX)
		,@IdTagGroups VARCHAR(MAX)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@IdAgent VARCHAR(50)
		,@RecordType INT
		,@AllowBrokerAccessAgentContact CHAR(1) = 'Y'
		,@AccountHierarchy NVARCHAR(200)
		,@SecondaryOwner BIT
		,@IdAppUser INT
		,@ExcludeUnengagedContacts BIT
	DECLARE @SecondaryOwnersContacts TABLE (IdContact INT)

	SELECT @IdContacts = LTRIM(RTRIM(IdContacts))
		,@IdStatusGroups = LTRIM(RTRIM(IdStatusGroups))
		,@IdTagGroups = LTRIM(RTRIM(IdTagGroups))
		,@IdLeadTypeGroups = LTRIM(RTRIM(IdLeadTypeGroups))
		,@IdContactTypeGroups = LTRIM(RTRIM(IdContactTypeGroups))
		,@IdAccountGroup = b.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup, b.IdAccount)
		,@IdAgent = b.IdAgent
		,@RecordType = b.RecordType
		,@AccountHierarchy = b.AccountHierarchy
		,@SecondaryOwner = CASE 
			WHEN (
					dbo.udf_IsUserAuthorized(b.IdAppuser, 'has-clearing-center-consultant-behavior') = 1
					OR dbo.udf_IsUserAuthorized(b.IdAppuser, 'has-city-realty-consultant-behavior') = 1
					OR dbo.udf_IsUserAuthorized(b.IdAppuser, 'has-clearing-center-manager-behavior') = 1
					OR dbo.udf_IsUserAuthorized(b.IdAppuser, 'has-city-realty-manager-behavior') = 1
					)
				THEN 1
			ELSE 0
			END
		,@IdAppUser = b.IdAppUser
		,@ExcludeUnengagedContacts = a.ExcludeUnengagedContacts
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN dbo.Campaign c WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
	INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON b.IdAppUserContext = c.IdAppUserContext
	WHERE a.IdDripEmail = @IdDripEmail

	SET @IdAgent = CASE 
			WHEN @RecordType > 2
				THEN NULL
			ELSE @IdAgent
			END

	IF @IdAccountGroup = 530
		AND @IdAccount = 1
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	IF @IdAccountGroup = 10
		AND @IdAccount = 4033
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	SELECT @IdWebsite = IdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	DECLARE @IdContactsTable TABLE (IdContact INT PRIMARY KEY)

	INSERT INTO @IdContactsTable
	SELECT DISTINCT LTRIM(RTRIM([Value]))
	FROM dbo.Split(@IdContacts, ',')

	DECLARE @IdStatusGroupsTable TABLE (IdStatusGroup INT PRIMARY KEY)

	INSERT INTO @IdStatusGroupsTable
	SELECT DISTINCT LTRIM(RTRIM([Value]))
	FROM dbo.Split(@IdStatusGroups, ',')

	DECLARE @IdLeadTypeGroupsTable TABLE (IdLeadTypeGroup INT PRIMARY KEY)

	INSERT INTO @IdLeadTypeGroupsTable
	SELECT DISTINCT LTRIM(RTRIM([Value]))
	FROM dbo.Split(@IdLeadTypeGroups, ',')

	DECLARE @IdTagGroupsTable TABLE (IdTagGroup INT PRIMARY KEY)

	INSERT INTO @IdTagGroupsTable
	SELECT DISTINCT LTRIM(RTRIM([Value]))
	FROM dbo.Split(@IdTagGroups, ',')

	DECLARE @IdContactTypeGroupsTable TABLE (IdContactTypeGroup INT PRIMARY KEY)

	INSERT INTO @IdContactTypeGroupsTable
	SELECT DISTINCT LTRIM(RTRIM([Value]))
	FROM dbo.Split(@IdContactTypeGroups, ',')

	IF @SecondaryOwner = 1
		INSERT INTO @SecondaryOwnersContacts
		SELECT DISTINCT IdContact
		FROM ContactSecondaryOwners
		WHERE AssignmentType IN (
				'city-realty'
				,'clearing-center'
				)
			AND (
				@RecordType = 3
				OR (
					@RecordType = 2
					AND ISNULL(Idagent, '') <> ''
					)
				);

	WITH
		-- get raw contacts matching any of the filters
	Raw_Contacts
	AS (
		SELECT a.IdContact
			,CASE 
				WHEN @DeduplicationPolicy = 20
					THEN a.IdAgent + '|' + ce.Email
				ELSE Replace(ce.Email, ' ', '')
				END AS discriminant
		FROM Contact a WITH (NOLOCK)
		LEFT JOIN @SecondaryOwnersContacts CSO ON a.IdContact = CSO.Idcontact
			AND @SecondaryOwner = 1
		LEFT JOIN Lead l WITH (NOLOCK) ON a.IdContact = l.IdContact
		LEFT JOIN ContactTag t WITH (NOLOCK) ON a.IdContact = t.IdContact
			AND t.Active = 1
		LEFT JOIN Configuration_Tags cts WITH (NOLOCK) ON t.IdTag = cts.IdTag
			AND cts.IsCompanySendOnly = 1
		LEFT JOIN ContactTypes CT WITH (NOLOCK) ON CT.IdContact = a.IdContact
		INNER JOIN ContactEmails ce ON ce.IdContact = a.IdContact
			AND ce.[Primary] = 1
			AND ISNULL(ce.Email, '') <> ''
		LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
			AND a.IdAccount = CP.IdAccount
		LEFT JOIN Contact_Users CU ON a.IdContact = CU.IdContact
			AND CU.SharedIdAppUser = @IdAppUser
		WHERE (
				CP.ClientIdWebSite = @IdWebsite
				OR Cp.IdWebsite = @IdWebsite
				)
			AND (
				(
					(
						(
							@AllowBrokerAccessAgentContact = 'Y'
							AND @SecondaryOwner = 0
							)
						OR l.LeadFlag = 'Company Lead'
						)
					AND ISNULL(@IdAgent, '') = ''
					)
				OR (cts.IsCompanySendOnly = 1 AND LEN(@IdTagGroups) > 0
					AND t.IdTag IN (
						SELECT IdTagGroup
						FROM @IdTagGroupsTable
						))
				OR a.IdAgent IN (
					SELECT a11.Value
					FROM dbo.Split(@IdAgent, ',') a11
					WHERE ISNULL(a11.Value, '') <> ''
					)
				OR CSO.IdContact IS NOT NULL
				OR CU.IdContact IS NOT NULL
				)
			AND a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR @IdAccount = 1
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
				OR a.IdAccount = 0
				)
			AND a.Active = 1
			AND (
				1 = 0
				OR (
					LEN(@IdContacts) > 0
					AND a.IdContact IN (
						SELECT IdContact
						FROM @IdContactsTable
						)
					)
				OR (
					LEN(@IdStatusGroups) > 0
					AND a.IdContactStatus IN (
						SELECT IdStatusGroup
						FROM @IdStatusGroupsTable
						)
					)
				OR (
					LEN(@IdLeadTypeGroups) > 0
					AND l.IdLeadType IN (
						SELECT IdLeadTypeGroup
						FROM @IdLeadTypeGroupsTable
						)
					)
				OR (
					LEN(@IdTagGroups) > 0
					AND t.IdTag IN (
						SELECT IdTagGroup
						FROM @IdTagGroupsTable
						)
					)
				OR (
					LEN(@IdContactTypeGroups) > 0
					AND CT.IdContactType IN (
						SELECT IdContactTypeGroup
						FROM @IdContactTypeGroupsTable
						)
					)
				)
			AND (
				@ExcludeUnengagedContacts = 0
				OR (
					@ExcludeUnengagedContacts = 1
					AND a.Unengaged = 0
					)
				)
			AND a.SubscribedToEmails = 1 --Contact didn't unsubscribe
			AND NOT EXISTS (
				SELECT *
				FROM dbo.Configuration_UnSubscribedEmails WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND Email = ce.Email
					AND (
						Idagent IN (
							SELECT a12.Value
							FROM dbo.Split(@IdAgent, ',') a12
							WHERE ISNULL(a12.Value, '') <> ''
							)
						OR ISNULL(IdAgent, '') = ''
						)
				)
		)
		,
		-- deduplicate contacts based on discriminant
	UniqueContacts
	AS (
		SELECT MAX(IdContact) AS IdContact
		FROM Raw_Contacts
		GROUP BY discriminant
		)
	-- get any additional details per contact
	SELECT IdContact
	FROM UniqueContacts
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactsByIdDripEmail
	TO [crm]