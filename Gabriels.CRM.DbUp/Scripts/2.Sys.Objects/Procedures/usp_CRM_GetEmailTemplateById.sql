SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetEmailTemplateById] @IdEmailTemplate INT
	,@IdAppUserContext INT = NULL
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	--08/31/15: Adjust dates with UTC offset for display  
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@AccountHierarchy NVARCHAR(200)
		,@ListingDocumentSharing BIT = 0
		,@AuthenticationToken VARCHAR(500)
		,@IdRole INT
		,@CheckEnableCrossMarketing BIT = 0
		,@IdListing NVARCHAR(300)
		,@IdWebsite INT

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
		,@AccountHierarchy = AccountHierarchy
		,@AuthenticationToken = AuthenticationToken
		,@IdRole = ACR.IdRole
	FROM [vw_AppUser_AppUserContexts] AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT 1
			FROM AppUser_Features
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableCrossMarketing') = 'true'
				AND IdAppuser = @IdAppUser
			)
		OR EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'enableCrossMarketing') = 'true' 
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
					)
			)
	BEGIN
		SET @CheckEnableCrossMarketing = 1
	END

	IF EXISTS (
			SELECT 1
			FROM AppUser_Features
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableListingDocumentsSharing') = 'true'
				AND IdAppuser = @IdAppUser
			)
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM @IdAgents
				)
		BEGIN
			SET @ListingDocumentSharing = 1
		END
	END

	SELECT @IdListing = IdListing
	FROM EmailTemplate WITH (NOLOCK)
	WHERE IdEmailTemplate = @IdEmailTemplate

	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT a.IdEmailTemplate
			,IdEmailTemplateType
			,IdEmailTemplateGroup
			,NAME
			,DefaultFrom
			,DefaultCC
			,DefaultBCC
			,Subject
			,Body
			,DateModified = DateModified
			,IsShared
			,ListingSectionList
			,PreviewImageUrl
			,AllowUpdate = CASE 
				WHEN (
						(
							CreatedBy = ISNULL(@IdAgent, '')
							AND CEA.IdEmailTemplate IS NULL
							AND (
								a.IdAccount = @IdAccount
								OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
								)
							)
						OR (
							CreatedBy = ISNULL(@IdAgent, CreatedBy)
							AND a.IdEmailTemplateType = 26
							AND (
								a.IdAccount = @IdAccount
								OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
								)
							)
						OR (
							(
								@ListingDocumentSharing = 1
								OR @CheckEnableCrossMarketing = 1
								)
							AND CreatedBy IN (
								SELECT ISNULL(CASE 
											WHEN (VALUE LIKE '%-a-%')
												THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
											ELSE VALUE
											END, '')
								FROM @IdAgents
								)
							)
						OR (
							@CheckEnableCrossMarketing = 1
							AND (
								CreatedBy IN (
									SELECT IdAgent
									FROM AppUser_Contexts
									WHERE IdAppuser IN (
											SELECT IdAppuser
											FROM CrossMarketing_Listings_Users
											WHERE IdCrossMarketingListing IN (
													SELECT IdCrossMarketingListing
													FROM CrossMarketing_Listings
													WHERE IdAppuser = @IdAppuser
													)
											)
									)
								OR CML.IsSharedGlobally = 1
								)
							)
						)
					THEN 'Y'
				WHEN @AuthenticationToken = '0E6350F5-A2BD-4746-8D56-B3D30A74FC78'
					THEN 'Y' -- Allow Shared GTS Account to Update ANY Template  
				ELSE 'N'
				END
			,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
			,AdditionalData
			,SocialMediaShareImageUrl
			,SourceTemplateId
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
		LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
		LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
			AND RAL.IdAccount = CPA.IdAccount
		LEFT JOIN CrossMarketing_Listings CML WITH (NOLOCK) ON CML.IdListing = @IdListing
		LEFT JOIN Configuration_EmailTemplate_AllowUpdate CEA WITH (NOLOCK) ON a.IdEmailTemplate = CEA.IdEmailTemplate
		WHERE a.IdEmailTemplate = @IdEmailTemplate
			AND (
				(
					(
						a.IdAccount = @IdAccount
						OR a.IdAccount = 0
						OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
						OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
						OR @ListingDocumentSharing = 1
						OR @CheckEnableCrossMarketing = 1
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
						OR b.IdAppUser = @IdAppUser
						)
					AND a.IdAccountGroup = @IdAccountGroup
					AND (
						CreatedBy = ISNULL(@IdAgent, '')
						OR (
							CreatedBy = ISNULL(@IdAgent, CreatedBy)
							AND a.IdEmailTemplateType = 26
							)
						OR b.IdAppUser = @IdAppUser
						OR IsShared = 1
						OR ETS.IdTemplate = a.IdEmailTemplate
						OR (
							(
								@ListingDocumentSharing = 1
								OR @CheckEnableCrossMarketing = 1
								)
							AND CreatedBy IN (
								SELECT ISNULL(CASE 
											WHEN (VALUE LIKE '%-a-%')
												THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
											ELSE VALUE
											END, '')
								FROM @IdAgents
								)
							)
						OR (
							@CheckEnableCrossMarketing = 1
							AND (
								CreatedBy IN (
									SELECT IdAgent
									FROM AppUser_Contexts
									WHERE IdAppuser IN (
											SELECT IdAppuser
											FROM CrossMarketing_Listings_Users
											WHERE IdCrossMarketingListing IN (
													SELECT IdCrossMarketingListing
													FROM CrossMarketing_Listings
													WHERE IdAppuser = @IdAppuser
													)
											)
									)
								OR CML.IsSharedGlobally = 1
								)
							)
						)
					)
				OR (
					a.IdAccount = 0
					AND a.IdAccountGroup = 0
					)
				OR (
					a.IdAccountGroup = 10
					AND IdEmailTemplateType = 1010
					)
				OR IdEmailTemplateType = 1000
				OR @AuthenticationToken = '0E6350F5-A2BD-4746-8D56-B3D30A74FC78'
				) -- Allow Shared GTS Account to Update ANY Template  
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplateById
	TO [crm]
	