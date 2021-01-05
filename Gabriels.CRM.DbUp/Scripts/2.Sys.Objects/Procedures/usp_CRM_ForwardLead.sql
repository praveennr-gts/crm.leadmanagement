SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ForwardLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_ForwardLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_ForwardLead] @IdLead INT
	,@Email VARCHAR(100)
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = @Email
		,@CCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,vinoth@gabriels.net'
		,@Subject VARCHAR(200) = 'Referral Lead'
		,@IdAgent VARCHAR(100)
		,@IdWebsite INT = 0
		,@IdSMTP INT = 100
		,@IdAppuser INT
		,@MinId INT = 1
		,@MaxId INT

	SELECT @IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdWebsite = CP.IdWebsite
		,@IdAppuser = A.IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON A.IdAccountGroup = CP.IdAccountGroup
		AND A.IdAccount = CP.IdAccount
	WHERE A.IdAppUserContext = @IdAppUserContext

	SELECT @FromAddress = FromAddress
		,@IdSMTP = IdSMTP
	FROM Configuration_ClientNotificationFromAddress
	WHERE IdWebsite = @IdWebsite

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ContactStatus
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	SELECT *
		,IDENTITY(INT) AS Id
	INTO #TEMP
	FROM (
		SELECT IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = b.IdLead
			,IdContact = b.IdContact
			,ContactStatus = f.Name
			,LeadType = CWL.Name
			,ContactName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
			,ContactEmail = ce.Email
			,ContactPhone = cp.Phone
			,ContactDateCreated = CONVERT(VARCHAR, dbo.udf_CRM_GetUTCAdjustedDateTime(c.IdAccountGroup, c.IdAccount, c.DateCreated, NULL), 101)
			,ContactListings = ISNULL(LA.IdRecord, '')
			,Title = ISNULL(RL.Title, '')
			,PropertyLink = ISNULL(RL.PropertyLink, '')
			,IdAgent = ISNULL(Ap.IdAgent, '')
			,AgentName = CASE 
				WHEN ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName, '') + ' ' + ISNULL(Ap.LastName, ''))), 'Admin') = ''
					THEN 'Admin'
				ELSE ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName, '') + ' ' + ISNULL(Ap.LastName, ''))), 'Admin')
				END
			,Comments = ISNULL(LA.Message, '')
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo1 = ISNULL(g.TemplateHeaderLogo, '')
			,WebsiteName = h.Websitename
		FROM dbo.Lead b
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.Configuration_LeadTypes e ON b.IdLeadType = e.IdLeadType
		INNER JOIN dbo.Configuration_Website_LeadTypes CWL ON e.IdLeadType = CWL.IdLeadType and CWL.IdWebsite = 0
		INNER JOIN dbo.Configuration_ContactStatus f ON c.IdContactStatus = f.IdContactStatus
			AND f.IdWebsite = @IdWebsite
		LEFT JOIN dbo.LeadRecordAssociation LA ON b.IdLead = LA.IdLead
		LEFT JOIN dbo.RecordLookup RL ON LA.IdRecord = RL.IdRecord
		INNER JOIN dbo.Configuration_Feature g ON (
				c.IdAccount = g.IdAccount
				OR g.IdAccount = 0
				)
			AND c.IdAccountGroup = g.IdAccountGroup
		INNER JOIN dbo.Cache_ParentAccounts h ON c.IdAccountGroup = h.IdAccountGroup
			AND c.IdAccount = h.IdAccount
		LEFT JOIN dbo.vw_AppUser_AppUserContexts Ap ON @IdAgent = Ap.IdAgent
			AND Ap.IdAccountGroup = c.IdAccountGroup
		LEFT JOIN ContactSecondaryOwners CSO ON c.IdContact = CSO.IdContact
			AND CSO.IdAppUser = @IdAppuser
		WHERE b.IdLead = @IdLead
			AND (
				C.IdAgent = ISNULL(@IdAgent, C.IdAgent)
				OR CSO.IdContact IS NOT NULL
				)
		) FF

	SELECT @MaxId = Max(Id)
	FROM #TEMP

	IF EXISTS (
			SELECT 1
			FROM #TEMP
			)
	BEGIN
		WHILE (@MinId <= @MaxId)
		BEGIN
			SELECT @Body = Body
			FROM EmailTemplate
			WHERE IdEmailTemplate = 4649

			SELECT @Body = REPLACE(@Body, '{{TemplateHeaderLogo}}', ISNULL(TemplateHeaderLogo1, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '[AgentName]', ISNULL(AgentName, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '[BrokerName]', ISNULL(WebsiteName, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{LEADTYPE}}', ISNULL(LeadType, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{ContactName}}', ISNULL(ContactName, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{ContactEmail}}', ISNULL(ContactEmail, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{ContactPhone}}', ISNULL(ContactPhone, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{DateCreated}}', ISNULL(ContactDateCreated, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(REPLACE(@Body, '{{{SeoURL}}}', ISNULL(PropertyLink, '')), '{{Title}}', ISNULL(Title, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{{Message}}}', ISNULL(Comments, ''))
			FROM #TEMP
			WHERE Id = @MinId

			SELECT @Body = REPLACE(@Body, '{{#ContactListings}}', '')

			SELECT @Body = REPLACE(@Body, '{{/ContactListings}}', '')

			INSERT INTO dbo.Queue_Email (
				FromAddress
				,ReplyToAddress
				,ToAddress
				,CCAddress
				,BCCAddress
				,[Subject]
				,Body
				,Headers
				,Attachments
				,DateCreated
				,IdSMTPConfig
				)
			VALUES (
				@FromAddress
				,''
				,@ToAddress
				,''
				,@CCAddress
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				,@IdSMTP
				)

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ForwardLead
	TO [crm]