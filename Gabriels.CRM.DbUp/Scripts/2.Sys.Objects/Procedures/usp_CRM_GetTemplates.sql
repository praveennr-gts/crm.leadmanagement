SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplates] @IdAppUserContext INT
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
		,@IdAgent VARCHAR(50)
		,@IdTeam VARCHAR(50)
	DECLARE @TeamUsers TABLE (IdAppUser INT)

	SELECT @TemplateTagName = [Name]
	FROM TemplatesTags
	WHERE IdTemplateTag IN (
			SELECT [Value]
			FROM @IdTemplateTags
			)

	SELECT @IdWebsite = c.IdWebsite
		,@IdAppUser = b.IdAppUser
		,@IdAgent = a.IdAgent
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IsTeamTemplate = 1
	FROM dbo.AppUser_Context_Roles ACR
	INNER JOIN dbo.Roles R ON ACR.IdRole = R.IdRole
	WHERE ACR.IdAppUserContext = @IdAppUserContext
		AND R.RoleName = 'Team'

	SELECT @IdTeam = TA.IdTeam
	FROM dbo.TeamAgentAssociation TA
	INNER JOIN dbo.Team T ON TA.IdTeam = T.IdTeam
	WHERE TA.IdAgent = @IdAgent
		AND T.Active = 'Y'

	IF (@IsTeamTemplate = 1)
	BEGIN
		INSERT INTO @TeamUsers
		SELECT AC.IdAppUser
		FROM dbo.AppUser A
		INNER JOIN dbo.AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
		INNER JOIN dbo.TeamAgentAssociation TA ON TA.IdTeam = @IdTeam
			AND TA.IdAgent = AC.IdAgent
		WHERE A.Active = 'Y'
	END

	SELECT a.*
		,ROW_NUMBER() OVER (
			ORDER BY DateUpdated DESC
				,DateCreated DESC
			) AS RowNumber
	INTO #Templates
	FROM Templates a WITH (NOLOCK)
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	LEFT JOIN @TeamUsers T ON a.CreatedBy = T.IdAppUser
	WHERE a.IdWebsite IN (
			0
			,@IdWebsite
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
			ISNULL(@TemplateTagName, '') <> 'Welcome Cards'
			OR (
				ISNULL(@TemplateTagName, '') = 'Welcome Cards'
				AND (
					a.CreatedBy = @IdAppUser
					AND @IsTeamTemplate <> 1
					)
				OR (
					@IsTeamTemplate = 1
					AND T.IdAppUser IS NOT NULL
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

	SELECT *
	FROM #Templates
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber

	SELECT COUNT(*) AS TotalResults
	FROM #Templates
END

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplates
	TO [crm]