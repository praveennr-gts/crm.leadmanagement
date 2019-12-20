SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetEmailTemplateForPreviewImageGeneration') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetEmailTemplateForPreviewImageGeneration
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetEmailTemplateForPreviewImageGeneration]
AS
BEGIN

	SELECT TOP 20 IdEmailTemplate,
		IdEmailTemplateType,
		IdAccount,
		IdAccountGroup,
		AuthenticationToken = (
			-- when app user exists, use that to get authentication token
			CASE WHEN IdAppUser IS NOT NULL THEN (SELECT TOP 1 AuthenticationToken FROM AppUser b WHERE b.IdAppUser = IdAppUser)
			-- otherwise, get it based on account and user type
			ELSE (SELECT TOP 1 MIN(AuthenticationToken)
						FROM AppUser b
						WHERE b.RecordType IN (3,4) AND b.Active = 'Y'
								AND b.IdAccount = IdAccount AND b.IdAccountGroup = IdAccountGroup
						GROUP BY IdAccount, IdAccountGroup
			) END
		),
		Name,
		DefaultCC,
		DefaultBCC,
		Subject,
		Body,
		CreatedBy,
		DateModified,
		Active,
		PreviewImageUrl,
		ShouldGeneratePreviewImage,
		ISNULL(useTemplateStudio,'N') AS 'useTemplateStudio'
	FROM dbo.EmailTemplate
	WHERE ShouldGeneratePreviewImage = 'Y'  


END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetEmailTemplateForPreviewImageGeneration
	TO [crm]

