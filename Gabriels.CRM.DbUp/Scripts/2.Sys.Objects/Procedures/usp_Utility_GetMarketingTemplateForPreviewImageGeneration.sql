SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_GetMarketingTemplateForPreviewImageGeneration]
AS
BEGIN
		;

	WITH CTE
	AS (
		SELECT IdAppUserContext
			,IdAccount
			,IdAccountGroup
			,ROW_NUMBER() OVER (
				PARTITION BY IdAccount
				,IdAccountGroup ORDER BY IdAppUserContext
				) RowNumber
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE RecordType IN (
				3
				,4
				)
			AND Active = 'Y'
			AND 1 = CASE 
				WHEN ActiveContext = 1
					THEN 1
				ELSE DefaultContext
				END
		)
	SELECT TOP 20 IdEmailTemplate AS IdMarketingTemplate
		,20 AS IdDocumentType
		,IdEmailTemplateType
		,a.IdAccount
		,a.IdAccountGroup
		,IdAppUserContext = ISNULL(b.IdAppUserContext, c.IdAppUserContext)
		,Name
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,CreatedBy
		,DateModified
		,a.Active
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
	FROM dbo.EmailTemplate a
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
		AND 1 = CASE 
			WHEN b.ActiveContext = 1
				THEN 1
			ELSE DefaultContext
			END
	LEFT JOIN CTE c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND RowNumber = 1
	WHERE ShouldGeneratePreviewImage = 'Y'
		AND a.Active = 'Y'
		AND ISNULL(Body, '') <> ''
	
	UNION
	
	SELECT TOP 20 IdDocument
		,p.IdDocumentType
		,0
		,ac.IdAccount
		,ac.IdAccountGroup
		,ac.IdAppUserContext
		,p.DocumentName
		,''
		,''
		,''
		,p.DocumentContent
		,ac.IdAgent
		,p.DateModified
		,p.Active
		,p.PreviewImageUrl
		,p.ShouldGeneratePreviewImage
		,'Y'
	FROM PrintDocuments p
	INNER JOIN vw_AppUser_AppUserContexts ac ON p.IdAppuser = ac.IdAppUser
		AND 1 = CASE 
			WHEN ac.ActiveContext = 1
				THEN 1
			ELSE ac.DefaultContext
			END
	WHERE p.ShouldGeneratePreviewImage = 'Y'
		AND p.Active = 'Y'
		AND ISNULL(DocumentContent, '') <> ''
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetMarketingTemplateForPreviewImageGeneration
	TO [crm]