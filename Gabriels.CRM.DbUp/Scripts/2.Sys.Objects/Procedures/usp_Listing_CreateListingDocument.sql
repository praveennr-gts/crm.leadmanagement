SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_CreateListingDocument] --'618-l-936-7116082','000',10,'Test Name','Test Content','Test meta data',10020,NULL,1
	@IdListing VARCHAR(500) = NULL
	,@IdDocumentTemplate VARCHAR(20) = NULL
	,@IdDocumentType INT = NULL
	,---- description: 10 for print, 20 for email
	@DocumentName VARCHAR(500) = NULL
	,@DocumentContent VARCHAR(MAX) = NULL
	,@DocumentMetaData VARCHAR(MAX) = NULL
	,@IdAppUserContext INT = NULL
	,@NoOfPages INT = NULL
	,@ReturnResult BIT = 1
	,@SocialMediaShareImageUrl VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdPrintTDocument INT
		,@IdApprovalStatus INT = 2
		,@IdWebsite INT
		,@IdAppuser INT

	SET @IdAppuser = (
			SELECT IdAppuser
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @IdAppUserContext
			)

	SELECT @IdWebsite = a.IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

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
		,SocialMediaShareImageUrl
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
		,@SocialMediaShareImageUrl
		)

	SET @IdPrintTDocument = SCOPE_IDENTITY()

	IF ISNULL(@IdListing, '') <> ''
	BEGIN
		INSERT INTO Listing_PrintDocuments (
			IdPrintDocument
			,IdListing
			)
		SELECT @IdPrintTDocument
			,a.Value
		FROM dbo.Split(@IdListing, ',') a
		WHERE ISNULL(a.Value, '') <> ''
	END

	IF @IdListing LIKE '533%'
	BEGIN
		EXEC usp_Custom_Warburg_SubmitListingDocumentForReview @IdPrintTDocument
	END

	IF @IdDocumentType = 10
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = NULL
			,@TemplateType = 0
	ELSE IF @IdDocumentType = 110
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = NULL
			,@TemplateType = 1
	ELSE IF @IdDocumentType = 3
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = NULL
			,@TemplateType = 3

	IF @ReturnResult = 1
		SELECT @IdPrintTDocument AS IdDocument

	RETURN @IdPrintTDocument
END

GO

GRANT EXEC
	ON [dbo].usp_Listing_CreateListingDocument
	TO [crm]