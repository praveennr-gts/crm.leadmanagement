SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DECLARE @IdTemplateTags IntTVP
--INSERT INTO @IdTemplateTags([Value])
--SELECT 1

--EXEC [usp_CRM_GetTemplates] @IdAppUserContext = 10020, @ForEmail = 1, @IdTemplateTags = @IdTemplateTags, @SearchTerm = NULL, @RecordsFrom = 0, @RecordsTo = 50

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplates] @IdAppUserContext INT
	,@ForEmail BIT = NULL
	,@IdTemplateTags IntTVP READONLY
	,@SearchTerm NVARCHAR(200) = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAppUser INT
		,@TemplateTagName VARCHAR(50)
		,@IsTeamTemplate BIT = 0
		,@DefaultContext BIT = 1
		,@IdAgent VARCHAR(50)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdRole INT
		,@IdRegion INT
		,@AccountHierarchy NVARCHAR(300)
	DECLARE @TeamUsers TABLE (IdAppUser INT)
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @TemplateTagName = [Name]
	FROM TemplatesTags
	WHERE IdTemplateTag IN (
			SELECT [Value]
			FROM @IdTemplateTags
			)

	SELECT @IdWebsite = b.IdWebsite
		,@IdAppUser = a.IdAppUser
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN a.IdAgent
			ELSE NULL
			END
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@AccountHierarchy = a.AccountHierarchy
		,@DefaultContext = IsDefault
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdRole = IdRole
	FROM AppUser_Context_Roles
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdRegion = IdRegion
	FROM Regions
	WHERE RegionIdWebsite = @IdWebsite

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	SELECT @IsTeamTemplate = 1
	FROM dbo.AppUser_Context_Roles ACR
	INNER JOIN dbo.Roles R ON ACR.IdRole = R.IdRole
	WHERE ACR.IdAppUserContext = @IdAppUserContext
		AND R.RoleName = 'Team'

	IF (@IsTeamTemplate = 1)
	BEGIN
		INSERT INTO @TeamUsers
		SELECT AC.IdAppUser
		FROM dbo.AppUser A
		INNER JOIN dbo.AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
			AND AC.IsDefault = 1
		INNER JOIN dbo.TeamAgentAssociation TA ON TA.IdTeam = @IdAgent
			AND TA.IdAgent = AC.IdAgent
		WHERE A.Active = 'Y'
	END

	SELECT a.*
		,CASE 
			WHEN IsShared = 1
				THEN 0
			WHEN IsShared = 0
				AND c.IdAppUser IS NULL
				THEN 1
			ELSE 2
			END AS 'ShareType'
		,ROW_NUMBER() OVER (
			ORDER BY DateUpdated DESC
				,DateCreated DESC
			) AS RowNumber
	INTO #Templates
	FROM Templates a WITH (NOLOCK)
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	LEFT JOIN (
		SELECT IdTemplate
			,IdAppUser
			,ROW_NUMBER() OVER (
				PARTITION BY IdTemplate ORDER BY CASE 
						WHEN IdAppUser = @IdAppUser
							THEN 1
						ELSE 2
						END
				) AS RowNo
		FROM Template_Users
		) c ON a.IdTemplate = c.IdTemplate
		AND c.RowNo = 1
	LEFT JOIN TemplateShare ETS WITH (NOLOCK) ON a.IdTemplate = ETS.IdTemplate
	LEFT JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON a.IdAccount = CP.IdAccount
		AND a.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
		AND CCRM.RegionIdWebsite = @IdWebsite
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
	LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
		AND RAL.IdAccount = CPA.IdAccount
	LEFT JOIN @TeamUsers T ON a.CreatedBy = T.IdAppUser
	WHERE (
			(
				(
					a.IdAccount = @IdAccount
					OR a.IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
					OR (
						1 = CASE 
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdAccount = @IdAccount
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdAccount = @IdAccount
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdAccount = @IdAccount
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdRole = @IdRole
								AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdAccount = @IdAccount
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
								THEN 1
							ELSE 0
							END
						)
					)
				AND a.IdAccountGroup = @IdAccountGroup
				)
			OR (
				a.IdAccount = 0
				AND a.IdAccountGroup = 0
				)
			)
		AND b.IdTemplateTag IN (
			SELECT [Value]
			FROM @IdTemplateTags
			)
		AND (
			(@ForEmail IS NULL)
			OR (
				@ForEmail = 0
				AND a.ForPrint = 1
				)
			OR (
				@ForEmail = 1
				AND a.ForEmail = 1
				)
			)
		AND (
			ISNULL(@TemplateTagName, '') NOT IN (
				'Welcome Cards'
				,'ListingPresentation_MyPresentation'
				)
			OR (
				ISNULL(@TemplateTagName, '') = 'Welcome Cards'
				AND (
					a.CreatedBy = @IdAppUser
					AND @IsTeamTemplate <> 1
					)
				OR (
					@IsTeamTemplate = 1
					AND ISNULL(@TemplateTagName, '') <> 'ListingPresentation_MyPresentation'
					AND T.IdAppUser IS NOT NULL
					)
				)
			OR (
				ISNULL(@TemplateTagName, '') = 'ListingPresentation_MyPresentation'
				AND (
					a.CreatedBy = @IdAppUser
					OR a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
					OR IsShared = 1
					OR (
						c.IdAppUser = @IdAppUser
						AND @DefaultContext = 1
						)
					OR ETS.IdTemplate = a.IdTemplate
					)
				)
			)
		AND 1 = CASE 
			WHEN ISNULL(@SearchTerm, '') = ''
				THEN 1
			WHEN a.Name LIKE '%' + @SearchTerm + '%'
				THEN 1
			ELSE 0
			END
		AND @IsTeamTemplate = ISNULL(IsTeamTemplate, 0)

	SELECT a.*
		,CASE 
			WHEN b.IdTemplate IS NULL
				THEN 0
			ELSE 1
			END AS IsFavorite
	FROM #Templates a
	LEFT JOIN FavoriteTemplates b ON a.IdTemplate = b.IdTemplate
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber

	SELECT COUNT(*) AS TotalResults
	FROM #Templates
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplates
	TO [crm]