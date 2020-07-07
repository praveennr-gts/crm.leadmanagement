SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_UpdateCampaignContactStatus') IS NOT NULL
	DROP PROCEDURE usp_Cache_UpdateCampaignContactStatus
GO

CREATE PROCEDURE usp_Cache_UpdateCampaignContactStatus
AS
BEGIN
	DECLARE @IdContactStatus_Old INT
		,@IdContactStatus_New INT
		,@ActivityType INT

	SELECT @IdContactStatus_Old = IdContactStatus
	FROM dbo.Configuration_ContactStatus
	WHERE [Name] = 'New'
		AND IdWebsite = 526

	SELECT @IdContactStatus_New = IdContactStatus
	FROM dbo.Configuration_ContactStatus
	WHERE [Name] = 'Incubate Long Term'
		AND IdWebsite = 526

	SELECT @ActivityType = ActivityType
	FROM dbo.ActivityType
	WHERE [Description] = 'Status Changed'

	SELECT C.IdCampaign
	INTO #Campaigns
	FROM dbo.Campaign C
	INNER JOIN dbo.Queue_DripEmail Q ON C.IdCampaign = Q.IdCampaign
	LEFT JOIN dbo.Log_CampaignContactsUpdated L ON L.IdCampaign = C.IdCampaign
	WHERE C.AccountHierarchy = '526/526/1'
		AND C.Active = 'Y'
		AND Q.ProcessStatus = 1
		AND C.[Name] LIKE 'General Registration%'
		AND L.IdCampaign IS NULL

	SELECT CE.IdContact
	INTO #Contacts
	FROM dbo.CampaignEmail CE
	INNER JOIN #Campaigns T ON CE.IdCampaign = T.IdCampaign
	INNER JOIN dbo.Contact C ON CE.IdContact = C.IdContact
		AND C.IdContactStatus = @IdContactStatus_Old
		AND C.Active = 1
		AND C.IdAccountGroup = 526
	INNER JOIN dbo.ContactSecondaryOwners CS ON C.IdContact = CS.IdContact
		AND ISNULL(CS.IdAgent, '') = ''

	UPDATE C
	SET C.IdContactStatus = @IdContactStatus_New
		,DateModified = GETDATE()
	FROM dbo.Contact C
	INNER JOIN #Contacts T ON C.IdContact = T.IdContact

	INSERT INTO dbo.LeadActivity (
		IdLead
		,ActivityType
		,DateCreated
		,Comments
		,IdContact
		)
	SELECT L.IdLead
		,@ActivityType
		,GETDATE()
		,'Auto Status Update from New to Incubate Long Term'
		,T.IdContact
	FROM #Contacts T
	INNER JOIN dbo.[Lead] L ON T.IdContact = L.IdContact

	INSERT INTO dbo.ContactChangeLogs (
		IdContact
		,[Action]
		,[Source]
		)
	SELECT IdContact
		,'Update'
		,'Manual'
	FROM #Contacts

	INSERT INTO dbo.Log_CampaignContactsUpdated (
		IdCampaign
		,DateProcessed
		)
	SELECT IdCampaign
		,GETDATE()
	FROM #Campaigns
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_UpdateCampaignContactStatus
	TO [crm]