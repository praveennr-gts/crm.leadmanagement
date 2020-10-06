SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_ApproveTask') IS NOT NULL
	DROP PROCEDURE usp_AQ_ApproveTask
GO

CREATE PROCEDURE [dbo].[usp_AQ_ApproveTask] @IdAppUserContext INT
	,@IdTask INT
	,@IdContactTypeGroups VARCHAR(max) = ''
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdDocumentType INT

	SELECT @IdDocumentType = IdDocumentType
	FROM ApprovalQueue_Tasks
	WHERE IdTask = @IdTask

	IF @IdDocumentType = 1
		UPDATE PrintDocuments
		SET IdApprovalStatus = 2
		WHERE IdDocument IN (
				SELECT IdListingDocument
				FROM ApprovalQueue_Tasks
				WHERE IdTask = @IdTask
				)

	IF @IdDocumentType = 2
	BEGIN
		UPDATE EmailTemplate_Listings
		SET IdApprovalStatus = 2
		WHERE IdEmailTemplate IN (
				SELECT IdListingDocument
				FROM ApprovalQueue_Tasks
				WHERE IdTask = @IdTask
				)

		INSERT INTO dbo.Campaign (
			NAME
			,IdCampaignType
			,Active
			,DateCreated
			,CreatedBy
			,IdAccountGroup
			,IdAppUser
			)
		SELECT Subject + Convert(VARCHAR, getdate())
			,1000
			,'Y'
			,getdate()
			,b.IdAgent
			,b.IdAccountGroup
			,b.IdAppUser
		FROM ApprovalQueue_Tasks_EmailDetails a
			INNER JOIN vw_AppUser_AppUserContexts b 
				ON a.IdAppuser = b.IdAppUser
				AND b.IdAppUserContext = @IdAppUserContext
		WHERE a.IdTask = @IdTask

		DECLARE @IdCampaign AS INT

		SET @IdCampaign = SCOPE_IDENTITY()

		INSERT INTO dbo.Campaign_MassEmail (
			IdCampaign
			,PreviewEmailSubject
			,PreviewEmailHTML
			,PublicAccessToken
			,IdEmailTemplate
			)
		SELECT @IdCampaign
			,Subject
			,Body
			,NEWID()
			,d.IdListingDocument
		FROM ApprovalQueue_Tasks_EmailDetails c
		INNER JOIN ApprovalQueue_Tasks d ON c.IdTask = d.IdTask
		WHERE c.IdTask = @IdTask

		INSERT INTO dbo.Queue_DripEmail (
			IdContacts
			,IdStatusGroups
			,IdTagGroups
			,IdLeadTypeGroups
			,IdContactTypeGroups
			,IncludeChildrenContactsOnly
			,AuthenticationToken
			,IdCampaign
			,ActivityComments
			,[Subject]
			,Body
			,FromAddress
			,CCAddress
			,BCCAddress
			,ReplyToAddress
			,IdRecords
			,ProcessStatus
			,DateCreated
			,IdEmailTemplate
			,IdAppUser
			)
		SELECT ISNULL(e.IdContacts, '')
			,ISNULL(e.IdStatusGroups, '')
			,ISNULL(e.IdTagGroups, '')
			,ISNULL(e.IdLeadTypeGroups, '')
			,ISNULL(e.IdContactTypeGroups, '')
			,'N'
			,g.AuthenticationToken
			,@IdCampaign
			,''
			,e.Subject
			,e.Body
			,e.FromAddress
			,e.CCAddress
			,e.BCCAddress
			,e.ReplyToAddress
			,e.Idlisting
			,(
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,getdate()
			,f.IdListingDocument
			,g.IdAppUser
		FROM ApprovalQueue_Tasks_EmailDetails e
			INNER JOIN ApprovalQueue_Tasks f 
				ON e.IdTask = f.IdTask
			INNER JOIN vw_AppUser_AppUserContexts g 
				ON e.IdAppuser = g.IdAppUser
				AND g.IdAppUserContext = @IdAppUserContext
		WHERE e.IdTask = @IdTask

		DECLARE @IdDripEmail INT = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddDripEmail @IdDripEmail
	END
END

GO

GRANT EXEC
	ON [dbo].usp_AQ_ApproveTask
	TO [crm]