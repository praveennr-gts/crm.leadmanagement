SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Utility_GetEmailTemplateForPreviewImageGeneration]
AS
BEGIN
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
	LEFT JOIN vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
		AND 1 = CASE 
			WHEN b.ActiveContext = 1
				THEN 1
			ELSE DefaultContext
			END
	LEFT JOIN (
		SELECT TOP 1 IdAppUserContext
			,IdAccountGroup
			,IdAccount
		FROM [vw_AppUser_AppUserContexts]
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
		) c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE ShouldGeneratePreviewImage = 'Y'
		AND a.Active = 'Y'
		AND ISNULL(Body, '') <> ''
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetEmailTemplateForPreviewImageGeneration
	TO [crm]