SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateTemplatePreviewImage') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdateTemplatePreviewImage
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateTemplatePreviewImage] @IdTemplate INT
	,@PreviewImageUrl VARCHAR(500)
	,@ShouldAppendFileServiceUrl CHAR(1) = 'Y'
AS
BEGIN
	DECLARE @FileServiceUrl VARCHAR(500)

	SELECT @FileServiceUrl = CASE 
			WHEN @ShouldAppendFileServiceUrl = 'Y'
				THEN dbo.udf_CRM_GetEnvironmentVariable('FileServiceUrl')
			ELSE ''
			END

	UPDATE dbo.Templates
	SET PreviewImageUrl = @FileServiceUrl + @PreviewImageUrl
		,ShouldGeneratePreviewImage = 0
	WHERE IdTemplate = @IdTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateTemplatePreviewImage
	TO [crm]