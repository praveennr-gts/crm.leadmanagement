SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_GetListingDocument] @IdListing VARCHAR(50) = NULL
	,@IdAppUser INT
	,@IdAgents NVarCharTVP READONLY
	,@IdDocumentType INT = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 10
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@ReturnListingMarketingTemplates BIT = 0
AS
BEGIN
	DECLARE @Recordtype INT
		,@Adminuser BIT = 0
		,@ListingDocumentSharing BIT = 0
		,@IdAppuser_Agents NVARCHAR(MAX)
		,@CheckEnableCrossMarketing BIT = 0
		,@IdAccountgroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(500)
		,@IdWebsite INT
		

	IF ISNULL(@OrderBy,'') = ''
	BEGIN
		SET @OrderBy = 'DateCreated'
	END

	SELECT @IdAccountgroup = IdAccountGroup
		,@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		,@Recordtype = RecordType
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1
		
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF (@Recordtype > 2)
	BEGIN
		SET @Adminuser = 1
	END

	IF EXISTS (
			SELECT 1
			FROM AppUser_Features
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableCrossMarketing') = 'true'
				AND IdAppuser = @IdAppUser
			)
		OR EXISTS (
			SELECT 1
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
	END;

	DECLARE @ListingDocumentsResults AS TABLE (
		RowNo INT Identity(1, 1)
		,IdDocument INT
		,IdListing VARCHAR(1000)
		,IdDocumentTemplate VARCHAR(20)
		,IdDocumentType INT
		,DocumentName VARCHAR(500)
		,DocumentContent VARCHAR(MAX)
		,DateCreated DATETIME
		,DateModified DATETIME
		,DocumentMetaData VARCHAR(MAX)
		,IdAppuser INT
		,IdApprovalStatus INT
		,PrintApprovalStatus INT
		,IdMkAutomationPackage INT
		,MkAutomationPackageName VARCHAR(500)
		,CreatedBy VARCHAR(200)
		,PreviewImageUrl VARCHAR(500)
		,PublicAccessToken VARCHAR(500)
		)

	IF ISNULL(@IdListing, '') <> '' OR @ReturnListingMarketingTemplates = 1
	BEGIN
		IF @IdDocumentType = 10
			OR @IdDocumentType = 4
		BEGIN
			SELECT P.IdDocument
				,ISNULL(P.IdDocumentTemplate, '') IdDocumentTemplate
				,ISNULL(P.IdDocumentType, 0) IdDocumentType
				,ISNULL(P.DocumentName, '') DocumentName
				,ISNULL(P.DocumentContent, '') DocumentContent
				,ISNULL(P.DateCreated, '') DateCreated
				,ISNULL(P.DateModified, '') DateModified
				,ISNULL(P.DocumentMetaData, '') DocumentMetaData
				,ISNULL(P.IdAppuser, 0) IdAppuser
				,P.IdApprovalStatus
				,P.IdApprovalStatus AS 'PrintApprovalStatus'
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(P.PreviewImageUrl, '') PreviewImageUrl
				,'Print-' + P.PublicAccessToken AS PublicAccessToken
				,LP.IdListing
			INTO #PrintDocument
			FROM [dbo].PrintDocuments P WITH (NOLOCK)
			INNER JOIN Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
			LEFT JOIN MkListingAutomation_Templates c ON P.IdDocument = c.IdTemplate
				AND c.TemplateType = 10
			LEFT JOIN Appuser AP WITH (NOLOCK) ON P.IdAppuser = AP.IdAppUser
			LEFT JOIN [dbo].vw_AppUser_AppUserContexts AA ON AP.IdAppuser = AA.IdAppUser
				AND AA.DefaultContext = 1
			WHERE (LP.IdListing = @IdListing OR @ReturnListingMarketingTemplates =1 )
				AND (
					P.IdAppuser = @IdAppUser
					OR @Adminuser = 1
					OR (
						@ListingDocumentSharing = 1
						AND P.IdAppuser IN (
							SELECT IdAppuser
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent IN (
									SELECT ISNULL(CASE 
												WHEN (VALUE LIKE '%-a-%')
													THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
												ELSE VALUE
												END, '')
									FROM @IdAgents
									)
								AND DefaultContext = 1
							)
						)
					)
				AND ISNULL(P.Active, 'Y') = 'Y'
				AND P.IdApprovalStatus IN (
					0
					,1
					,2
					)
				AND c.IdMkListingAutomation IS NULL
				AND P.IdDocumentType = @IdDocumentType
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, P.DocumentName) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
				 AND ((AA.IdAccountGroup = @IdAccountGroup AND ((
					AA.IdAccount = @IdAccount
					OR AA.AccountHierarchy LIKE @AccountHierarchy + '%'
					))) OR @ReturnListingMarketingTemplates = 0)
			
			UNION
			
			SELECT P.IdDocument
				,ISNULL(P.IdDocumentTemplate, '') IdDocumentTemplate
				,ISNULL(P.IdDocumentType, 0) IdDocumentType
				,ISNULL(P.DocumentName, '') DocumentName
				,ISNULL(P.DocumentContent, '') DocumentContent
				,ISNULL(P.DateCreated, '') DateCreated
				,ISNULL(P.DateModified, '') DateModified
				,ISNULL(P.DocumentMetaData, '') DocumentMetaData
				,ISNULL(P.IdAppuser, 0) IdAppuser
				,P.IdApprovalStatus
				,P.IdApprovalStatus AS 'PrintApprovalStatus'
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(P.PreviewImageUrl, '') PreviewImageUrl
				,'Print-' + P.PublicAccessToken AS PublicAccessToken
				,LP.IdListing
			FROM [dbo].PrintDocuments P WITH (NOLOCK)
			INNER JOIN Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
			INNER JOIN CrossMarketing_Listings CML WITH (NOLOCK) ON CML.IdListing = LP.IdListing
			LEFT JOIN Appuser AP WITH (NOLOCK) ON P.IdAppuser = AP.IdAppUser
			WHERE LP.IdListing = @IdListing
				AND (
					P.IdAppuser = @IdAppUser
					OR @Adminuser = 1
					OR (
						@CheckEnableCrossMarketing = 1
						AND (
							P.IdAppuser IN (
								SELECT IdAppuser
								FROM CrossMarketing_Listings_Users
								WHERE IdCrossMarketingListing IN (
										SELECT IdCrossMarketingListing
										FROM CrossMarketing_Listings
										WHERE IdListing = @IdListing
										)
								)
							OR CML.IsSharedGlobally = 1
							)
						)
					OR (
						(
							@ListingDocumentSharing = 1
							OR @CheckEnableCrossMarketing = 1
							)
						AND P.IdAppuser IN (
							SELECT IdAppuser
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent IN (
									SELECT ISNULL(CASE 
												WHEN (VALUE LIKE '%-a-%')
													THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
												ELSE VALUE
												END, '')
									FROM @IdAgents
									)
								AND DefaultContext = 1
							)
						)
					)
				AND ISNULL(P.Active, 'Y') = 'Y'
				AND P.IdApprovalStatus IN (
					0
					,1
					,2
					)
				AND P.IdDocumentType = @IdDocumentType
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, P.DocumentName) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END

			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				,IdListing 
				)
			SELECT IdDocument
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				,IdListing 
			FROM #PrintDocument
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
                                WHEN @OrderBy = 'DateModified'
									THEN CONVERT(CHAR(20), DateModified, 120)
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
								WHEN @OrderBy = 'DateModified'
									THEN CONVERT(CHAR(20), DateModified, 120)	 
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END DESC
		END

		IF @IdDocumentType = 20
		BEGIN
			SELECT DISTINCT a.IdEmailTemplate AS IdDocument
				,a.IdListing
				,'' AS IdDocumentTemplate
				,20 AS IdDocumentType
				,a.Name AS DocumentName
				,'' AS DocumentContent
				,ISNULL(a.DateModified, '') AS DateCreated
				,ISNULL(a.DateModified, '') AS DateModified
				,'' AS DocumentMetaData
				,'' AS IdAppuser
				,0 AS IdApprovalStatus
				,0 AS PrintApprovalStatus
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(a.PreviewImageUrl, '') AS PreviewImageUrl
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			INTO #EmailDocuments
			FROM [dbo].[EmailTemplate] a WITH (NOLOCK)
			INNER JOIN EmailTemplate_Listings b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
			LEFT JOIN MkListingAutomation_Templates c ON a.IdEmailTemplate = c.IdTemplate
				AND c.TemplateType = 20
			LEFT JOIN Appuser AP ON a.IdAppUser = AP.IdAppUser
			WHERE ((',' + a.IdListing + ',') LIKE '%,' + @IdListing + ',%' OR @ReturnListingMarketingTemplates = 1)
				AND (
					a.IdAppUser = @IdAppuser
					OR @Adminuser = 1
					OR (
						@ListingDocumentSharing = 1
						AND a.IdAppuser IN (
							SELECT IdAppuser
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent IN (
									SELECT ISNULL(CASE 
												WHEN (VALUE LIKE '%-a-%')
													THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
												ELSE VALUE
												END, '')
									FROM @IdAgents
									)
								AND DefaultContext = 1
							)
						)
					)
				AND IdEmailTemplateType = 25
				AND a.Active = 'Y'
				AND b.IdApprovalStatus IN (
					1
					,2
					)
				AND c.IdEmailTemplate IS NULL
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, a.Name) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
				 AND ((a.IdAccountGroup = @IdAccountGroup AND ((
					a.IdAccount = @IdAccount
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					))) OR @ReturnListingMarketingTemplates = 0)
			
			UNION ALL
			
			SELECT DISTINCT a.IdEmailTemplate AS IdDocument
				,a.IdListing
				,''
				,20 AS IdDocumentType
				,a.Name AS DocumentName
				,''
				,ISNULL(a.DateModified, '') AS DateCreated
				,ISNULL(a.DateModified, '') AS DateModified
				,''
				,''
				,0
				,0
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(a.PreviewImageUrl, '') AS PreviewImageUrl
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM [dbo].[EmailTemplate] a WITH (NOLOCK)
			INNER JOIN EmailTemplate_Listings b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
			INNER JOIN CrossMarketing_Listings c ON b.IdListing = c.IdListing
			LEFT JOIN Appuser AP ON a.IdAppUser = AP.IdAppUser
			WHERE (',' + a.IdListing + ',') LIKE '%,' + @IdListing + ',%'
				AND (
					a.IdAppUser = @IdAppuser
					OR @Adminuser = 1
					OR (
						@CheckEnableCrossMarketing = 1
						AND (
							a.IdAppuser IN (
								SELECT IdAppuser
								FROM CrossMarketing_Listings_Users
								WHERE IdCrossMarketingListing IN (
										SELECT IdCrossMarketingListing
										FROM CrossMarketing_Listings
										WHERE IdListing = @IdListing
										)
								)
							OR c.IsSharedGlobally = 1
							)
						)
					OR (
						(
							@ListingDocumentSharing = 1
							OR @CheckEnableCrossMarketing = 1
							)
						AND a.IdAppuser IN (
							SELECT IdAppuser
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent IN (
									SELECT ISNULL(CASE 
												WHEN (VALUE LIKE '%-a-%')
													THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
												ELSE VALUE
												END, '')
									FROM @IdAgents
									)
								AND DefaultContext = 1
							)
						)
					)
				AND IdEmailTemplateType = 25
				AND a.Active = 'Y'
				AND b.IdApprovalStatus IN (
					1
					,2
					)
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, a.Name) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END

			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdListing
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				)
			SELECT IdDocument
				,IdListing
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
			FROM #EmailDocuments
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END DESC
		END

		IF @IdDocumentType = 40
		BEGIN
			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdListing
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				)
			SELECT a1.IdListingDocument AS IdDocument
				,b1.IdListing
				,''
				,30 AS IdDocumentType
				,a1.DocumentName AS DocumentName
				,a1.DocumentUrl AS DocumentContent
				,a1.DateCreated AS DateCreated
				,a1.DateCreated AS DateModified
				,''
				,a1.IdAppUser AS IdAppUser
				,0
				,0
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
			FROM PropertyMarketing_Packages_ListingDocuments a1 WITH (NOLOCK)
			INNER JOIN Project_Tasks b1 WITH (NOLOCK) ON a1.IdTask = b1.IdTask
			LEFT JOIN Appuser AP ON b1.CreatedBy = AP.IdAppUser
			WHERE (',' + IdListing + ',') LIKE '%,' + @IdListing + ',%'
				AND (
					b1.CreatedBy = @IdAppuser
					OR @Adminuser = 1
					OR (
						@ListingDocumentSharing = 1
						AND b1.CreatedBy IN (
							SELECT ISNULL(CASE 
										WHEN (VALUE LIKE '%-a-%')
											THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
										ELSE VALUE
										END, '')
							FROM @IdAgents
							)
						)
					)
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, a1.DocumentName) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), a1.DateCreated, 120)
								ELSE CAST(a1.IdListingDocument AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), a1.DateCreated, 120)
								ELSE CAST(a1.IdListingDocument AS VARCHAR)
								END
					END DESC
		END

		IF @IdDocumentType = 30
		BEGIN
			SELECT P.IdDocument
				,@IdListing AS 'IdListing'
				,ISNULL(P.IdDocumentTemplate, '') IdDocumentTemplate
				,ISNULL(P.IdDocumentType, 0) IdDocumentType
				,ISNULL(P.DocumentName, '') DocumentName
				,ISNULL(P.DocumentContent, '') DocumentContent
				,ISNULL(P.DateCreated, '') DateCreated
				,ISNULL(P.DateModified, '') DateModified
				,ISNULL(P.DocumentMetaData, '') DocumentMetaData
				,ISNULL(P.IdAppuser, 0) IdAppuser
				,P.IdApprovalStatus
				,P.IdApprovalStatus AS 'PrintApprovalStatus'
				,d.IdMkListingAutomation AS IdMkAutomationPackage
				,DATENAME(Month, d.DateCreated) + ' ' + DATENAME(day, d.DateCreated) + ', ' + DATENAME(year, d.DateCreated) + ' - ' + cma.AutomationType AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(P.PreviewImageUrl, '') PreviewImageUrl
				,'Print-' + P.PublicAccessToken AS PublicAccessToken
			INTO #ListingMarketingAutomation
			FROM [dbo].PrintDocuments P WITH (NOLOCK)
			INNER JOIN Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
			INNER JOIN MkListingAutomation_Templates c ON P.IdDocument = c.IdTemplate
				AND c.TemplateType = 10
			INNER JOIN MkListingAutomation d ON c.IdMkListingAutomation = d.IdMkListingAutomation
			INNER JOIN Configuration_MkListingAutomation_AutomationType cma ON d.IdAutomationType = cma.IdAutomationType
			LEFT JOIN Appuser AP WITH (NOLOCK) ON P.IdAppuser = AP.IdAppUser
			WHERE LP.IdListing = @IdListing
				AND (
					P.IdAppuser = @IdAppUser
					OR @Adminuser = 1
					OR (
						@ListingDocumentSharing = 1
						AND P.IdAppuser IN (
							SELECT IdAppuser
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent IN (
									SELECT ISNULL(CASE 
												WHEN (VALUE LIKE '%-a-%')
													THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
												ELSE VALUE
												END, '')
									FROM @IdAgents
									)
								AND DefaultContext = 1
							)
						)
					)
				AND ISNULL(P.Active, 'Y') = 'Y'
				AND P.IdApprovalStatus IN (
					0
					,1
					,2
					)
				--AND P.IdDocumentType = @IdDocumentType  
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, P.DocumentName) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
			
			UNION ALL
			
			SELECT DISTINCT a.IdEmailTemplate AS IdDocument
				,a.IdListing
				,CAST(c.IdBaseTemplate AS VARCHAR(20))
				,20 AS IdDocumentType
				,a.Name AS DocumentName
				,''
				,ISNULL(a.DateModified, '') AS DateCreated
				,ISNULL(a.DateModified, '') AS DateModified
				,''
				,''
				,0
				,0
				,d.IdMkListingAutomation AS IdMkAutomationPackage
				,DATENAME(Month, d.DateCreated) + ' ' + DATENAME(day, d.DateCreated) + ', ' + DATENAME(year, d.DateCreated) + ' - ' + cma.AutomationType AS MkAutomationPackageName
				,''
				,ISNULL(a.PreviewImageUrl, '') AS PreviewImageUrl
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM [dbo].[EmailTemplate] a WITH (NOLOCK)
			INNER JOIN EmailTemplate_Listings b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
			INNER JOIN MkListingAutomation_Templates c ON a.IdEmailTemplate = c.IdTemplate
				AND c.TemplateType = 20
			INNER JOIN MkListingAutomation d ON c.IdMkListingAutomation = d.IdMkListingAutomation
			INNER JOIN Configuration_MkListingAutomation_AutomationType cma ON d.IdAutomationType = cma.IdAutomationType
			WHERE (',' + a.IdListing + ',') LIKE '%,' + @IdListing + ',%'
				AND IdEmailTemplateType = 25
				AND Active = 'Y'
				AND b.IdApprovalStatus IN (
					1
					,2
					)
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, a.Name) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END

			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				)
			SELECT IdDocument
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
			FROM #ListingMarketingAutomation
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), DateCreated, 120)
								ELSE CAST(IdDocument AS VARCHAR)
								END
					END DESC
		END
	END
	ELSE
	BEGIN
		IF @IdDocumentType = 10
			OR @IdDocumentType = 4
		BEGIN
			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdListing
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				)
			SELECT P.IdDocument
				,'' AS IdListing
				,ISNULL(P.IdDocumentTemplate, '') IdDocumentTemplate
				,ISNULL(P.IdDocumentType, 0) IdDocumentType
				,ISNULL(P.DocumentName, '') DocumentName
				,ISNULL(P.DocumentContent, '') DocumentContent
				,ISNULL(P.DateCreated, '') DateCreated
				,ISNULL(P.DateModified, '') DateModified
				,ISNULL(P.DocumentMetaData, '') DocumentMetaData
				,ISNULL(P.IdAppuser, 0) IdAppuser
				,P.IdApprovalStatus
				,P.IdApprovalStatus AS 'PrintApprovalStatus'
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(P.PreviewImageUrl, '') PreviewImageUrl
				,'Print-' + P.PublicAccessToken AS PublicAccessToken
			FROM [dbo].PrintDocuments P WITH (NOLOCK)
			LEFT JOIN [dbo].Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
			LEFT JOIN Appuser AP WITH (NOLOCK) ON P.IdAppuser = AP.IdAppUser
			LEFT JOIN [dbo].vw_AppUser_AppUserContexts AA ON AP.IdAppuser = AA.IdAppUser
				AND AA.DefaultContext = 1
			WHERE (
					P.IdAppuser = @IdAppUser
					OR @Adminuser = 1
					)
				AND ISNULL(P.Active, 'Y') = 'Y'
				AND LP.IdPrintDocument IS NULL
				AND AA.IdAccountGroup = @IdAccountGroup
				AND (
					AA.IdAccount = @IdAccount
					OR AA.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND P.IdDocumentType = @IdDocumentType
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, P.DocumentName) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), P.DateCreated, 120)
								ELSE CAST(P.IdDocument AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), P.DateCreated, 120)
								ELSE CAST(P.IdDocument AS VARCHAR)
								END
					END DESC
		END

		IF @IdDocumentType = 20
		BEGIN
			INSERT INTO @ListingDocumentsResults (
				IdDocument
				,IdListing
				,IdDocumentTemplate
				,IdDocumentType
				,DocumentName
				,DocumentContent
				,DateCreated
				,DateModified
				,DocumentMetaData
				,IdAppuser
				,IdApprovalStatus
				,PrintApprovalStatus
				,IdMkAutomationPackage
				,MkAutomationPackageName
				,CreatedBy
				,PreviewImageUrl
				,PublicAccessToken
				)
			SELECT a.IdEmailTemplate AS IdDocument
				,'' AS IdListing
				,'' AS IdDocumentTemplate
				,20 AS IdDocumentType
				,a.Name AS DocumentName
				,'' AS DocumentContent
				,ISNULL(a.DateModified, '') AS DateCreated
				,ISNULL(a.DateModified, '') AS DateModified
				,'' AS DocumentMetaData
				,'' AS IdAppuser
				,0 AS IdApprovalStatus
				,0 AS PrintApprovalStatus
				,0 AS IdMkAutomationPackage
				,'' AS MkAutomationPackageName
				,AP.FirstName + ' ' + AP.LastName AS CreatedBy
				,ISNULL(a.PreviewImageUrl, '') PreviewImageUrl
				,'Email-' + a.PublicAccessToken AS PublicAccessToken
			FROM [dbo].[EmailTemplate] a
			LEFT JOIN Appuser AP ON a.IdAppUser = AP.IdAppUser
			WHERE (
					a.IdAppUser = @IdAppuser
					OR @Adminuser = 1
					)
				AND IdEmailTemplateType = 26
				AND a.Active = 'Y'
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR a.IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN CONVERT(VARCHAR, a.Name) LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), a.DateModified, 120)
								ELSE CAST(a.IdEmailTemplate AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DateCreated'
									THEN CONVERT(CHAR(20), a.DateModified, 120)
								ELSE CAST(a.IdEmailTemplate AS VARCHAR)
								END
					END DESC
		END
	END

	IF (
			@IdDocumentType = 4
			OR @IdDocumentType = 10
			)
		AND ISNULL(@IdListing, '') <> ''
	BEGIN
		SELECT IdDocument
			,STUFF((
					SELECT ',' + b.IdListing
					FROM Listing_PrintDocuments b WITH (NOLOCK)
					WHERE b.IdPrintDocument = a.IdDocument
					FOR XML PATH('')
					), 1, 1, '') AS IdListing
			,IdDocumentTemplate = ISNULL(IdDocumentTemplate, '')
			,IdDocumentType = ISNULL(IdDocumentType, 0)
			,DocumentName = ISNULL(DocumentName, '')
			,DocumentContent = ISNULL(DocumentContent, '')
			,DateCreated = ISNULL(DateCreated, '')
			,DateModified = ISNULL(DateModified, '')
			,DocumentMetaData = ISNULL(DocumentMetaData, '')
			,IdAppuser = ISNULL(IdAppuser, 0)
			,IdApprovalStatus
			,PrintApprovalStatus
			,IdMkAutomationPackage
			,MkAutomationPackageName
			,CreatedBy = ISNULL(CreatedBy, '')
			,PreviewImageUrl
			,PublicAccessToken
			,(
				SELECT COUNT(*)
				FROM @ListingDocumentsResults
				) AS [TotalResults]
		FROM @ListingDocumentsResults a
		WHERE RowNo BETWEEN @RecordsFrom
				AND @RecordsTo
	END
	ELSE
	BEGIN
		SELECT IdDocument
			,IdListing
			,IdDocumentTemplate = ISNULL(IdDocumentTemplate, '')
			,IdDocumentType = ISNULL(IdDocumentType, 0)
			,DocumentName = ISNULL(DocumentName, '')
			,DocumentContent = ISNULL(DocumentContent, '')
			,DateCreated = ISNULL(DateCreated, '')
			,DateModified = ISNULL(DateModified, '')
			,DocumentMetaData = ISNULL(DocumentMetaData, '')
			,IdAppuser = ISNULL(IdAppuser, 0)
			,IdApprovalStatus
			,PrintApprovalStatus
			,IdMkAutomationPackage
			,MkAutomationPackageName
			,PreviewImageUrl
			,CreatedBy = ISNULL(CreatedBy, '')
			,PublicAccessToken
			,(
				SELECT COUNT(*)
				FROM @ListingDocumentsResults
				) AS [TotalResults]
		FROM @ListingDocumentsResults a
		WHERE RowNo BETWEEN @RecordsFrom
				AND @RecordsTo
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Listing_GetListingDocument
	TO [crm]