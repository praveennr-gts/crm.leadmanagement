SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_UpdateMarketingTemplatePreviewImage] @IdMarketingTemplate INT
	,@PreviewImageUrl VARCHAR(500)
	,@ShouldAppendFileServiceUrl CHAR(1) = 'Y'
	,@IdDocumentType INT = NULL
AS
BEGIN
	DECLARE @FileServiceUrl VARCHAR(500)

	SELECT @FileServiceUrl = CASE 
			WHEN @ShouldAppendFileServiceUrl = 'Y'
				THEN dbo.udf_CRM_GetEnvironmentVariable('FileServiceUrl')
			ELSE ''
			END

	IF @IdDocumentType = 20
		UPDATE dbo.EmailTemplate
		SET PreviewImageUrl = @FileServiceUrl + @PreviewImageUrl
			,ShouldGeneratePreviewImage = 'N'
		WHERE IdEmailTemplate = @IdMarketingTemplate

	IF @IdDocumentType = 10
		OR @IdDocumentType = 4
		UPDATE dbo.PrintDocuments
		SET PreviewImageUrl = @FileServiceUrl + @PreviewImageUrl
			,ShouldGeneratePreviewImage = 'N'
		WHERE IdDocument = @IdMarketingTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateMarketingTemplatePreviewImage
	TO [crm]