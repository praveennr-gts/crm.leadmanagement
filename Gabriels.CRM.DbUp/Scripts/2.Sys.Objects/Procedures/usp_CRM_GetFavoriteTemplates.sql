SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetFavoriteTemplates ') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetFavoriteTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetFavoriteTemplates] (
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(128) = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 50
	)
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAppUser INT
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)
	DECLARE @Templates TABLE (
		IdEmailTemplate INT
		,IdEmailTemplateType INT
		,IdEmailTemplateGroup INT
		,NAME VARCHAR(200)
		,DefaultFrom VARCHAR(1000)
		,DefaultCC VARCHAR(1000)
		,DefaultBCC VARCHAR(1000)
		,Subject VARCHAR(200)
		,Body CHAR(1)
		,DateModified DATETIME
		,IsShared BIT
		,PreviewImageUrl VARCHAR(500)
		,ShouldGeneratePreviewImage CHAR(1)
		,ListingSectionList VARCHAR(1000)
		,AllowUpdate CHAR(1)
		,useTemplateStudio CHAR(1)
		,ShareType TINYINT
		,IsFavorite BIT
		,SocialMediaShareImageUrl VARCHAR(500)
		,RowNumber INT
		)

	SELECT @IdAppUser = AC.IdAppUser
		,@IdAccount = AC.IdAccount
		,@IdAccountGroup = AC.IdAccountGroup
		,@IdAgent = CA.IdAgent
	FROM AppUser_Contexts AC WITH (NOLOCK)
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON AC.IdAgent = CA.IdAgent
		AND AC.IdAccountGroup = CA.IdAccountGroup
	WHERE AC.IdAppUserContext = @IdAppUserContext

	--08/31/15: Adjust dates with UTC offset for display  
	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO @Templates
	SELECT a.IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,NAME
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body = ''
		,DateModified = DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,AllowUpdate = CASE WHEN CreatedBy = ISNULL(@IdAgent, '')
				AND a.IdAccount = @IdAccount THEN 'Y' ELSE 'N' END
		,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
		,CASE WHEN IsShared = 1 THEN 0 WHEN IsShared = 0
				AND b.IdAppUser IS NULL THEN 1 ELSE 2 END AS 'ShareType'
		,1 AS 'IsFavorite'
		,SocialMediaShareImageUrl
		,ROW_NUMBER() OVER (
			ORDER BY DateModified DESC
			) RowNumber
	FROM dbo.EmailTemplate a WITH (NOLOCK)
	INNER JOIN FavoriteEmailTemplates FE WITH (NOLOCK) ON FE.IdEmailTemplate = a.IdEmailTemplate
	LEFT JOIN (
		SELECT IdEmailTemplate
			,IdAppUser
			,ROW_NUMBER() OVER (
				PARTITION BY IdEmailTemplate ORDER BY CASE WHEN IdAppUser = @IdAppUser THEN 1 ELSE 2 END
				) AS RowNo
		FROM EmailTemplate_Users
		) b ON a.IdEmailTemplate = b.IdEmailTemplate
		AND b.RowNo = 1
	LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
		AND a.IdAccount = CP.IdAccount
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
		AND CCRM.RegionIdWebsite = @IdWebsite
	WHERE (
			(
				(
					CreatedBy = ISNULL(@IdAgent, '')
					OR IsShared = 1
					OR b.IdAppUser = @IdAppUser
					)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR a.IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
					OR (
						a.IdAccount = 0
						AND IsShared = 1
						OR b.IdAppUser = @IdAppUser
						)
					)
				)
			)
		AND Active = 'Y'
		AND (
			@SearchTerm IS NULL
			OR Name LIKE '%' + @SearchTerm + '%'
			)
		AND (
			CP.ClientIdWebSite = @IdWebsite
			OR CCRM.RegionIdWebsite IS NOT NULL
			)

	SELECT IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,AllowUpdate
		,useTemplateStudio
		,ShareType
		,IsFavorite
		,SocialMediaShareImageUrl
		,RowNumber
	FROM @Templates
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;

	SELECT ISNULL(MAX(RowNumber), 0) AS TotalResults
	FROM @Templates
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetFavoriteTemplates
	TO [crm]