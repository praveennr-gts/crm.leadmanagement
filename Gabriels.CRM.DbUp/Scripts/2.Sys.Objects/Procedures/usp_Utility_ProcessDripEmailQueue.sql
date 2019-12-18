SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessDripEmailQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessDripEmailQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessDripEmailQueue]
AS
BEGIN
	SELECT DISTINCT IdDripEmail = a.IdDripEmail
		,IdContacts = a.IdContacts
		,IdStatusGroups = a.IdStatusGroups
		,IdTagGroups = a.IdTagGroups
		,IdLeadTypeGroups = a.IdLeadTypeGroups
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
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.AuthenticationToken = b.AuthenticationToken
	LEFT JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	LEFT JOIN dbo.Campaign_MassEmail CM WITH (NOLOCK) ON a.IdCampaign = CM.IdCampaign
	WHERE a.ProcessStatus = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'ReadyToProcess'
			)
		OR (
			a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'Scheduled'
				)
			AND GETDATE() >= a.ScheduledDateTime
			)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessDripEmailQueue
	TO [crm]
