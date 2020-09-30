SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_XcelerateLaunchAnnoucement') IS NOT NULL
	DROP PROCEDURE usp_GTS_XcelerateLaunchAnnoucement
GO

CREATE PROCEDURE [dbo].[usp_GTS_XcelerateLaunchAnnoucement]
	@IdLead INT
	,@IdAgent NVARCHAR(50)
AS
BEGIN
	DECLARE @Body VARCHAR(MAX)

	-------------------------------------------------------------------------------------------------------------------
	---Get the Lead AND Agent Details
	-------------------------------------------------------------------------------------------------------------------
	SELECT *
	INTO #TEMP
	FROM (
		SELECT DISTINCT ContactName = ISNULL(c.Firstname,'') + ' ' + ISNULL(c.LastName,'')
			,AgentName = CASE 
				WHEN ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName, '') + ' ' + ISNULL(Ap.LastName, ''))), 'Admin') = ''
					THEN 'Admin'
				ELSE ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName, '') + ' ' + ISNULL(Ap.LastName, ''))), 'Admin')
				END
			,WebsiteURL = h.WebsiteURL
		FROM dbo.Lead b
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		INNER JOIN dbo.GTS_CustomerInfo CI ON b.IdLead = CI.IdLead
		INNER JOIN dbo.Cache_ParentAccounts h ON CI.IdWebsite = h.IdWebsite
		LEFT JOIN dbo.vw_AppUser_AppUserContexts Ap ON c.IdAgent = Ap.IdAgent
			AND Ap.IdAccountGroup = c.IdAccountGroup
		WHERE b.IdLead = @IdLead
			AND C.IdAgent = ISNULL(@IdAgent, C.IdAgent)
		) FF

	-------------------------------------------------------------------------------------------------------------------------------
	--- Replace Template Name Values
	-------------------------------------------------------------------------------------------------------------------------------
	SELECT @Body = Body
	FROM EmailTemplate
	WHERE IdEmailTemplate = 324

	SELECT @Body = REPLACE(@Body, '{{AgentName}}', AgentName)
	FROM #TEMP

	SELECT @Body = REPLACE(@Body, '{{ContactName}}', ContactName)
	FROM #TEMP

	SELECT @Body = REPLACE(@Body, '{{SiteURL}}', WebsiteURL)
	FROM #TEMP

	----------------------------------------------------------------------------------------------------------------------------------------------
	---	Sending Email
	----------------------------------------------------------------------------------------------------------------------------------------------
	IF EXISTS (
			SELECT 1
			FROM #TEMP
			)
	BEGIN
		INSERT INTO CRM_GTS.dbo.Queue_DripEmail (
			IdContacts
			,IdStatusGroups
			,IdContactGroups
			,IdTagGroups
			,AuthenticationToken
			,IdCampaign
			,ActivityComments
			,Subject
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
			,IdContactTypeGroups
			)
		VALUES (
			''
			,''
			,42
			,''
			,'CC53B2F0-F84C-4867-8633-D9A2E8217DAC'
			,0
			,'Template: [XcelerateLaunch]'
			,'Another Successful Xcelerate Launch Completed!'
			,@Body
			,''
			,''
			,''
			,''
			,(
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,'N'
			,''
			,''
			,'Tom Morgan <tmorgan@GABRIELS.NET>'
			,''
			,getdate()
			,''
			)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_GTS_XcelerateLaunchAnnoucement
	TO [crm]