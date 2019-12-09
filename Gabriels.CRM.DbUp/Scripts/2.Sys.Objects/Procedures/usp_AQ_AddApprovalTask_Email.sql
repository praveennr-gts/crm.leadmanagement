SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_AddApprovalTask_Email') IS NOT NULL
	DROP PROCEDURE usp_AQ_AddApprovalTask_Email
GO

CREATE PROCEDURE [dbo].[usp_AQ_AddApprovalTask_Email] @IdAppUser INT
	,@DueDate DATETIME = NULL
	,@IdContacts VARCHAR(max)
	,@IdStatusGroups VARCHAR(max)
	,@IdTagGroups VARCHAR(max)
	,@IdLeadTypeGroups VARCHAR(max)
	,@IncludeChildrenContactsOnly CHAR(1) = 'N'
	,@AuthenticationToken VARCHAR(500)
	,@IdCampaign INT = 0
	,@ActivityComments AS VARCHAR(MAX) = ''
	,@Subject VARCHAR(200)
	,@body VARCHAR(max)
	,@FromAddress VARCHAR(500)
	,@CCAddress VARCHAR(500)
	,@BccAddress VARCHAR(500)
	,@ReplyToAddress VARCHAR(500) = ''
	,@IdRecords VARCHAR(MAX) = ''
	,@ScheduledDateTime DATETIME = NULL
	,@IdDripMarketingWorkflowTask INT = NULL
	,@ProcessStatus INT = NULL
	,@IdEmailTemplate INT = 0
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@RecordType INT
		,@Assignee INT
		,@IdTask INT
		,@IdListing VARCHAR(500) = NULL
		,@TemplateName VARCHAR(255)
		,@IdEmailTemplateGroup INT
		,@IsShared CHAR(1)
		,@UseTemplateStudio CHAR(1)
		,@Address NVARCHAR(500)
		,@CreationDescription VARCHAR(max)
		,@NoOfPages INT
		,@IdWebSite INT
		,@IdTaskType INT
		,@TaskTitle VARCHAR(500)

	SELECT @IdWebSite = a.IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @IdTaskType = IdProjectTaskType
		,@TaskTitle = NAME
	FROM Project_TaskTypes
	WHERE IdWebsite = @IdWebSite
		AND NAME LIKE '%Approval Queue - Eblast%'

	IF @IdEmailTemplate > 0
	BEGIN
		SELECT @IdListing = IdListing
			,@TemplateName = NAME
			,@IdEmailTemplateGroup = IdEmailTemplateGroup
			,@IsShared = CASE 
				WHEN IsShared = 0
					THEN 'N'
				ELSE 'Y'
				END
			,@UseTemplateStudio = UseTemplateStudio
			,@IdListing = IdListing
			,@NoOfPages = NoOfPages
		FROM EmailTemplate
		WHERE IdEmailTemplate = @IdEmailTemplate
	END

	SET @CreationDescription = @TaskTitle + '<br\>
							<dl> 
							<dt>Date:</dt><dd>' + convert(VARCHAR, Convert(DATE, getdate())) + '</dd>
							<dt>Document Name:</dt><dd>' + @TemplateName + '</dd>
							 <dt>Document Type:</dt><dt></dt><dd>Email</dd>
							 </dl>'

	SELECT @Address = Title
	FROM RecordLookup
	WHERE IdRecord = @IdListing

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdRecord
		,@RecordType = RecordType
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	IF @IdEmailTemplate > 0
	BEGIN
		EXEC @Assignee = [usp_AQ_GetApproverIdAppUser] @IdAppuser = @IdAppUser
			,@IdDocumentType = 2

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
			,2
			,@IdEmailTemplate
			,@IdAccount

		INSERT INTO ApprovalQueue_Tasks_EmailDetails (
			IdTask
			,TemplateName
			,IdContacts
			,IdStatusGroups
			,IdTagGroups
			,IdLeadTypeGroups
			,Subject
			,Body
			,FromAddress
			,CCAddress
			,BCCAddress
			,ReplyToAddress
			,DateCreated
			,IdappUser
			,IdEmailTemplateGroup
			,IsShared
			,UseTemplateStudio
			,Idlisting
			)
		SELECT @IdTask
			,@TemplateName
			,@IdContacts
			,@IdStatusGroups
			,@IdTagGroups
			,@IdLeadTypeGroups
			,@Subject
			,@body
			,@FromAddress
			,@CCAddress
			,@BccAddress
			,@ReplyToAddress
			,getdate()
			,@IdAppUser
			,@IdEmailTemplateGroup
			,@IsShared
			,@UseTemplateStudio
			,@IdListing

		SELECT @IdTask AS IdTask
	END
END
GO

GRANT EXEC
	ON [dbo].usp_AQ_AddApprovalTask_Email
	TO [crm]