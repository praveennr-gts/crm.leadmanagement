SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ResendCampaign_MassEmail_UnreadStatus') IS NOT NULL
	DROP PROCEDURE usp_CRM_ResendCampaign_MassEmail_UnreadStatus
GO

CREATE PROCEDURE [dbo].[usp_CRM_ResendCampaign_MassEmail_UnreadStatus] @IdCampaign INT
AS
BEGIN
	DECLARE @New_IdCampaign INT
	DECLARE @IdContacts VARCHAR(MAX)

	INSERT INTO dbo.Campaign (
		Name
		,IdLead
		,Active
		,DateCreated
		,CreatedBy
		,IdCampaignType
		,IdAccountGroup
		,IdListing
		)
	SELECT 'Resend_' + Name
		,IdLead
		,'Y'
		,GETDATE()
		,CreatedBy
		,IdCampaignType
		,IdAccountGroup
		,IdListing
	FROM Campaign
	WHERE IdCampaign = @IdCampaign

	SET @New_IdCampaign = SCOPE_IDENTITY()

	INSERT INTO dbo.Campaign_MassEmail (
		IdCampaign
		,PreviewEmailHTML
		,PublicAccessToken
		,PreviewEmailSubject
		,IdEmailTemplate
		)
	SELECT @New_IdCampaign
		,PreviewEmailHTML
		,PublicAccessToken
		,PreviewEmailSubject
		,IdEmailTemplate
	FROM Campaign_MassEmail
	WHERE IdCampaign = @IdCampaign

	SELECT @IdContacts = STUFF((
				SELECT DISTINCT ',' + CAST(b.IdContact AS VARCHAR)
				FROM Campaign a
				INNER JOIN CampaignEmail b ON a.IdCampaign = b.IdCampaign
				INNER JOIN Contact c ON b.IdContact = c.IdContact
				WHERE a.IdCampaign = @IdCampaign
					AND ValidationStatus = 0
					AND a.IdCampaignType = 1000
					AND b.IdCampaign <> 0
					AND a.Active = 'Y'
					AND c.Active = 1
					AND c.SubscribedToEmails <> 0
				FOR XML PATH('')
				), 1, 1, '')

	INSERT INTO Queue_dripEmail (
		IdContacts
		,IdStatusGroups
		,IdContactGroups
		,IdTagGroups
		,AuthenticationToken
		,IdCampaign
		,ActivityComments
		,[Subject]
		,Body
		,CCAddress
		,BCCAddress
		,ReplyToAddress
		,IdRecords
		,ProcessStatus
		,IncludeChildrenContactsOnly
		,ScheduledDateTime
		,IdLeadTypeGroups
		,FromAddress
		,IdDripMarketingWorkflowTask
		,DateCreated
		,IdEmailTemplate
		,IdContactTypeGroups
		)
	SELECT DISTINCT @IdContacts
		,''
		,''
		,''
		,AuthenticationToken
		,@New_IdCampaign
		,ActivityComments
		,[Subject]
		,Body
		,CCAddress
		,BCCAddress
		,ReplyToAddress
		,IdRecords
		,(
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'ReadyToProcess'
			)
		,IncludeChildrenContactsOnly
		,ScheduledDateTime
		,IdLeadTypeGroups
		,FromAddress
		,IdDripMarketingWorkflowTask
		,GETDATE()
		,IdEmailTemplate
		,''
	FROM Queue_DripEmail
	WHERE IdCampaign = @IdCampaign
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ResendCampaign_MassEmail_UnreadStatus
	TO [crm]