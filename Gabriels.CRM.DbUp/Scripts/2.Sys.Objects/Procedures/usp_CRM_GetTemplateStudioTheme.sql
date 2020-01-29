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

	SELECT @Configuration_EnvironmentVariable = VariableValue
	FROM dbo.Configuration_EnvironmentVariable WITH (NOLOCK)
	WHERE VariableName = 'CRMEnvironment'

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_TemplateTheme WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SELECT @ShowDefaultThemes = ShowDefaultThemes
		FROM Configuration_TemplateTheme WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT @ShowDefaultThemes = ShowDefaultThemes
		FROM Configuration_TemplateTheme WITH (NOLOCK)
		WHERE IdWebsite = 0

	SELECT IdTheme
		,IdAccountGroup
		,IdAccount
		,Name
		,[Description]
		,ISNULL(ThemeGroup, '') AS 'ThemeGroup'
		,PreviewImageUrl
		,ISNULL(Font, '') AS 'Font'
		,ISNULL(ThemeFlag, '') AS 'ThemeFlag'
		,Active
		,ISNULL(DeploymentEnvironment, 'PROD') AS 'DeploymentEnvironment'
		,Sortorder
	FROM dbo.TemplateTheme WITH (NOLOCK)
	WHERE Active = 'Y'
		AND (
			(
				IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				)
			OR (
				@IdAccountGroup = 10
				AND IdAccountGroup = 10
				AND IdAccount = 0
				)
			OR (
				IdAccountgroup = 0
				AND IdAccount = 0
				AND @ShowDefaultThemes = 1
				)
			)
		AND (
			(
				@IdAccountGroup = 533
				AND IdTheme NOT IN (
					016
					,017
					,018
					)
				)
			OR @IdAccountGroup <> 533
			)
		AND (
			(
				@IdAccountGroup = 526
				AND IdTheme NOT IN (
					016
					,017
					,018
					)
				)
			OR @IdAccountGroup <> 526
			)
		AND (
			(
				@IdAccountGroup = 279
				AND IdTheme IN (
					198
					,210
					,177
					,176
					,227
					,226
					,242
					,256
					,291
					)
				)
			OR @IdAccountGroup <> 279
			)
		AND (
			(
				@IdAccountGroup = 10
				AND @IdAccount = 948
				AND IdTheme NOT IN (
					172
					,239
					,227
					,226
					,193
					,192
					,191
					,190
					,189
					,188
					,187
					,186
					,240
					,200
					,196
					,087
					,042
					,028
					,025
					,024
					,022
					,005
					,004
					,003
					,002
					,001
					,208
					,207
					,206
					,205
					,204
					,203
					,202
					,201
					,213
					,199
					,251
					)
				)
			OR dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) <> 948
			)
		AND (
			(
				@Configuration_EnvironmentVariable = 'Production'
				AND ISNULL(DeploymentEnvironment, '') <> 'DEV'
				)
			OR @Configuration_EnvironmentVariable <> 'Production'
			)
		AND 1 = CASE 
			WHEN ISNULL(@Section, '') = ''
				THEN 1
			WHEN @Section = 'lead'
				AND ISNULL(ThemeFlag, '') IN (
					'lead'
					,'Thank You'
					)
				THEN 1
			WHEN @Section = 'xcelerate'
				AND ISNULL(ThemeGroup, '') = 'Xcelerate Library'
				THEN 1
			WHEN @Section IN (
					'company'
					,'company_themes'
					)
				AND (
					(
						@IdAccountGroup = IdAccountGroup
						AND @IdAccount = IdAccount
						)
					OR (
						@IdAccountGroup = IdAccountGroup
						AND IdAccount = 0
						)
					)
				THEN 1
			WHEN @Section = 'general'
				AND (
					(
						(
							@IdAccountGroup = IdAccountGroup
							AND @IdAccount = IdAccount
							)
						OR (
							@IdAccountGroup = IdAccountGroup
							AND IdAccount = 0
							)
						)
					OR (
						IdAccountGroup = 0
						AND IdAccount = 0
						)
					)
				THEN 1
			ELSE 0
			END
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