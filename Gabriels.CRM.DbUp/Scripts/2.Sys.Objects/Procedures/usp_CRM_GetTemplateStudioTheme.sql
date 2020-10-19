SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplateStudioTheme') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplateStudioTheme
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplateStudioTheme] (
	@IdAppUserContext INT
	,@Section VARCHAR(50) = NULL
	)
AS
BEGIN
	DECLARE @Configuration_EnvironmentVariable VARCHAR(100)
		,@ShowDefaultThemes BIT = 1
		,@IdWebsite INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(200)
		,@CorpIdWebsite INT
		,@IdRole INT
		,@EnableAllRegionThemes BIT = 0
		,@RegionIdAccount INT = NULL

	SELECT @Configuration_EnvironmentVariable = VariableValue
	FROM dbo.Configuration_EnvironmentVariable WITH (NOLOCK)
	WHERE VariableName = 'CRMEnvironment'

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@AccountHierarchy = a.AccountHierarchy
		,@IdRole = c.IdRole
	FROM AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles c ON a.IdAppUserContext = c.IdAppUserContext
	WHERE a.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Roles
			WHERE IdWebsite = 170
				AND RoleName = 'Master Admin'
				AND IdRole = @IdRole
			)
	BEGIN
		SET @EnableAllRegionThemes = 1
	END

	SELECT @IdWebsite = ClientIdWebSite
		,@CorpIdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @RegionIdAccount = b.IdAccount
	FROM Regions a WITH (NOLOCK)
	INNER JOIN RegionAccountsLink b WITH (NOLOCK) ON a.IdRegion = b.IdRegion
	WHERE a.Idwebsite = 170
		AND a.RegionIdWebsite = @IdWebsite

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_TemplateTheme WITH (NOLOCK)
			WHERE IdWebsite = @CorpIdWebsite
			)
		SELECT @ShowDefaultThemes = ShowDefaultThemes
		FROM Configuration_TemplateTheme WITH (NOLOCK)
		WHERE IdWebsite = @CorpIdWebsite
	ELSE
		SELECT @ShowDefaultThemes = ShowDefaultThemes
		FROM Configuration_TemplateTheme WITH (NOLOCK)
		WHERE IdWebsite = 0

	SELECT a.IdTheme
		,a.IdAccountGroup
		,a.IdAccount
		,a.Name
		,a.[Description]
		,ISNULL(a.ThemeGroup, '') AS 'ThemeGroup'
		,a.PreviewImageUrl
		,ISNULL(a.Font, '') AS 'Font'
		,ISNULL(a.ThemeFlag, '') AS 'ThemeFlag'
		,a.Active
		,ISNULL(a.DeploymentEnvironment, 'PROD') AS 'DeploymentEnvironment'
		,a.Sortorder
	FROM dbo.TemplateTheme a WITH (NOLOCK)
	LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
		AND a.IdAccount = CP.IdAccount
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
		AND CCRM.RegionIdWebsite = @IdWebsite
	WHERE Active = 'Y'
		AND (
			(
				a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR a.IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
					)
				)
			OR (
				@IdAccountGroup = 10
				AND a.IdAccountGroup = 10
				AND a.IdAccount = 0
				)
			OR (
				a.IdAccountgroup = 0
				AND a.IdAccount = 0
				AND @ShowDefaultThemes = 1
				)
			)
		AND (
			(
				@IdWebsite = 533
				AND a.IdTheme NOT IN (
					016
					,017
					,018
					)
				)
			OR @IdWebsite <> 533
			)
		AND (
			(
				@IdWebsite = 526
				AND a.IdTheme NOT IN (
					016
					,017
					,018
					)
				)
			OR @IdWebsite <> 526
			)
		AND (
			(
				@IdWebsite = 279
				AND a.IdTheme IN (
					SELECT IdTheme
					FROM Configuration_TemplateTheme_Website
					WHERE IdWebsite = @IdWebsite
					)
				)
			OR @IdWebsite <> 279
			)
		AND (
			(
				@Configuration_EnvironmentVariable = 'Production'
				AND ISNULL(a.DeploymentEnvironment, '') <> 'DEV'
				)
			OR @Configuration_EnvironmentVariable <> 'Production'
			)
		AND 1 = CASE 
			WHEN ISNULL(@Section, '') = ''
				THEN 1
			WHEN @Section = 'lead'
				AND ISNULL(a.ThemeFlag, '') IN (
					'lead'
					,'Thank You'
					)
				THEN 1
			WHEN @Section = 'xcelerate'
				AND ISNULL(a.ThemeGroup, '') = 'Xcelerate Library'
				THEN 1
			WHEN @Section IN (
					'company'
					,'company_themes'
					)
				AND (
					(
						@IdAccountGroup = a.IdAccountGroup
						AND (
							@IdAccount = a.IdAccount
							OR (
								@AccountHierarchy LIKE a.AccountHierarchy + '%'
								AND @RegionIdAccount IS NULL
								)
							OR (
								@AccountHierarchy LIKE a.AccountHierarchy + '%'
								AND a.AccountHierarchy LIKE '%' + CAST(@RegionIdAccount AS VARCHAR) + '%'
								)
							OR @EnableAllRegionThemes = 1
							)
						)
					OR (
						@IdAccountGroup = a.IdAccountGroup
						AND a.IdAccount = 0
						)
					)
				THEN 1
			WHEN @Section = 'general'
				AND (
					(
						(
							@IdAccountGroup = a.IdAccountGroup
							AND @IdAccount = a.IdAccount
							)
						OR (
							@IdAccountGroup = a.IdAccountGroup
							AND a.IdAccount = 0
							)
						)
					OR (
						a.IdAccountGroup = 0
						AND a.IdAccount = 0
						)
					)
				THEN 1
			ELSE 0
			END
		AND (
			CP.ClientIdWebSite = @IdWebsite
			OR CCRM.RegionIdWebsite IS NOT NULL
			OR a.IdAccount = 0
			OR @EnableAllRegionThemes = 1
			)
	ORDER BY IdAccountGroup DESC
		,IdAccount DESC
		,CASE 
			WHEN ISNULL(CONVERT(VARCHAR, Sortorder), '') = ''
				THEN 2
			ELSE 1
			END
		,CASE 
			WHEN ThemeGroup = 'Media Watch'
				THEN 1
			WHEN ThemeGroup LIKE '20% Real Trends'
				THEN 2
			WHEN ThemeGroup = 'At This Moment'
				THEN 3
			WHEN ThemeGroup = 'Art & Home'
				THEN 4
			WHEN ThemeGroup = 'Announcements'
				THEN 5
			ELSE 5
			END
		,IdTheme DESC
		,Sortorder DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateStudioTheme
	TO [crm]