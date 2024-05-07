SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_WFP_CreateOffmarketingCampaign] @Body NVARCHAR(max)
AS
BEGIN
	DECLARE @Name VARCHAR(500) = 'Private Listings Eblast'
		,@CreatedBy VARCHAR(50)
		,@PreviewEmailSubject NVARCHAR(500) = 'For Internal Review Only'
		,@PreviewEmailHTML NVARCHAR(MAX) = NULL
		,@IdEmailTemplate INT = 80265
		,@PostToYapmo BIT = 0
		,@IdCampaign INT = 0
		,@IdContacts VARCHAR(max) = ''
		,@IdStatusGroups VARCHAR(max) = ''
		,@IdTagGroups VARCHAR(max) = ''
		,@IdLeadTypeGroups VARCHAR(max) = ''
		,@IdContactTypeGroups VARCHAR(max) = ''
		,@IncludeChildrenContactsOnly CHAR(1) = 'N'
		,@AuthenticationToken VARCHAR(500)
		,@ActivityComments AS VARCHAR(max) = ''
		,@Subject NVARCHAR(200) = 'For Internal Review Only'
		,@FromAddress VARCHAR(100) = 'Washington Fine Properties <communications@wfp.com>'
		,@CCAddress VARCHAR(4000) = ''
		,@BCCAddress VARCHAR(4000) = 'ramkumar@gabriels.net,praveen@gabriels.net,ragul@gabriels.net'
		,@ReplyToAddress VARCHAR(4000) = ''
		,@IdRecords VARCHAR(max) = ''
		,@ScheduledDateTime DATETIME = NULL
		,@IdDripMarketingWorkflowTask INT = NULL
		,@ProcessStatus INT = NULL
		,@IdAppUser INT = NULL
		,@AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAppUserContext INT = 21104

	SELECT @IdAppUser = IdAppuser
		,@CreatedBy = IdAgent
		,@AccountHierarchy = AccountHierarchy
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdTagGroups = (
			SELECT STUFF((
						SELECT ',' + CAST(IdTag AS VARCHAR)
						FROM Configuration_Tags
						WHERE IdAccountGroup = 756
							AND Name IN (
								'WFP Off Market Email - Agent'
								,'WFP Off Market Email - Staff'
								)
							AND IdAccount = 1
						FOR XML PATH('')
						), 1, 1, '')
			)
	SET @AuthenticationToken = (
			SELECT AuthenticationToken
			FROM Appuser
			WHERE IdAppuser = @IdAppUser
			)
	SET @ActivityComments = 'Subject:' + ' [' + @PreviewEmailSubject + ']'

	INSERT INTO dbo.Campaign (
		NAME
		,IdCampaignType
		,Active
		,DateCreated
		,CreatedBy
		,IdAccountGroup
		,IdAppuser
		,IdAccount
		,AccountHierarchy
		,IdAppUserContext
		)
	VALUES (
		@Name
		,1000
		,'Y'
		,GETDATE()
		,@CreatedBy
		,@IdAccountGroup
		,ISNULL(@IdAppuser, '')
		,@IdAccount
		,@AccountHierarchy
		,ISNULL(@IdAppuserContext, '')
		)

	SET @IdCampaign = SCOPE_IDENTITY()

	INSERT INTO dbo.Campaign_MassEmail (
		IdCampaign
		,PreviewEmailSubject
		,PreviewEmailHTML
		,PublicAccessToken
		,IdEmailTemplate
		)
	VALUES (
		@IdCampaign
		,@PreviewEmailSubject
		,@Body
		,NEWID()
		,@IdEmailTemplate
		)

	EXEC [usp_Utility_PushDripCampaignQueue] @IdContacts = @IdContacts
		,@IdStatusGroups = @IdStatusGroups
		,@IdTagGroups = @IdTagGroups
		,@IdLeadTypeGroups = @IdLeadTypeGroups
		,@IdContactTypeGroups = @IdContactTypeGroups
		,@IncludeChildrenContactsOnly = @IncludeChildrenContactsOnly
		,@AuthenticationToken = @AuthenticationToken
		,@IdCampaign = @IdCampaign
		,@ActivityComments = @ActivityComments
		,@Subject = @Subject
		,@Body = @Body
		,@FromAddress = @FromAddress
		,@CCAddress = @CCAddress
		,@BCCAddress = @BCCAddress
		,@ReplyToAddress = @ReplyToAddress
		,@IdRecords = @IdRecords
		,@ScheduledDateTime = @ScheduledDateTime
		,@IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
		,@ProcessStatus = 0
		,@IdEmailTemplate = @IdEmailTemplate
		,@IdAppUser = @IdAppUser
		,@TotalRecipientsCount = 1
		,@ExcludeUnengagedContacts = 0
END
GO

GRANT EXEC
	ON [dbo].usp_WFP_CreateOffmarketingCampaign
	TO [crm]