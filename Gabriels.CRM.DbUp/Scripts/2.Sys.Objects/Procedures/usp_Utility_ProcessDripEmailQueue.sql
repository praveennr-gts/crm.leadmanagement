SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_Utility_ProcessDripEmailQueue]
CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_ProcessDripEmailQueue] @IdClient INT = 0
AS
BEGIN
	DECLARE @ReadyToProcess INT
		,@Scheduled INT

	SET @ReadyToProcess = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'ReadyToProcess'
			)
	SET @Scheduled = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'Scheduled'
			)

	SELECT DISTINCT IdDripEmail = a.IdDripEmail
		,IdContacts = a.IdContacts
		,IdStatusGroups = a.IdStatusGroups
		,IdTagGroups = a.IdTagGroups
		,IdLeadTypeGroups = a.IdLeadTypeGroups
		,IdContactTypeGroups = a.IdContactTypeGroups
		,IncludeChildrenContactsOnly = a.IncludeChildrenContactsOnly
		,AuthenticationToken = a.AuthenticationToken
		,IdCampaign = a.IdCampaign
		,ActivityComments = a.ActivityComments
		,[Subject] = a.[Subject]
		,Body = a.Body
		,FromAddress = a.FromAddress
		,CCAddress = a.CCAddress
		,BCCAddress = a.BCCAddress
		,ReplyToAddress = a.ReplyToAddress
		,IdRecords = a.IdRecords
		,ScheduledDateTime = a.ScheduledDateTime
		,--Scheduled date and time, no need to apply UTC offset  
		ProcessStatus = a.ProcessStatus
		,DateCreated = a.DateCreated
		,AllowedRecipientCount = e.CampaignEmailCount
	INTO #Queue_DripEmail
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.AuthenticationToken = b.AuthenticationToken
		AND b.DefaultContext = 1
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	LEFT JOIN Configuration_Client_QueueEmail_Table d ON c.IdWebsite = d.IdWebsite
	LEFT JOIN Configuration_EmailSendingCountLimit e ON c.IdWebsite = e.IdWebsite
	WHERE (
			a.ProcessStatus = @ReadyToProcess
			OR (
				a.ProcessStatus = @Scheduled
				AND GETDATE() >= a.ScheduledDateTime
				)
			)
		AND (
			c.IdWebsite = @IdClient
			OR (
				@IdClient = 0
				AND d.IdWebsite IS NULL
				)
			)

	SELECT DISTINCT IdDripEmail = a.IdDripEmail
		,IdContacts = a.IdContacts
		,IdStatusGroups = a.IdStatusGroups
		,IdTagGroups = a.IdTagGroups
		,IdLeadTypeGroups = a.IdLeadTypeGroups
		,IdContactTypeGroups = a.IdContactTypeGroups
		,IncludeChildrenContactsOnly = a.IncludeChildrenContactsOnly
		,AuthenticationToken = a.AuthenticationToken
		,IdCampaign = a.IdCampaign
		,ActivityComments = a.ActivityComments
		,[Subject] = a.[Subject]
		,Body = a.Body
		,FromAddress = a.FromAddress
		,CCAddress = a.CCAddress
		,BCCAddress = a.BCCAddress
		,ReplyToAddress = a.ReplyToAddress
		,IdRecords = a.IdRecords
		,ScheduledDateTime = a.ScheduledDateTime
		,--Scheduled date and time, no need to apply UTC offset  
		ProcessStatus = a.ProcessStatus
		,DateCreated = a.DateCreated
		,IdAccountGroup = c.IdAccountGroup
		,IdAccount = c.IdAccountPrimary
		,AccountName = c.AccountName
		,IdWebsite = c.ClientIdWebSite
		,PublicAccessToken = CM.PublicAccessToken
		,AllowedRecipientCount = a.AllowedRecipientCount
	FROM #Queue_DripEmail a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.AuthenticationToken = b.AuthenticationToken
		AND DefaultContext = 1
	LEFT JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	LEFT JOIN dbo.Campaign_MassEmail CM WITH (NOLOCK) ON a.IdCampaign = CM.IdCampaign
	LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = c.ClientIdWebSite
	WHERE cr.Idwebsite IS NULL
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessDripEmailQueue
	TO [crm]