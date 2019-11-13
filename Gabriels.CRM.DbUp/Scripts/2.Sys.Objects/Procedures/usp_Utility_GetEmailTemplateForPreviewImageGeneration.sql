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
	--  RETURN;
	
	SELECT top 20 IdEmailTemplate ,
	        IdEmailTemplateType ,
	        a.IdAccount ,
	        a.IdAccountGroup ,
	        b.AuthenticationToken,
	        Name ,
	        DefaultCC ,
	        DefaultBCC ,
	        Subject ,
	        Body ,
	        CreatedBy ,
	        DateModified ,
	        a.Active ,
	        PreviewImageUrl ,
	        ShouldGeneratePreviewImage,
			ISNULL(useTemplateStudio,'N') as 'useTemplateStudio'
	FROM dbo.EmailTemplate a
	LEFT JOIN (SELECT IdAccount, IdAccountGroup, MIN(AuthenticationToken) AS AuthenticationToken
				FROM AppUser b
				WHERE b.RecordType IN (3,4) AND b.Active = 'Y'
				GROUP BY IdAccount, IdAccountGroup
				) b
		ON a.IdAccount = b.IdAccount AND a.IdAccountGroup = b.IdAccountGroup
	WHERE ShouldGeneratePreviewImage = 'Y'
	--AND (Body NOT LIKE '%chrome-extension://%' AND Body NOT LIKE '%mailto:%')

/*
	SELECT IdEmailTemplate ,
	        IdEmailTemplateType ,
	        a.IdAccount ,
	        a.IdAccountGroup ,
	        b.AuthenticationToken,
	        Name ,
	        DefaultCC ,
	        DefaultBCC ,
	        Subject ,
	        Body ,
	        CreatedBy ,
	        DateModified ,
	        a.Active ,
	        PreviewImageUrl ,
	        ShouldGeneratePreviewImage
	FROM dbo.EmailTemplate a
	LEFT JOIN (SELECT *, ROW_NUMBER() OVER (PARTITION BY IdAccount, IdAccountGroup ORDER BY AuthenticationToken) AS RowNum
				FROM AppUser b
				WHERE b.RecordType IN (3,4) AND b.Active = 'Y'
				) b
		ON a.IdAccount = b.IdAccount AND a.IdAccountGroup = b.IdAccountGroup
	WHERE ShouldGeneratePreviewImage = 'Y'
		AND b.RowNum = 1
*/

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetEmailTemplateForPreviewImageGeneration
	TO [crm]

