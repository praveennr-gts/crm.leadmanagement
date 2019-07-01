SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_AddApprovalTask_PrintDocument') IS NOT NULL
	DROP PROCEDURE usp_AQ_AddApprovalTask_PrintDocument
GO

CREATE PROCEDURE [dbo].[usp_AQ_AddApprovalTask_PrintDocument] @IdAppUser INT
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
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@RecordType INT
		,@IdPrintDocument INT
		,@Assignee INT
		,@IdTask INT
		,@CreationDescription VARCHAR(max)
		,@IdWebsite INT
		,@IdTaskType INT
		,@TaskTitle VARCHAR(500)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdRecord
		,@RecordType = RecordType
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	INSERT INTO PrintDocuments (
		IdDocumentTemplate
		,IdDocumentType
		,DocumentName
		,DocumentContent
		,DateCreated
		,DocumentMetaData
		,IdAppuser
		,Active
		,IdApprovalStatus
		) --,NoOfPages)
	SELECT @IdDocumentTemplate
		,@IdDocumentType
		,@DocumentName
		,@DocumentContent
		,getdate()
		,@DocumentMetaData
		,@IdAppUser
		,'Y'
		,1 ---,@NumberOfPages

	SET @IdPrintDocument = SCOPE_IDENTITY()

	INSERT INTO Listing_PrintDocuments (
		IdPrintDocument
		,IdListing
		)
	SELECT @IdPrintDocument
		,@IdListing

	EXEC @Assignee = [usp_AQ_GetApproverIdAppUser] @IdAppuser = @IdAppUser
		,@IdDocumentType = 1	

	SELECT @IdTaskType = IdProjectTaskType
		,@TaskTitle = NAME
	FROM Project_TaskTypes
	WHERE IdWebsite = @IdWebSite
		AND NAME LIKE '%Approval Queue - Print Document%'
		
	SET @CreationDescription = @TaskTitle + '<br\>
							<dl> 
							<dt>Date:</dt><dd>' + convert(VARCHAR, Convert(DATE, getdate())) + '</dd>
							<dt>Document Name:</dt><dd>' + @DocumentName + '</dd>
							 <dt>Document Type:</dt><dt></dt><dd>Pdf</dd>
							 <dt>Number of Pages:</dt><dd>' + Convert(VARCHAR, @NumberOfPages) + '</dd>
							 </dl>'

	EXEC @IdTask = [usp_Project_CreateTask] @IdListing = @IdListing
		,@Title = @TaskTitle
		,@Description = @CreationDescription
		,@CreatedBy = @IdAppUser
		,@Assignee = @Assignee
		,@DueDate = @DueDate
		,@Address = @Address
		,@IdTaskType = @IdTaskType
		,@Reporter = @IdAppUser
		,@Type = NULL

	INSERT INTO ApprovalQueue_Tasks (
		IdTask
		,IdListing
		,IdDocumentType
		,IdListingDocument
		,IdOffice
		)
	SELECT @IdTask
		,@IdListing
		,1
		,@IdPrintDocument
		,@IdAccount

	INSERT INTO ApprovalQueue_Tasks_PrintDocumentDetails (
		IdTask
		,OrderTitle
		,OrderDescription
		,FileType
		,NumberOfPages
		)
	SELECT @IdTask
		,@OrderTitle
		,@OrderDescription
		,@FileType
		,@NumberOfPages

	IF @IdDocumentType = 10
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 0
	END
	ELSE IF @IdDocumentType = 110
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 1
	END
	ELSE IF @IdDocumentType = 3
	BEGIN
		EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
			,@IdTemplate = NULL
			,@TemplateType = 3
	END

	SELECT @IdTask AS IdTask
END
GO

GRANT EXEC
	ON [dbo].usp_AQ_AddApprovalTask_PrintDocument
	TO [crm]