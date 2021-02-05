SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetEmailTemplateForPreviewImageGeneration]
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
	SELECT TOP 20 IdEmailTemplate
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
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetEmailTemplateForPreviewImageGeneration
	TO [crm]