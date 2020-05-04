SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetTemplateForPreviewImageGeneration') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetTemplateForPreviewImageGeneration
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetTemplateForPreviewImageGeneration]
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
								FROM AppUser b
								WHERE b.RecordType IN (
										3
										,4
										)
									AND b.Active = 'Y'
									AND b.IdAccount = IdAccount
									AND b.IdAccountGroup = IdAccountGroup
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