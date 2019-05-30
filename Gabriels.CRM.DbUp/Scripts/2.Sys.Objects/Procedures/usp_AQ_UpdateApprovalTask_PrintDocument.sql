SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_UpdateApprovalTask_PrintDocument') IS NOT NULL
	DROP PROCEDURE usp_AQ_UpdateApprovalTask_PrintDocument
GO

CREATE PROCEDURE [dbo].[usp_AQ_UpdateApprovalTask_PrintDocument] @UpdatedBy INT
	,@IdListing VARCHAR(500)
	,@OrderTitle VARCHAR(64)
	,@OrderDescription VARCHAR(255)
	,@FileType VARCHAR(10)
	,@NumberOfPages INT
	,@DueDate DATETIME = NULL
	,@IdDocumentTemplate VARCHAR(20)
	,@IdDocumentType INT
	,@DocumentName VARCHAR(500)
	,@DocumentContent VARCHAR(MAX)
	,@DocumentMetaData VARCHAR(MAX)
	,@Address VARCHAR(MAX)
	,@IdTask INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdListingDocument INT
		,@RecordType INT

	SELECT @RecordType = RecordType
	FROM AppUser
	WHERE IdAppUser = @UpdatedBy

	SELECT @IdListingDocument = IdListingDocument
	FROM ApprovalQueue_Tasks
	WHERE IdTask = @IdTask

	UPDATE PrintDocuments
	SET IdDocumentTemplate = ISNULL(@IdDocumentTemplate, IdDocumentTemplate)
		,IdDocumentType = ISNULL(@IdDocumentType, IdDocumentType)
		,DocumentName = ISNULL(@DocumentName, DocumentName)
		,DocumentContent = ISNULL(@DocumentContent, DocumentContent)
		,DocumentMetaData = ISNULL(@DocumentMetaData, DocumentMetaData)
	WHERE IdDocument = @IdListingDocument
		AND (
			IdAppUser = @UpdatedBy
			OR @RecordType > 2
			)

	IF @IdDocumentType = 10
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @UpdatedBy
			,@IdTemplate = NULL
			,@TemplateType = 0
	END
	ELSE IF @IdDocumentType = 110
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @UpdatedBy
			,@IdTemplate = NULL
			,@TemplateType = 1
	END
	ELSE IF @IdDocumentType = 3
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @UpdatedBy
			,@IdTemplate = NULL
			,@TemplateType = 3
	END
END

GRANT EXEC
	ON [dbo].usp_AQ_UpdateApprovalTask_PrintDocument
	TO [crm]