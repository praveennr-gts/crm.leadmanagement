SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_GetSavedDocument') IS NOT NULL
	DROP PROCEDURE usp_AQ_GetSavedDocument
GO

CREATE PROCEDURE [dbo].[usp_AQ_GetSavedDocument]
	---@IdListing VARCHAR(30),
	@IdTask INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdDocumentType INT
		,@IdListingDocument INT
		,@CreatedBy INT
		,@IdAgent VARCHAR(30)
		,@AgentName VARCHAR(300)
		,@IdWebsite INT
		,@IdAccountGroup INT
		,@IdAccount INT = 0

	SELECT @IdDocumentType = a.IdDocumentType
		,@IdListingDocument = a.IdListingDocument
		,@CreatedBy = b.CreatedBy
		,@IdWebsite = b.IdWebsite
	FROM ApprovalQueue_Tasks a
	INNER JOIN Project_Tasks b ON a.IdTask = b.IdTask
	WHERE a.IdTask = @IdTask

	SELECT @IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

	SELECT @IdAccount = IdAccountPrimary
	FROM Configuration_WebsitePrimaryAccount WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

	SELECT @IdAgent = CASE 
			WHEN RecordType = 3
				THEN ''
			ELSE IdRecord
			END
		,@AgentName = FirstName + ' ' + LastName
	FROM AppUser
	WHERE IdAppUser = @CreatedBy

	IF @IdDocumentType = 1
		SELECT DISTINCT IdDocument
			,b.IdListing
			,IdDocumentTemplate = ISNULL(IdDocumentTemplate, '')
			,IdDocumentType = ISNULL(IdDocumentType, 0)
			,DocumentName = ISNULL(DocumentName, '')
			,DocumentContent = ISNULL(DocumentContent, '')
			,DateCreated = dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, ISNULL(DateCreated, ''), NULL)
			,DateModified = dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, ISNULL(DateModified, ''), NULL)
			,DocumentMetaData = ISNULL(DocumentMetaData, '')
			,IdAppuser = ISNULL(IdAppuser, 0)
			,IdApprovalStatus
			,IdAgent = @IdAgent
			,AgentName = @AgentName
			,1 AS DocumentRequestType
		FROM [dbo].PrintDocuments a
		INNER JOIN Listing_PrintDocuments b ON a.IdDocument = b.IdPrintDocument
		WHERE ---b.IdListing = @IdListing
			ISNULL(Active, 'Y') = 'Y'
			AND a.IdDocument = @IdListingDocument
	ELSE IF @IdDocumentType = 2
		SELECT a.*
			,b.IdListingDocument AS IdEmailTemplate
			,c.IdEmailTemplateType
			,IdAgent = @IdAgent
			,AgentName = @AgentName
			,2 AS DocumentRequestType
		FROM ApprovalQueue_Tasks_EmailDetails a
		INNER JOIN ApprovalQueue_Tasks b ON a.idtask = b.idtask
		INNER JOIN EmailTemplate c ON b.IdListingDocument = c.IdEmailTemplate
		WHERE a.IdTask = @IdTask
END
GO

GRANT EXEC
	ON [dbo].[usp_AQ_GetSavedDocument]
	TO [crm]