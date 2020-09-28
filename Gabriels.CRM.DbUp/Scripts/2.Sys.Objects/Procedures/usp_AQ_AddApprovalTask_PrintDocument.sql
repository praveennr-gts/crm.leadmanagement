SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_AddApprovalTask_PrintDocument') IS NOT NULL
	DROP PROCEDURE usp_AQ_AddApprovalTask_PrintDocument
GO

CREATE PROCEDURE [dbo].[usp_AQ_AddApprovalTask_PrintDocument] @IdAppUser INT
	,@IdPrintDocument INT
	,@OrderTitle VARCHAR(64)
	,@OrderDescription VARCHAR(255)
	,@FileType VARCHAR(10)
	,@NumberOfPages INT
	,@DueDate DATETIME = NULL
	,@Address VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@RecordType INT
		,@Assignee INT
		,@IdTask INT
		,@CreationDescription VARCHAR(max)
		,@IdWebsite INT
		,@IdTaskType INT
		,@TaskTitle VARCHAR(500)
		,@IdListing VARCHAR(500)
		,@DocumentName VARCHAR(500)		

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)		
		,@RecordType = RecordType
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser_Contexts
	WHERE IdAppUser =  @IdAppUser AND IsActive = 1

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	SELECT @IdListing = IdListing
	FROM dbo.Listing_PrintDocuments WITH (NOLOCK)
	WHERE IdPrintDocument = @IdPrintDocument

	SELECT @DocumentName = DocumentName
	FROM dbo.PrintDocuments WITH (NOLOCK)
	WHERE IdDocument = @IdPrintDocument

	UPDATE dbo.PrintDocuments
	SET IdApprovalStatus = 1
	WHERE IdDocument = @IdPrintDocument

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

	SELECT @IdTask AS IdTask
END
GO

GRANT EXEC
	ON [dbo].usp_AQ_AddApprovalTask_PrintDocument
	TO [crm]