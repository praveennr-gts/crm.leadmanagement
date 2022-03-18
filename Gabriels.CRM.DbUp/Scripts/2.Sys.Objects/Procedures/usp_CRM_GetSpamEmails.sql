SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetSpamEmails] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100)
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@RecordType INT
		,@IsManager BIT = 0
		,@FeatureConfiguration VARCHAR(MAX)
		,@UserFeatureConfiguration VARCHAR(MAX)
		,@IdWebsite INT
		,@IdAppUser INT
		,@AppFeature NVARCHAR(4)
		,@UserFeature NVARCHAR(4)
		,@CanViewTeamContacts INT = 0
		,@IsCCManager BIT = 0
		,@IsCRManager BIT = 0
	DECLARE @TeamAgents AS TABLE (IdAgent VARCHAR(50))
	DECLARE @CCUsers AS TABLE (
		IdAgent VARCHAR(50)
		,IdAppUser INT
		)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			WHEN RecordType = 3
				THEN NULL
			END
		,@RecordType = a.RecordType
		,@IdAppUser = a.IdAppUser
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @FeatureConfiguration = Configuration
	FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON a.IdAccount = b.IdAccountPrimary
		AND b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	SELECT @UserFeatureConfiguration = Features
	FROM AppUser_Features
	WHERE IdAppUser = @IdAppUser

	SET @AppFeature = [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableTeamLeadToViewTeamContacts')
	SET @UserFeature = [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@UserFeatureConfiguration, 'enableTeamLeadToViewTeamContacts')

	IF (
			@AppFeature = 'true'
			AND ISNULL(@UserFeature, 'true') <> 'false'
			)
		OR @UserFeature = 'true'
		SET @CanViewTeamContacts = 1

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1)
		SET @IsCRManager = 1

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1)
		SET @IsCCManager = 1

	IF @CanViewTeamContacts = 1
	BEGIN
		INSERT INTO @TeamAgents
		SELECT IdAgent
		FROM TeamAgentAssociation
		WHERE IdTeam IN (
				SELECT a.IdTeam
				FROM Team a
				INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam
				WHERE a.Active = 'Y'
					AND b.IdAgent = @IdAgent
					AND b.IsTeamLeader = 'Y'
				)
	END

	IF @IsCRManager = 1
	BEGIN
		INSERT INTO @CCUsers (
			IdAgent
			,IdAppUser
			)
		SELECT c.IdAgent
			,c.IdAppUser
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		INNER JOIN AppUser d ON c.IdAppUser = d.IdAppUser
		WHERE a.RoleName IN (
				'City Realty Consultant'
				,'City Realty Manager'
				)
			AND a.IdWebsite = 526
			AND d.Active = 'Y'
	END

	SELECT DISTINCT Email
	INTO #NotSpam
	FROM SpamEmails
	WHERE IdAppUserContext = @IdAppUserContext
		AND IsSpam = 0;

	WITH CTE_SpamEmails
	AS (
		SELECT DISTINCT Email
		FROM SpamEmails
		WHERE IdAppUserContext = @IdAppUserContext
			AND ISNULL(IsSpam, 1) = 1
		
		UNION
		
		SELECT DISTINCT b.Email
		FROM AppUser_Contexts a
		INNER JOIN SpamEmails b ON a.IdAppUserContext = b.IdAppUserContext
			AND ISNULL(b.IsSpam, 1) = 1
		LEFT JOIN #NotSpam c ON b.Email = c.Email
		WHERE @AccountHierarchy LIKE a.AccountHierarchy + '%'
			AND RecordType > 2
			AND c.Email IS NULL
		
		UNION
		
		SELECT DISTINCT b.Email
		FROM SpamEmails b
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
			AND ISNULL(IsSpam, 1) = 1
		LEFT JOIN #NotSpam c ON b.Email = c.Email
		WHERE @AccountHierarchy LIKE cp.AccountHierarchy + '%'
			AND ISNULL(b.IdAppUserContext, 0) = 0
			AND c.Email IS NULL
		)
	SELECT DISTINCT b.Email
	FROM Contact a WITH (NOLOCK)
	INNER JOIN ContactEmails b WITH (NOLOCK) ON a.IdContact = b.IdContact
		AND b.[Primary] = 1
	INNER JOIN CTE_SpamEmails c WITH (NOLOCK) ON b.Email = c.Email
	LEFT JOIN @TeamAgents d ON a.IdAgent = d.IdAgent
		AND a.IdAccountGroup = @IdAccountGroup
	LEFT JOIN Lead e WITH (NOLOCK) ON a.IdContact = b.IdContact
		AND e.LeadFlag = 'Company Lead'
		AND (
			@IsCCManager = 1
			OR @IsCRManager = 1
			)
	LEFT JOIN ContactSecondaryOwners f WITH (NOLOCK) ON a.IdContact = f.IdContact
		AND (
			@IsCCManager = 1
			OR @IsCRManager = 1
			)
	LEFT JOIN @CCUsers g ON f.IdAppUser = g.IdAppUser
		AND (
			@IsCCManager = 1
			OR @IsCRManager = 1
			)
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND (
			a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
			OR a.IdAgent = d.IdAgent
			OR (@IsCCManager = 1)
			OR (g.IdAppUser IS NOT NULL)
			)
		AND a.Active = 1
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetSpamEmails]
	TO [crm]