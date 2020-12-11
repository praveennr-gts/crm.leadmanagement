SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetTemplateForPreviewImageGeneration]
AS
BEGIN
	SELECT TOP 20 IdTemplate
		,IdAppUser = (
			-- when app user exists, use that to get authentication token
			CASE 
				WHEN CreatedBy IS NOT NULL
					THEN CreatedBy
				ELSE CASE 
						WHEN UpdatedBy IS NOT NULL
							THEN UpdatedBy
						ELSE (
								SELECT TOP 1 MIN(IdAppUser)
								FROM dbo.vw_AppUser_AppUserContexts b
								WHERE b.RecordType IN (
										3
										,4
										)
									AND b.Active = 'Y'
									AND b.IdAccount = IdAccount
									AND b.IdAccountGroup = IdAccountGroup
									AND b.DefaultContext = 1
								GROUP BY IdAccount
									,IdAccountGroup
								)
						END
				END
			)
		,Name
		,CreatedBy
		,TemplatePath
		,Content
		,DateUpdated
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ForPrint
		,ForEmail
		,IsPredefined
		,DocumentMetaData
	FROM dbo.Templates
	WHERE ShouldGeneratePreviewImage = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetTemplateForPreviewImageGeneration
	TO [crm]