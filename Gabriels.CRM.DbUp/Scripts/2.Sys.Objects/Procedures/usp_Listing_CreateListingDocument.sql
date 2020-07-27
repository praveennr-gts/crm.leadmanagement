SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreateListingDocument') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreateListingDocument
GO

CREATE PROCEDURE [dbo].[usp_Listing_CreateListingDocument] @IdListing VARCHAR(500)
	,@IdDocumentTemplate VARCHAR(20) = NULL
	,@IdDocumentType INT = NULL
	,---- description: 10 for print, 20 for email
	@DocumentName VARCHAR(500) = NULL
	,@DocumentContent VARCHAR(MAX) = NULL
	,@DocumentMetaData VARCHAR(MAX) = NULL
	,@IdAppuser INT = NULL
	,@NoOfPages INT = NULL
	,@ReturnResult BIT = 1
AS
BEGIN
	DECLARE @IdPrintTDocument INT
		,@IdApprovalStatus INT = 2
		,@IdWebsite INT

	SELECT @IdWebsite = a.IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN Appuser b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppuser

	SELECT @IdApprovalStatus = IdApprovalStatus
	FROM Configuration_ListingDocumentCreationApprovalStatus
	WHERE IdWebsite = @IdWebsite

	INSERT INTO dbo.[PrintDocuments] (
		IdDocumentTemplate
		,IdDocumentType
		,DocumentName
		,DocumentContent
		,DateCreated
		,DateModified
		,DocumentMetaData
		,IdAppuser
		,Active
		,NoOfPages
		,IdApprovalStatus
		)
	VALUES (
		@IdDocumentTemplate
		,@IdDocumentType
		,@DocumentName
		,@DocumentContent
		,GETDATE()
		,GETDATE()
		,@DocumentMetaData
		,@IdAppuser
		,'Y'
		,@NoOfPages
		,@IdApprovalStatus
		)

	SET @IdPrintTDocument = SCOPE_IDENTITY()

	INSERT INTO Listing_PrintDocuments (
		IdPrintDocument
		,IdListing
		)
	SELECT @IdPrintTDocument
		,a.Value
	FROM dbo.Split(@IdListing, ',') a
	WHERE ISNULL(a.Value, '') <> ''

	IF @IdListing LIKE '533%'
	BEGIN
		EXEC usp_Custom_Warburg_SubmitListingDocumentForReview @IdPrintTDocument
	END

	IF @IdDocumentType = 10
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 0
	ELSE IF @IdDocumentType = 110
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 1
	ELSE IF @IdDocumentType = 3
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 3
	
	IF @ReturnResult = 1
	SELECT @IdPrintTDocument AS IdDocument

	Return @IdPrintTDocument

END

GO

GRANT EXEC
	ON [dbo].usp_Listing_CreateListingDocument
	TO [crm]