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
		,@CheckStatusGroups BIT = 0
		,@CheckLeadTypeGroups BIT = 0
		,@CheckContactTypeGroups BIT = 0
		,@CheckTagGroups BIT = 0
		,@CheckIdContacts BIT = 0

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
		,@ExcludeUnengagedContacts = ISNULL(a.ExcludeUnengagedContacts, 0)
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN dbo.Campaign c WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
	INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON b.IdAppUserContext = c.IdAppUserContext
	WHERE a.IdDripEmail = @IdDripEmail

	SET @IdAgent = CASE 
			WHEN @RecordType > 2
				THEN NULL
			ELSE @IdAgent
			END

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_Feature
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND JSON_VALUE([Configuration], '$.allowBrokerAccessAgentContacts') = 'false'
			)
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	SELECT @IdWebsite = IdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	IF (LEN(@IdContacts) > 0)
		SET @CheckIdContacts = 1

	IF LEN(@IdStatusGroups) > 0
		SET @CheckStatusGroups = 1

	IF LEN(@IdLeadTypeGroups) > 0
		SET @CheckLeadTypeGroups = 1

	IF LEN(@IdTagGroups) > 0
		SET @CheckTagGroups = 1

	IF LEN(@IdContactTypeGroups) > 0
		SET @CheckContactTypeGroups = 1

	DECLARE @SQL NVARCHAR(MAX) = ''
	DECLARE @PARAMDEFINITION NVARCHAR(MAX) = ''

	SET @PARAMDEFINITION = ' 
		 @DeduplicationPolicy INT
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
		,@AllowBrokerAccessAgentContact CHAR(1) = ''Y''
		,@AccountHierarchy NVARCHAR(200)
		,@SecondaryOwner BIT
		,@IdAppUser INT
		'

	IF @SecondaryOwner = 1
		SET @SQL = @SQL + ' DECLARE @SecondaryOwnersContacts TABLE (IdContact INT)	
		INSERT INTO @SecondaryOwnersContacts
		SELECT DISTINCT IdContact
		FROM ContactSecondaryOwners
		WHERE AssignmentType IN (
				''city-realty''
				,''clearing-center''
				)
			AND (
				@RecordType = 3
				OR (
					@RecordType = 2
					AND ISNULL(Idagent, '''') <> ''''
					)
				); '
	SET @SQL = @SQL + ' ;WITH		
	Raw_Contacts
	AS (
		SELECT a.IdContact
			,CASE 
				WHEN @DeduplicationPolicy = 20
					THEN a.IdAgent + ''|'' + ce.Email
				ELSE Replace(ce.Email, '' '', '''')
				END AS discriminant
		FROM Contact a WITH (NOLOCK) '

	IF ISNULL(@IdAgent, '') = ''
		OR @CheckLeadTypeGroups = 1
		SET @SQL = @SQL + '
		LEFT JOIN Lead l WITH (NOLOCK) ON a.IdContact = l.IdContact '

	IF @SecondaryOwner = 1
		SET @SQL = @SQL + ' 
		LEFT JOIN @SecondaryOwnersContacts CSO ON a.IdContact = CSO.Idcontact '

	IF @CheckTagGroups = 1
		SET @SQL = @SQL + ' 
		LEFT JOIN ContactTag t WITH (NOLOCK) ON a.IdContact = t.IdContact
			AND t.Active = 1 AND t.IdTag IN(' + @IdTagGroups + ')
		LEFT JOIN Configuration_Tags cts WITH (NOLOCK) ON t.IdTag = cts.IdTag
			AND cts.IsCompanySendOnly = 1'

	IF @CheckContactTypeGroups = 1
		SET @SQL = @SQL + '
		LEFT JOIN ContactTypes CT WITH (NOLOCK) ON CT.IdContact = a.IdContact
		AND CT.IdContactType IN(' + @IdContactTypeGroups + ')'
	SET @SQL = @SQL + '
		INNER JOIN ContactEmails ce ON ce.IdContact = a.IdContact
			AND ce.[Primary] = 1
			AND ISNULL(ce.Email, '''') <> ''''
		LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
			AND a.IdAccount = CP.IdAccount
		LEFT JOIN Contact_Users CU ON a.IdContact = CU.IdContact
			AND CU.SharedIdAppUser = @IdAppUser
		WHERE (
				CP.ClientIdWebSite = @IdWebsite
				OR Cp.IdWebsite = @IdWebsite
				) 
				AND (CU.IdContact IS NOT NULL
				'

	IF ISNULL(@IdAgent, '') = ''
		SET @SQL = @SQL + '
			 OR (
					(
						(
							@AllowBrokerAccessAgentContact = ''Y''
							AND @SecondaryOwner = 0
							)
						OR l.LeadFlag = ''Company Lead''
						)
					AND ISNULL(@IdAgent, '''') = ''''
					) '

	IF (@CheckTagGroups = 1)
		SET @SQL = @SQL + ' 
				 OR (cts.IsCompanySendOnly = 1) '

	IF (@SecondaryOwner = 1)
		SET @SQL = @SQL + ' 
				OR CSO.IdContact IS NOT NULL
				'
	SET @SQL = @SQL + ' 
				OR a.IdAgent IN (
					SELECT a11.Value
					FROM dbo.Split(@IdAgent, '','') a11
					WHERE ISNULL(a11.Value, '''') <> ''''
					)		
				)
			AND a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR @IdAccount = 1
				OR a.AccountHierarchy LIKE @AccountHierarchy + ''%''
				OR @AccountHierarchy LIKE a.AccountHierarchy + ''%''
				OR a.IdAccount = 0
				)
			AND a.Active = 1
			AND (
				1 = 0 '

	IF @CheckIdContacts = 1
		SET @SQL = @SQL + '
				OR (
					a.IdContact IN (' + @IdContacts + ')
					) '

	IF @CheckStatusGroups = 1
		SET @SQL = @SQL + '
				OR (
					 a.IdContactStatus IN (' + @IdStatusGroups + ')
					) '

	IF @CheckLeadTypeGroups = 1
		SET @SQL = @SQL + '
				OR (
					l.IdLeadType IN (' + @IdLeadTypeGroups + ')
					) '

	IF @CheckTagGroups = 1
		SET @SQL = @SQL + '
				OR (
					t.IdTag IN (' + @IdTagGroups + ')
					) '

	IF @CheckContactTypeGroups = 1
		SET @SQL = @SQL + '
				OR (
					 CT.IdContactType IN (' + @IdContactTypeGroups + ')
					) '
	SET @SQL = @SQL + '
				)
				AND a.SubscribedToEmails = 1 
				AND NOT EXISTS (
				SELECT *
				FROM dbo.Configuration_UnSubscribedEmails WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND Email = ce.Email
					AND (
						Idagent IN (
							SELECT a12.Value
							FROM dbo.Split(@IdAgent, '','') a12
							WHERE ISNULL(a12.Value, '''') <> ''''
							)
						OR ISNULL(IdAgent, '''') = ''''
						)
				)'

	IF @ExcludeUnengagedContacts = 1
		SET @SQL = @SQL + ' 
			 AND 
				 a.Unengaged = 0'
	SET @SQL = @SQL + ')
		,
		
	UniqueContacts
	AS (
		SELECT MAX(IdContact) AS IdContact
		FROM Raw_Contacts
		GROUP BY discriminant
		)
	
	SELECT IdContact
	FROM UniqueContacts'

	EXECUTE SP_EXECUTESQL @SQL
		,@PARAMDEFINITION
		,@DeduplicationPolicy = @DeduplicationPolicy
		,@IdContacts = @IdContacts
		,@IdStatusGroups = @IdStatusGroups
		,@IdLeadTypeGroups = @IdLeadTypeGroups
		,@IdContactTypeGroups = @IdContactTypeGroups
		,@IdTagGroups = @IdTagGroups
		,@IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
		,@IdWebsite = @IdWebsite
		,@IdAgent = @IdAgent
		,@RecordType = @RecordType
		,@AllowBrokerAccessAgentContact = @AllowBrokerAccessAgentContact
		,@AccountHierarchy = @AccountHierarchy
		,@SecondaryOwner = @SecondaryOwner
		,@IdAppUser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactsByIdDripEmail
	TO [crm]