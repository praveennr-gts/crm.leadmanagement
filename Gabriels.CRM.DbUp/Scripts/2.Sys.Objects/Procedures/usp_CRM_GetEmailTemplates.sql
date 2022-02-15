SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEmailTemplates] @IdAppUserContext INT
	,@IdEmailTemplateType INT = 20
	,@SearchTerm VARCHAR(128) = NULL
	,@IsShared BIT = NULL
	,@IdEmailTemplateGroup INT = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 50
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAppUser INT
		,@IdWebsite INT
		,@ShowDefaultTemplates BIT = 1
		,@ShowDefaultTemplatesForAgents BIT = 1
		,@AccountHierarchy NVARCHAR(200)
		,@IdRegion INT
		,@SortByColumnChange BIT = 0
		,@IdRole INT
		,@DefaultContext BIT = 1
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)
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
		,SocialMediaShareImageUrl VARCHAR(500)
		,SourceTemplateId INT
		,PublicAccessToken VARCHAR(500)
		)
	DECLARE @DistinctTemplates TABLE (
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
		,SocialMediaShareImageUrl VARCHAR(500)
		,SourceTemplateId INT
		,PublicAccessToken VARCHAR(500)
		,RowNumber INT
		)

	SELECT @IdAppUser = AC.IdAppUser
		,@IdAccount = AC.IdAccount
		,@IdAccountGroup = AC.IdAccountGroup
		,@IdAgent = CASE 
			WHEN AC.RecordType = 2
				THEN ISNULL(CA.IdAgent, AC.IdAgent)
			ELSE NULL
			END
		,@IdRole = ACR.IdRole
		,@DefaultContext = AC.IsDefault
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON AC.IdAgent = CA.IdAgent
		AND AC.IdAccountGroup = CA.IdAccountGroup
	WHERE AC.IdAppUserContext = @IdAppUserContext

	--08/31/15: Adjust dates with UTC offset for display  
	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	IF @IdEmailTemplateType IN (
			1030
			,1040
			)
	BEGIN
		SET @SortByColumnChange = 1
	END

	SELECT @IdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_EmailTemplates WITH (NOLOCK)
			WHERE (
					@AccountHierarchy LIKE AccountHierarchy + '%'
					OR IdWebsite = @IdWebsite
					)
				AND IdEmailTemplateType = @IdEmailTemplateType
			)
		SELECT @ShowDefaultTemplates = ShowDefaultTemplates
			,@ShowDefaultTemplatesForAgents = ShowDefaultTemplatesForAgents
		FROM dbo.Configuration_EmailTemplates WITH (NOLOCK)
		WHERE (
				@AccountHierarchy LIKE AccountHierarchy + '%'
				OR IdWebsite = @IdWebsite
				)
			AND IdEmailTemplateType = @IdEmailTemplateType
	ELSE
		SELECT @ShowDefaultTemplates = ShowDefaultTemplates
			,@ShowDefaultTemplatesForAgents = ShowDefaultTemplatesForAgents
		FROM dbo.Configuration_EmailTemplates WITH (NOLOCK)
		WHERE (
				@AccountHierarchy LIKE AccountHierarchy + '%'
				OR IdWebsite = 0
				)
			AND IdEmailTemplateType = @IdEmailTemplateType

	IF @IdEmailTemplateType = 10
	BEGIN
			;

		WITH CTE
		AS (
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
				,CASE 
					WHEN (
							IsShared = 0
							AND b.IdEmailTemplate IS NOT NULL
							)
						THEN 1
					WHEN (
							IsShared = 0
							AND ETS.IdTemplate IS NOT NULL
							)
						THEN 1
					ELSE IsShared
					END AS IsShared
				,PreviewImageUrl
				,ShouldGeneratePreviewImage
				,ListingSectionList
				,AllowUpdate = CASE 
					WHEN CreatedBy = ISNULL(@IdAgent, '')
						AND (
							a.IdAccount = @IdAccount
							OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 'Y'
					ELSE 'N'
					END
				,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
				,CASE 
					WHEN IsShared = 1
						THEN 0
					WHEN IsShared = 0
						AND b.IdAppUser IS NULL
						THEN 1
					ELSE 2
					END AS 'ShareType'
				,SocialMediaShareImageUrl
				,SourceTemplateId
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM dbo.EmailTemplate a WITH (NOLOCK)
			LEFT JOIN (
				SELECT IdEmailTemplate
					,IdAppUser
					,ROW_NUMBER() OVER (
						PARTITION BY IdEmailTemplate ORDER BY CASE 
								WHEN IdAppUser = @IdAppUser
									THEN 1
								ELSE 2
								END
						) AS RowNo
				FROM EmailTemplate_Users
				) b ON a.IdEmailTemplate = b.IdEmailTemplate
				AND b.RowNo = 1
			LEFT JOIN EmailTemplateShare ETS WITH (NOLOCK) ON a.IdEmailTemplate = ETS.IdTemplate
			LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
				AND a.IdAccount = CP.IdAccount
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
				AND CCRM.RegionIdWebsite = @IdWebsite
			LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
			LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
				AND RAL.IdAccount = CPA.IdAccount
			WHERE (
					(
						(
							CreatedBy = ISNULL(@IdAgent, '')
							OR IsShared = 1
							OR (b.IdAppUser = @IdAppUser)
							OR ETS.IdTemplate = a.IdEmailTemplate
							)
						AND a.IdAccountGroup = @IdAccountGroup
						AND (
							a.IdAccount = @IdAccount
							OR a.IdAccount = 0
							OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
							OR (
								@AccountHierarchy LIKE a.AccountHierarchy + '%'
								AND IsShared = 1
								)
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
						)
					OR (
						a.IdAccountGroup = 0
						AND a.IdAccount = 0
						AND @ShowDefaultTemplates = 1
						AND (
							@ShowDefaultTemplatesForAgents = 1
							OR ISNULL(@IdAgent, '') = ''
							)
						)
					)
				AND IdEmailTemplateType IN (
					10
					,11
					,12
					)
				AND Active = 'Y'
				AND IdEmailTemplateGroup = ISNULL(@IdEmailTemplateGroup, IdEmailTemplateGroup)
				AND (
					@SearchTerm IS NULL
					OR Name LIKE '%' + @SearchTerm + '%'
					)
				AND (
					CP.ClientIdWebSite = @IdWebsite
					OR CCRM.RegionIdWebsite IS NOT NULL
					OR (
						CP.ClientIdWebSite IS NULL
						AND a.IdAccountGroup = 0
						)
					)
			)
		INSERT INTO @Templates
		SELECT *
		FROM CTE
		WHERE IsShared = ISNULL(@IsShared, IsShared)
	END
	ELSE IF @IdEmailTemplateType = 20
	BEGIN
			;

		WITH CTE
		AS (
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
				,CASE 
					WHEN (
							IsShared = 0
							AND b.IdEmailTemplate IS NOT NULL
							)
						THEN 1
					WHEN (
							IsShared = 0
							AND ETS.IdTemplate IS NOT NULL
							)
						THEN 1
					ELSE IsShared
					END AS IsShared
				,PreviewImageUrl
				,ShouldGeneratePreviewImage
				,ListingSectionList
				,AllowUpdate = CASE 
					WHEN CreatedBy = ISNULL(@IdAgent, '')
						AND (
							a.IdAccount = @IdAccount
							OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 'Y'
					ELSE 'N'
					END
				,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
				,CASE 
					WHEN IsShared = 1
						THEN 0
					WHEN IsShared = 0
						AND b.IdAppUser IS NULL
						THEN 1
					ELSE 2
					END AS 'ShareType'
				,SocialMediaShareImageUrl
				,SourceTemplateId
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM dbo.EmailTemplate a WITH (NOLOCK)
			LEFT JOIN (
				SELECT IdEmailTemplate
					,IdAppUser
					,ROW_NUMBER() OVER (
						PARTITION BY IdEmailTemplate ORDER BY CASE 
								WHEN IdAppUser = @IdAppUser
									THEN 1
								ELSE 2
								END
						) AS RowNo
				FROM EmailTemplate_Users
				) b ON a.IdEmailTemplate = b.IdEmailTemplate
				AND b.RowNo = 1
			LEFT JOIN EmailTemplateShare ETS WITH (NOLOCK) ON a.IdEmailTemplate = ETS.IdTemplate
			LEFT JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON a.IdAccount = CP.IdAccount
				AND a.IdAccountGroup = CP.IdAccountGroup
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
				AND CCRM.RegionIdWebsite = @IdWebsite
			LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = CP.IdAccountGroup
			LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
			LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
				AND RAL.IdAccount = CPA.IdAccount
			WHERE (
					(
						(
							CreatedBy = ISNULL(@IdAgent, '')
							OR IsShared = 1
							OR (b.IdAppUser = @IdAppUser)
							OR ETS.IdTemplate = a.IdEmailTemplate
							) -- OR (CreatedBy = ISNULL(@IdAgent, CreatedBy) AND @IdAccountGroup=10 AND @IdAccount=948))  
						AND a.IdAccountGroup = @IdAccountGroup
						AND (
							(
								a.IdAccount = @IdAccount
								OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
								OR (
									@AccountHierarchy LIKE a.AccountHierarchy + '%'
									AND @ShowDefaultTemplates = 1
									AND IsShared = 1
									)
								OR (
									a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
									AND @ShowDefaultTemplates = 0
									AND IsShared = 1
									)
								)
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
							OR (
								a.IdAccount = 0
								AND IsShared = 1
								OR (b.IdAppUser = @IdAppUser)
								)
							)
						)
					OR (
						a.IdAccountGroup = 0
						AND a.IdAccount = 0
						)
					OR (
						IdEmailTemplateGroup = ISNULL(@IdEmailTemplateGroup, 200)
						AND a.IdAccountGroup = 493
						AND a.IdAccount = 495
						AND @IdAccountGroup NOT IN (
							514
							,533
							)
						)
					)
				AND (
					IdEmailTemplateType IN (
						20
						,500
						)
					OR (
						@IdAccountGroup = 514
						AND IdEmailTemplateType = 30
						)
					)
				AND Active = 'Y'
				AND IdEmailTemplateGroup = ISNULL(@IdEmailTemplateGroup, IdEmailTemplateGroup)
				AND (
					@SearchTerm IS NULL
					OR Name LIKE '%' + @SearchTerm + '%'
					)
				AND (
					CP.ClientIdWebSite = @IdWebsite
					OR CCRM.RegionIdWebsite IS NOT NULL
					OR (
						CP.ClientIdWebSite IS NULL
						AND a.IdAccountGroup = 0
						)
					)
			)
		INSERT INTO @Templates
		SELECT *
		FROM CTE
		WHERE IsShared = ISNULL(@IsShared, IsShared)
	END
	ELSE
	BEGIN
			;

		WITH CTE
		AS (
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
				,CASE 
					WHEN (
							IsShared = 0
							AND b.IdEmailTemplate IS NOT NULL
							)
						THEN 1
					WHEN (
							IsShared = 0
							AND ETS.IdTemplate IS NOT NULL
							)
						THEN 1
					ELSE IsShared
					END AS IsShared
				,PreviewImageUrl
				,ShouldGeneratePreviewImage
				,ListingSectionList
				,AllowUpdate = CASE 
					WHEN CreatedBy = ISNULL(@IdAgent, '')
						AND (
							a.IdAccount = @IdAccount
							OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						AND CEA.IdEmailTemplate IS NULL
						THEN 'Y'
					WHEN CEA.IdRole = @IdRole
						THEN 'Y'
					ELSE 'N'
					END
				,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
				,CASE 
					WHEN IsShared = 1
						THEN 0
					WHEN IsShared = 0
						AND b.IdAppUser IS NULL
						THEN 1
					ELSE 2
					END AS 'ShareType'
				,SocialMediaShareImageUrl
				,SourceTemplateId
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM dbo.EmailTemplate a WITH (NOLOCK)
			LEFT JOIN (
				SELECT IdEmailTemplate
					,IdAppUser
					,ROW_NUMBER() OVER (
						PARTITION BY IdEmailTemplate ORDER BY CASE 
								WHEN IdAppUser = @IdAppUser
									THEN 1
								ELSE 2
								END
						) AS RowNo
				FROM EmailTemplate_Users
				) b ON a.IdEmailTemplate = b.IdEmailTemplate
				AND b.RowNo = 1
			LEFT JOIN EmailTemplateShare ETS WITH (NOLOCK) ON a.IdEmailTemplate = ETS.IdTemplate
			LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
				AND a.IdAccount = CP.IdAccount
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
				AND CCRM.RegionIdWebsite = @IdWebsite
			LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
			LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
				AND RAL.IdAccount = CPA.IdAccount
			LEFT JOIN Configuration_EmailTemplate_AllowUpdate CEA WITH (NOLOCK) ON a.IdEmailTemplate = CEA.IdEmailTemplate
			WHERE (
					(
						(
							CreatedBy = ISNULL(@IdAgent, '')
							OR IsShared = 1
							OR (b.IdAppUser = @IdAppUser)
							OR ETS.IdTemplate = a.IdEmailTemplate
							)
						AND a.IdAccountGroup = @IdAccountGroup
						AND (
							a.IdAccount = @IdAccount
							OR a.IdAccount = 0
							OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
							OR (
								@AccountHierarchy LIKE a.AccountHierarchy + '%'
								AND IsShared = 1
								)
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
							OR (
								a.IdAccount = 0
								AND IsShared = 1
								OR (b.IdAppUser = @IdAppUser)
								)
							)
						)
					OR (
						a.IdAccountGroup = 0
						AND a.IdAccount = 0
						)
					OR IdEmailTemplateType IN (
						1000
						,1010
						) -- If Templates are in Xcelerate Library or in SIR Branding, they will be shared across all clients.  
					--OR (IdEmailTemplateType = 25 AND IdAccountGroup = 533  AND @IdAccountGroup = 533)-- CLM-2905 Warburg Realty - Listing Detail - Listing Document - Allow Access to Email Template  
					)
				AND IdEmailTemplateType = @IdEmailTemplateType
				AND Active = 'Y'
				AND IdEmailTemplateGroup = ISNULL(@IdEmailTemplateGroup, IdEmailTemplateGroup)
				AND (
					@SearchTerm IS NULL
					OR Name LIKE '%' + @SearchTerm + '%'
					)
				AND (
					CP.ClientIdWebSite = @IdWebsite
					OR CCRM.RegionIdWebsite IS NOT NULL
					OR (
						CP.ClientIdWebSite IS NULL
						AND (
							a.IdAccountGroup = 0
							OR (
								a.IdAccountGroup = 10
								AND @IdAccountGroup = 10
								AND a.IdAccount = 0
								)
							)
						)
					)
			)
		INSERT INTO @Templates
		SELECT *
		FROM CTE
		WHERE IsShared = ISNULL(@IsShared, IsShared)
	END;

	WITH CTE
	AS (
		SELECT IdEmailTemplate
			,ROW_NUMBER() OVER (
				PARTITION BY IdEmailTemplate ORDER BY IdEmailTemplate
				) RN
		FROM @Templates
		)
	DELETE
	FROM CTE
	WHERE RN > 1

	IF @IdEmailTemplateType = 10
	BEGIN
		INSERT INTO @DistinctTemplates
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
			,SocialMediaShareImageUrl
			,SourceTemplateId
			,PublicAccessToken
			,ROW_NUMBER() OVER (
				ORDER BY NAME ASC
				) AS RowNumber
		FROM @Templates
	END
	ELSE IF @IdEmailTemplateType = 20
	BEGIN
		INSERT INTO @DistinctTemplates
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
			,SocialMediaShareImageUrl
			,SourceTemplateId
			,PublicAccessToken
			,ROW_NUMBER() OVER (
				ORDER BY DateModified DESC
				) RowNumber
		FROM @Templates
	END
	ELSE
	BEGIN
		INSERT INTO @DistinctTemplates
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
			,SocialMediaShareImageUrl
			,SourceTemplateId
			,PublicAccessToken
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN @SortByColumnChange = 0
							THEN DateModified
						END DESC
					,CASE 
						WHEN @SortByColumnChange = 1
							THEN IsShared
						END DESC
				) RowNumber
		FROM @Templates
	END

	SELECT T.IdEmailTemplate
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
		,CASE 
			WHEN F.IdEmailTemplate IS NULL
				THEN 0
			ELSE 1
			END IsFavorite
		,SocialMediaShareImageUrl
		,SourceTemplateId
		,PublicAccessToken
		,RowNumber
	FROM @DistinctTemplates T
	LEFT JOIN FavoriteEmailTemplates F WITH (NOLOCK) ON T.IdEmailTemplate = F.IdEmailTemplate
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;

	SELECT ISNULL(MAX(RowNumber), 0) AS TotalResults
	FROM @DistinctTemplates
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplates
	TO [crm]