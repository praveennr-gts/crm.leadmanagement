SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetListingDocument') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetListingDocument
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetListingDocument] @IdListing VARCHAR(50)
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Recordtype INT
		,@Adminuser BIT = 0

	SET @Recordtype = (
			SELECT RecordType
			FROM Appuser
			WHERE IdAppUser = @IdAppUser
			)

	IF (@Recordtype > 2)
	BEGIN
		SET @Adminuser = 1
	END;

	WITH CTE
	AS (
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
			,'' AS IdMkAutomationPackage
			,'' AS MkAutomationPackageName
		FROM [dbo].PrintDocuments P WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
		LEFT JOIN MkListingAutomation_Templates c ON P.IdDocument = c.IdEmailTemplate
			AND c.TemplateType = 10
		WHERE LP.IdListing = @IdListing
			AND (
				P.IdAppuser = @IdAppUser
				OR @Adminuser = 1
				)
			AND ISNULL(P.Active, 'Y') = 'Y'
			AND P.IdApprovalStatus IN (
				0
				,1
				,2
				)
			AND c.IdMkListingAutomation IS NULL
		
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
			,d.IdMkListingAutomation AS IdMkAutomationPackage
			,DATENAME(Month, d.DateCreated) + ' ' + DATENAME(day, d.DateCreated) + ', ' + DATENAME(year, d.DateCreated) + ' - ' + cma.AutomationType AS MkAutomationPackageName
		FROM [dbo].PrintDocuments P WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments LP WITH (NOLOCK) ON LP.IdPrintDocument = P.IdDocument
		INNER JOIN MkListingAutomation_Templates c ON P.IdDocument = c.IdEmailTemplate
			AND c.TemplateType = 10
		INNER JOIN MkListingAutomation d ON c.IdMkListingAutomation = d.IdMkListingAutomation
		INNER JOIN Configuration_MkListingAutomation_AutomationType cma ON d.IdAutomationType = cma.IdAutomationType
		WHERE LP.IdListing = @IdListing
			AND (
				P.IdAppuser = @IdAppUser
				OR @Adminuser = 1
				)
			AND ISNULL(P.Active, 'Y') = 'Y'
			AND P.IdApprovalStatus IN (
				0
				,1
				,2
				)
		)
	SELECT DISTINCT IdDocument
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
		,IdMkAutomationPackage
		,MkAutomationPackageName
	FROM CTE a WITH (NOLOCK)
	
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
		,'' AS IdMkAutomationPackage
		,'' AS MkAutomationPackageName
	FROM [dbo].[EmailTemplate] a WITH (NOLOCK)
	INNER JOIN EmailTemplate_Listings b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
	LEFT JOIN MkListingAutomation_Templates c ON a.IdEmailTemplate = c.IdEmailTemplate
		AND c.TemplateType = 20
	WHERE (',' + a.IdListing + ',') LIKE '%,' + @IdListing + ',%'
		AND (
			a.IdAppUser = @IdAppuser
			OR @Adminuser = 1
			)
		AND IdEmailTemplateType = 25
		AND Active = 'Y'
		AND b.IdApprovalStatus IN (
			1
			,2
			)
		AND c.IdEmailTemplate IS NULL
	
	UNION ALL
	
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
		,'' AS IdMkAutomationPackage
		,'' AS MkAutomationPackageName
	FROM PropertyMarketing_Packages_ListingDocuments a1 WITH (NOLOCK)
	INNER JOIN Project_Tasks b1 WITH (NOLOCK) ON a1.IdTask = b1.IdTask
	WHERE (',' + IdListing + ',') LIKE '%,' + @IdListing + ',%'
		AND (
			b1.CreatedBy = @IdAppuser
			OR @Adminuser = 1
			)
	
	UNION ALL
	
	SELECT DISTINCT a.IdEmailTemplate AS IdDocument
		,a.IdListing
		,c.IdBaseTemplate
		,20 AS IdDocumentType
		,a.Name AS DocumentName
		,''
		,ISNULL(a.DateModified, '') AS DateCreated
		,ISNULL(a.DateModified, '') AS DateModified
		,''
		,''
		,0
		,d.IdMkListingAutomation AS IdMkAutomationPackage
		,DATENAME(Month, d.DateCreated) + ' ' + DATENAME(day, d.DateCreated) + ', ' + DATENAME(year, d.DateCreated) + ' - ' + cma.AutomationType AS MkAutomationPackageName
	FROM [dbo].[EmailTemplate] a WITH (NOLOCK)
	INNER JOIN EmailTemplate_Listings b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
	INNER JOIN MkListingAutomation_Templates c ON a.IdEmailTemplate = c.IdEmailTemplate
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
END


GRANT EXEC
	ON [dbo].usp_Listing_GetListingDocument
	TO [crm]