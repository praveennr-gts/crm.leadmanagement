SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_UpdateListingDocument] --2514,'000',10,'Test update Name','Test update Content','Test update meta data',8696,NULL
	@IdDocument INT
	,@IdDocumentTemplate VARCHAR(20) = NULL
	,@IdDocumentType INT = NULL
	,@DocumentName VARCHAR(500) = NULL
	,@DocumentContent VARCHAR(MAX) = NULL
	,@DocumentMetaData VARCHAR(MAX) = NULL
	,@IdAppuser INT = NULL
	,@AuthenticationToken VARCHAR(MAX) = NULL
	,@SocialMediaShareImageUrl VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @RecordType INT
	DECLARE @PrevDocumentName VARCHAR(500)

	IF (ISNULL(@IdAppuser, '') = '')
	BEGIN
		SELECT @IdAppuser = IdAppuser
		FROM AppUser
		WHERE AuthenticationToken = @AuthenticationToken
	END

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppuser
		AND DefaultContext = 1

	SELECT @PrevDocumentName = DocumentName
	FROM PrintDocuments
	WHERE IdDocument = @IdDocument
		AND (
			IdAppuser = @IdAppuser
			OR @RecordType >= 3
			)

	UPDATE dbo.PrintDocuments
	SET IdDocumentTemplate = ISNULL(@IdDocumentTemplate, IdDocumentTemplate)
		,IdDocumentType = ISNULL(@IdDocumentType, IdDocumentType)
		,DocumentName = CASE 
			WHEN ISNULL(@DocumentName, '') = ''
				THEN DocumentName
			ELSE @DocumentName
			END
		,DocumentContent = ISNULL(@DocumentContent, DocumentContent)
		,DocumentMetaData = ISNULL(@DocumentMetaData, DocumentMetaData)
		,DateModified = GETDATE()
		,SocialMediaShareImageUrl = ISNULL(@SocialMediaShareImageUrl, SocialMediaShareImageUrl)
	WHERE IdDocument = @IdDocument
		AND (
			IdAppuser = @IdAppuser
			OR @RecordType >= 3
			)

	IF ISNULL(@DocumentName, '') <> ''
		AND @DocumentName <> @PrevDocumentName
	BEGIN
		UPDATE AQTP
		SET AQTP.OrderTitle = @DocumentName
		FROM ApprovalQueue_Tasks AQT
		INNER JOIN ApprovalQueue_Tasks_PrintDocumentDetails AQTP ON AQT.IdTask = AQTP.IdTask
		WHERE AQT.IdListingDocument = @IdDocument

		UPDATE PT
		SET [Description] = REPLACE([Description], @PrevDocumentName, @DocumentName)
		FROM ApprovalQueue_Tasks AQT
		INNER JOIN Project_Tasks PT ON AQT.IdTask = PT.IdTask
		WHERE AQT.IdListingDocument = @IdDocument
	END

	IF @IdDocumentType = 10
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = @IdDocument
			,@TemplateType = 0
	ELSE IF @IdDocumentType = 110
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = @IdDocument
			,@TemplateType = 1
	ELSE IF @IdDocumentType = 3
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = @IdDocument
			,@TemplateType = 3
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_UpdateListingDocument
	TO [crm]