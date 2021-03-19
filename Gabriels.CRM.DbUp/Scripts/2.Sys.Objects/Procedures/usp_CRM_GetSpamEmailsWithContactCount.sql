SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetSpamEmailsWithContactCount] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100)
	,@RecordsFrom INT = 1
	,@RecordsTo INT = 20
	,@OrderBy NVARCHAR(50) = NULL
	,@OrderAscending BIT = 1
	,@SearchTerm NVARCHAR(50) = NULL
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
	END;

	WITH CTE_SpamEmails
	AS (
		SELECT DISTINCT Email
		FROM SpamEmails
		WHERE IdAppUserContext = @IdAppUserContext
			AND IsSpam = 1
			AND 1 = CASE 
				WHEN ISNULL(@SearchTerm, '') = ''
					THEN 1
				WHEN Email LIKE '%' + @SearchTerm + '%'
					THEN 1
				ELSE 0
				END
		
		UNION
		
		SELECT DISTINCT b.Email
		FROM AppUser_Contexts a
		INNER JOIN SpamEmails b ON a.IdAppUserContext = b.IdAppUserContext
			AND b.IsSpam = 1
		LEFT JOIN SpamEmails c ON b.Email = c.Email
			AND c.IdAppUserContext = @IdAppUserContext
			AND c.IsSpam = 0
		WHERE @AccountHierarchy LIKE a.AccountHierarchy + '%'
			AND RecordType > 2
			AND c.Email IS NULL
			AND 1 = CASE 
				WHEN ISNULL(@SearchTerm, '') = ''
					THEN 1
				WHEN b.Email LIKE '%' + @SearchTerm + '%'
					THEN 1
				ELSE 0
				END
		)
	SELECT b.Email
		,COUNT(DISTINCT b.IdContact) AS ContactCount
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'ContactCount'
									THEN CAST(COUNT(DISTINCT b.IdContact) AS VARCHAR)
								WHEN @OrderBy = 'Email'
									THEN b.Email
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'ContactCount'
									THEN CAST(COUNT(DISTINCT b.IdContact) AS VARCHAR)
								WHEN @OrderBy = 'Email'
									THEN b.Email
								END
					END DESC
			) RowNo
	INTO #FinalResult
	FROM Contact a
	INNER JOIN ContactEmails b ON a.IdContact = b.IdContact
		AND b.[Primary] = 1
	INNER JOIN CTE_SpamEmails c ON b.Email = c.Email
	LEFT JOIN @TeamAgents d ON a.IdAgent = d.IdAgent
		AND a.IdAccountGroup = @IdAccountGroup
	LEFT JOIN Lead e ON a.IdContact = b.IdContact
		AND e.LeadFlag = 'Company Lead'
		AND (
			@IsCCManager = 1
			OR @IsCRManager = 1
			)
	LEFT JOIN ContactSecondaryOwners f ON a.IdContact = f.IdContact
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
	GROUP BY b.Email

	SELECT Email
		,ContactCount
	FROM #FinalResult
	WHERE RowNo BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNo

	SELECT TotalRecords = Count(*)
	FROM #FinalResult
END

GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetSpamEmailsWithContactCount]
	TO [crm]