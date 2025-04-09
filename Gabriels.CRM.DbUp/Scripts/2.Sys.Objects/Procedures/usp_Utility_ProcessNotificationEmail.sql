SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_ProcessNotificationEmail] @IdNotificationType INT
AS
BEGIN
	DECLARE @LastExecutedTime DATETIME
		,@ActivityType INT;

			---RETURN;

	IF NOT EXISTS(SELECT TOP 1 1 FROM Queue_EmailNotification WITH(NOLOCK) WHERE IdNotificationType=@IdNotificationType AND
	ProcessStatus = 0)
	RETURN;

	--SELECT @LastExecutedTime = MAX(CallDate)
	--FROM Log_StoredProcedure_Call
	--WHERE StoredProcedureName = 'usp_Utility_ProcessNotificationEmail'
	--	AND IdNotificationType = @IdNotificationType

	SELECT @ActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Request Update Reply'

	--IF DATEDIFF(MINUTE, GETDATE(), @LastExecutedTime) = 0
	--	RETURN;

	--INSERT INTO Log_StoredProcedure_Call (
	--	StoredProcedureName
	--	,IdNotificationType
	--	,IP_Address
	--	)
	--SELECT 'usp_Utility_ProcessNotificationEmail'
	--	,@IdNotificationType
	--	,CAST(CONNECTIONPROPERTY('client_net_address') AS VARCHAR(200))

	--08/27/15: Adjust dates with UTC offset for display  
	IF @IdNotificationType = 10
		-- ProcessStatus BitWise = 1  
	BEGIN
		DECLARE @NotificationType_10 TABLE (
			IdNotificationEmail INT
			,IdAgent VARCHAR(50)
			,IdAccount INT
			,IdAccountGroup INT
			,AgentEmail VARCHAR(150)
			,AgentName VARCHAR(100)
			,AgentPhonePrimary VARCHAR(100)
			,AgentPhoneOffice VARCHAR(100)
			,ShowingAgent_AgentName NVARCHAR(100)
			,ShowingAgent_AgentEmail VARCHAR(150)
			,ShowingAgent_AgentPhonePrimary VARCHAR(100)
			,ShowingAgent_ExtraInfo VARCHAR(MAX)
			,StartDate VARCHAR(50)
			,EndDate VARCHAR(50)
			,IdListing VARCHAR(50)
			,Listing_Url VARCHAR(500)
			,Listing_PropertyThumbnail VARCHAR(4000)
			,Listing_Title VARCHAR(4000)
			,IdShowingStatusOption INT
			,Note VARCHAR(MAX)
			,TemplateHeaderLogo VARCHAR(500)
			)

		INSERT INTO @NotificationType_10 (
			IdNotificationEmail
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,AgentEmail
			,AgentName
			,AgentPhonePrimary
			,AgentPhoneOffice
			,ShowingAgent_AgentName
			,ShowingAgent_AgentEmail
			,ShowingAgent_AgentPhonePrimary
			,ShowingAgent_ExtraInfo
			,StartDate
			,EndDate
			,IdListing
			,Listing_Url
			,Listing_PropertyThumbnail
			,Listing_Title
			,IdShowingStatusOption
			,Note
			,TemplateHeaderLogo
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,ShowingAgent_AgentName = ISNULL(d.Firstname, '') + ' ' + ISNULL(d.LastName, '')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,--Display scheduled date, don't need UTC Offset  
			EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,--Display scheduled date, don't need UTC Offset  
			IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'https://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
		FROM dbo.Queue_EmailNotification a
		INNER JOIN dbo.Listing_ShowingEvent b ON a.IdShowingEvent = b.IdShowingEvent
		INNER JOIN dbo.Cache_Agent c ON a.IdListingAgent = c.IdAgent
		INNER JOIN dbo.Contact d ON b.IdContactShowingAgent = d.IdContact
		LEFT JOIN ContactEmails ce ON d.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON d.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.RecordLookup e ON b.IdListing = e.IdRecord
		LEFT JOIN dbo.Cache_ParentAccounts f ON d.IdAccountGroup = f.IdAccountGroup
			AND d.IdAccount = f.IdAccount
		LEFT JOIN dbo.Configuration_Feature cf ON (
				d.IdAccount = cf.IdAccount
				OR cf.IdAccount = 0
				)
			AND d.IdAccountGroup = cf.IdAccountGroup
		LEFT JOIN dbo.Configuration_RedisClients cr ON c.IdWebsite = cr.IdWebsite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND a.IdNotificationType = 10
			AND b.Active = 'Y'
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_10 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_10
	END

	IF @IdNotificationType = 11
		-- ProcessStatus BitWise = 2  
	BEGIN
		DECLARE @NotificationType_11 TABLE (
			IdNotificationEmail INT
			,IdAgent VARCHAR(50)
			,IdAccount INT
			,IdAccountGroup INT
			,AgentEmail VARCHAR(150)
			,AgentName VARCHAR(100)
			,AgentPhonePrimary VARCHAR(100)
			,AgentPhoneOffice VARCHAR(100)
			,AgentPhoto VARCHAR(300)
			,ShowingAgent_AgentName NVARCHAR(100)
			,ShowingAgent_AgentEmail VARCHAR(150)
			,ShowingAgent_AgentPhonePrimary VARCHAR(100)
			,ShowingAgent_ExtraInfo VARCHAR(MAX)
			,StartDate VARCHAR(50)
			,EndDate VARCHAR(50)
			,IdListing VARCHAR(50)
			,Listing_Url VARCHAR(500)
			,Listing_PropertyThumbnail VARCHAR(4000)
			,Listing_Title VARCHAR(4000)
			,IdShowingStatusOption INT
			,Note VARCHAR(MAX)
			,TemplateHeaderLogo VARCHAR(500)
			)

		INSERT INTO @NotificationType_11 (
			IdNotificationEmail
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,AgentEmail
			,AgentName
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoto
			,ShowingAgent_AgentName
			,ShowingAgent_AgentEmail
			,ShowingAgent_AgentPhonePrimary
			,ShowingAgent_ExtraInfo
			,StartDate
			,EndDate
			,IdListing
			,Listing_Url
			,Listing_PropertyThumbnail
			,Listing_Title
			,IdShowingStatusOption
			,Note
			,TemplateHeaderLogo
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,AgentPhoto = c.AgentPhoto
			,ShowingAgent_AgentName = ISNULL(d.Firstname, '') + ' ' + ISNULL(d.LastName, '')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'https://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
		FROM dbo.Queue_EmailNotification a
		INNER JOIN dbo.Listing_ShowingEvent b ON a.IdShowingEvent = b.IdShowingEvent
		INNER JOIN dbo.Cache_Agent c ON a.IdListingAgent = c.IdAgent
		INNER JOIN dbo.Contact d ON b.IdContactShowingAgent = d.IdContact
		LEFT JOIN ContactEmails ce ON d.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON d.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.RecordLookup e ON b.IdListing = e.IdRecord
		LEFT JOIN dbo.Cache_ParentAccounts f ON d.IdAccountGroup = f.IdAccountGroup
			AND d.IdAccount = f.IdAccount
		LEFT JOIN dbo.Configuration_Feature cf ON (
				d.IdAccount = cf.IdAccount
				OR cf.IdAccount = 0
				)
			AND d.IdAccountGroup = cf.IdAccountGroup
		LEFT JOIN dbo.Configuration_RedisClients cr ON c.IdWebsite = cr.IdWebsite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus & 1 = 1
			AND a.ProcessStatus & 2 = 0 -- Showing Notification Has Been Sent  
			AND a.IdNotificationType = 10
			AND DATEADD(HOUR, 2, b.EndDate) < GETDATE()
			AND b.IdShowingStatusOption < 6 -- DO NOT SEND NOTIFICATION FOR FOLLOW UP EVENTS  
			AND b.Active = 'Y'
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

		-- Update ProcessStatus to 5 + 2 = 7 (111) or 1 + 2 = 3 (11) When Showing Feedback is Sent  
		UPDATE a
		SET a.ProcessStatus = 20
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_11 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_11
	END

	IF @IdNotificationType = 12
		-- ProcessStatus BitWise = 4  
	BEGIN
		DECLARE @NotificationType_12 TABLE (
			IdNotificationEmail INT
			,IdAgent VARCHAR(50)
			,IdAccount INT
			,IdAccountGroup INT
			,AgentEmail VARCHAR(150)
			,AgentName VARCHAR(100)
			,AgentPhonePrimary VARCHAR(100)
			,AgentPhoneOffice VARCHAR(100)
			,AgentPhoto VARCHAR(300)
			,ShowingAgent_AgentName NVARCHAR(100)
			,ShowingAgent_AgentEmail VARCHAR(150)
			,ShowingAgent_AgentPhonePrimary VARCHAR(100)
			,ShowingAgent_ExtraInfo VARCHAR(MAX)
			,StartDate VARCHAR(50)
			,EndDate VARCHAR(50)
			,IdListing VARCHAR(50)
			,Listing_Url VARCHAR(500)
			,Listing_PropertyThumbnail VARCHAR(4000)
			,Listing_Title VARCHAR(4000)
			,IdShowingStatusOption INT
			,Note VARCHAR(MAX)
			,TemplateHeaderLogo VARCHAR(500)
			)

		INSERT INTO @NotificationType_12 (
			IdNotificationEmail
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,AgentEmail
			,AgentName
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoto
			,ShowingAgent_AgentName
			,ShowingAgent_AgentEmail
			,ShowingAgent_AgentPhonePrimary
			,ShowingAgent_ExtraInfo
			,StartDate
			,EndDate
			,IdListing
			,Listing_Url
			,Listing_PropertyThumbnail
			,Listing_Title
			,IdShowingStatusOption
			,Note
			,TemplateHeaderLogo
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,AgentPhoto = c.AgentPhoto
			,ShowingAgent_AgentName = ISNULL(d.Firstname, '') + ' ' + ISNULL(d.LastName, '')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'https://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
		FROM dbo.Queue_EmailNotification a
		INNER JOIN dbo.Listing_ShowingEvent b ON a.IdShowingEvent = b.IdShowingEvent
		INNER JOIN dbo.Cache_Agent c ON a.IdListingAgent = c.IdAgent
		INNER JOIN dbo.Contact d ON b.IdContactShowingAgent = d.IdContact
		LEFT JOIN ContactEmails ce ON d.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON d.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.RecordLookup e ON b.IdListing = e.IdRecord
		LEFT JOIN dbo.Cache_ParentAccounts f ON d.IdAccountGroup = f.IdAccountGroup
			AND d.IdAccount = f.IdAccount
		LEFT JOIN dbo.Configuration_Feature cf ON (
				d.IdAccount = cf.IdAccount
				OR cf.IdAccount = 0
				)
			AND d.IdAccountGroup = cf.IdAccountGroup
		LEFT JOIN dbo.Configuration_RedisClients cr ON c.IdWebsite = cr.IdWebsite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus & 1 = 1
			AND a.ProcessStatus & 4 = 0
			AND a.IdNotificationType = 10
			AND c.IdWebsite = 483
			AND b.IdShowingStatusOption < 6
			AND b.Active = 'Y'
			AND b.EndDate < GETDATE()
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)


		--Updating the ProcessStatus to 1 + 4 = 5 after the notification has been sent  
		UPDATE a
		SET a.ProcessStatus = 5
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_12 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_12
	END

	IF @IdNotificationType IN (
			20
			,21
			,22
			,23
			,25
			,26
			)
	BEGIN
		SELECT *
		INTO #Configuration_Feature
		FROM Configuration_Feature

		--INSERT INTO #Configuration_Feature   
		--SELECT IdAccountGroup,83246,Configuration,TemplateHeaderLogo,BrokerPhoto,IdNotificationPreference,'m.cohen@ggsir.com',PredefinedTags,IdSpamFilterType,UTCOffSetMinutes   
		--FROM  Configuration_Feature where IdAccount=517  
		DECLARE @NotificationType_Leads TABLE (
			IdNotificationEmail INT
			,IdAccount INT
			,IdAccountGroup INT
			,IdLead INT
			,IdContact INT
			,IdUser INT
			,ContactStatus VARCHAR(100)
			,LeadType VARCHAR(100)
			,ContactName NVARCHAR(100)
			,ContactEmail VARCHAR(150)
			,ContactPhone VARCHAR(100)
			,ContactTag VARCHAR(10)
			,ContactDateCreated VARCHAR(20)
			,IdAgent VARCHAR(50)
			,AgentEmail VARCHAR(150)
			,AgentName NVARCHAR(100)
			,AgentPhoneMobile VARCHAR(100)
			,WebsiteUrl VARCHAR(500)
			,Comments VARCHAR(MAX)
			,IdWebsite INT
			,TemplateHeaderLogo VARCHAR(500)
			,ActionUrl VARCHAR(500)
			,IdNotificationPreference INT
			,TemplateHeaderLogoDark VARCHAR(500)
			,ReplyTo VARCHAR(500)
			,ClickHere VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_Leads (
			IdNotificationEmail
			,IdAccount
			,IdAccountGroup
			,IdLead
			,IdContact
			,IdUser
			,ContactStatus
			,LeadType
			,ContactName
			,ContactEmail
			,ContactPhone
			,ContactTag
			,ContactDateCreated
			,IdAgent
			,AgentEmail
			,AgentName
			,AgentPhoneMobile
			,WebsiteUrl
			,Comments
			,IdWebsite
			,TemplateHeaderLogo
			,ActionUrl
			,IdNotificationPreference
			,TemplateHeaderLogoDark
			,ReplyTo
			,ClickHere
			,Unsubscribe
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = a.IdLead
			,IdContact = b.IdContact
			,IdUser = b.IdUser
			,ContactStatus = f.NAME
			,LeadType = CWL.NAME
			,ContactName = ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '')
			,ContactEmail = ce.Email
			,ContactPhone = cp.Phone
			,ContactTag = ''
			,ContactDateCreated = CONVERT(VARCHAR, c.DateCreated, 101)
			,IdAgent = ISNULL(d.IdAgent, '')
			,AgentEmail = ISNULL(CASE 
					WHEN c.IdAccountGroup = 514
						AND b.IdLeadType = 25
						AND @IdNotificationType = 20
						THEN bo.NotificationEmail + ','
					ELSE ''
					END, '') + COALESCE(dbo.udf_Customization_GetAgentNotificationEmail(c.IdContact, @IdNotificationType), CASE 
					WHEN (
							c.IdAccountgroup = 10
							AND c.IdAccount = 696
							)
						THEN NULLIF(g.NotificationEmail, '')
					ELSE NULLIF(d.AgentEmail, '')
					END, CASE 
					WHEN c.IdAccountGroup = 514
						AND ISNULL(b.LeadFlag, '') <> 'Company Lead'
						THEN ''
					ELSE g.NotificationEmail
					END)
			,AgentName = CASE 
				WHEN c.IdAgent = ''
					THEN 'Administrator'
				ELSE LTRIM(RTRIM(ISNULL(d.AgentNameFirst, '') + ' ' + ISNULL(d.AgentNameLast, '')))
				END
			,AgentPhoneMobile = CASE 
				WHEN ISNULL(j.PrimaryPhone, '') <> ''
					THEN j.PrimaryPhone
				ELSE d.AgentPhoneMobile
				END
			,
			--WebsiteUrl   = '#', -- Temporary place holder, until refactor of Cache_ParentAccounts  
			WebsiteUrl = ISNULL(h.WebsiteURL, '#')
			,Comments = a.Comments
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo = g.TemplateHeaderLogo
			,ActionUrl = CASE 
				WHEN u.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'https://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact)
				END
			,IdNotificationPreference = ISNULL(j.IdNotificationPreference, 1)
			,TemplateHeaderLogoDark = REPLACE(g.TemplateHeaderLogo, '/bright/', '/dark/')
			,ReplyTo = 'https://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact) + '?action=reply-mail&mailto=' + ce.Email + '&idlead=' + CONVERT(VARCHAR, a.IdLead) + '&idagent =' + CONVERT(VARCHAR, ISNULL(d.IdAgent, '')) + CASE 
				WHEN lra.RecordType = 1
					THEN '&subject=Thank you for your inquiry on ' + ISNULL(lra.Address1, rl.Title)
				ELSE '&subject=Thank you for your message.'
				END
			,ClickHere = CASE WHEN c.IdAccountGroup=680 THEN 'https://cityhomes.com/agent-products' ELSE '' END
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken
		FROM dbo.Queue_EmailNotification a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.Configuration_LeadTypes e ON b.IdLeadType = e.IdLeadType
		INNER JOIN dbo.Configuration_Website_LeadTypes CWL ON CWL.IdLeadType = e.IdLeadType
			AND CWL.IdWebsite = 0
		CROSS APPLY (
			SELECT TOP 1 [Name]
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE c.IdContactStatus = IdContactStatus
			) f
		INNER JOIN dbo.#Configuration_Feature g WITH (NOLOCK) ON (
				c.IdAccount = g.IdAccount
				OR g.IdAccount = 0
				)
			AND c.IdAccountGroup = g.IdAccountGroup
		INNER JOIN dbo.Cache_ParentAccounts h WITH (NOLOCK) ON c.IdAccountGroup = h.IdAccountGroup
			AND c.IdAccount = h.IdAccount
		LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON d.IdAgent = c.IdAgent
			AND d.IdAccountGroup = c.IdAccountGroup
			AND (
				d.IdWebsite = h.IdWebsite
				OR d.IdWebsite = h.ClientIdWebSite
				OR d.IdAccountGroup = 680
				)
		LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation u WITH (NOLOCK) ON (
				u.IdAccount = c.IdAccount
				OR u.IdAccount = 0
				)
			AND u.IdAccountGroup = c.IdAccountGroup
		LEFT JOIN dbo.vw_AppUser_AppUserContexts j WITH (NOLOCK) ON d.IdAgent = j.IdAgent
			AND d.IdAccountGroup = j.IdAccountGroup
			AND j.RecordType = 2 -- Assume notification on agent level   
			AND j.DefaultContext = 1
		LEFT JOIN dbo.BHHS_Office_NotificationEmail bo WITH (NOLOCK) ON c.IdAccountGroup = bo.IdAccountGroup
			AND c.IdAccount = bo.IdAccount
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = h.ClientIdWebSite
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = h.ClientIdWebSite
		LEFT JOIN (
			SELECT IdLead
				,IdRecord
				,Address1
				,RecordType
				,ROW_NUMBER() OVER (
					PARTITION BY IdLead ORDER BY IdLeadRecordAssociation DESC
					) AS RowNum
			FROM LeadRecordAssociation
			) lra ON b.IdLead = lra.IdLead
			AND lra.RowNum = 1
		LEFT JOIN dbo.RecordLookup rl ON lra.IdRecord = rl.IdRecord
		WHERE a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND a.IdNotificationType = @IdNotificationType
			AND c.Active = 1
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND g.IdAccount <> 0
					AND u.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND cr.IdWebsite IS NULL
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE (IdAppuser = a.IdAppuser OR IdAgent = c.IdAgent) AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_Leads b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_Leads
	END

	IF @IdNotificationType IN (40)
	BEGIN
		DECLARE @NotificationType_40 TABLE (
			IdNotificationEmail INT
			,IdAccount INT
			,IdAccountGroup INT
			,IdLead INT
			,IdContact INT
			,IdUser INT
			,ContactStatus VARCHAR(100)
			,LeadType VARCHAR(100)
			,LeadDateLastActive DATETIME
			,ContactName NVARCHAR(100)
			,ContactEmail VARCHAR(150)
			,ContactPhone VARCHAR(100)
			,ContactTag VARCHAR(100)
			,ContactDateCreated VARCHAR(20)
			,IdAgent VARCHAR(50)
			,AgentEmail VARCHAR(150)
			,AgentName NVARCHAR(100)
			,AgentPhoneMobile VARCHAR(100)
			,WebsiteUrl VARCHAR(500)
			,Comments VARCHAR(MAX)
			,IdWebsite INT
			,TemplateHeaderLogo VARCHAR(500)
			,ActionUrl VARCHAR(500)
			,IdNotificationPreference INT
			,ReplyActionUrl VARCHAR(500)
			)

		INSERT INTO @NotificationType_40 (
			IdNotificationEmail
			,IdAccount
			,IdAccountGroup
			,IdLead
			,IdContact
			,IdUser
			,ContactStatus
			,LeadType
			,LeadDateLastActive
			,ContactName
			,ContactEmail
			,ContactPhone
			,ContactTag
			,ContactDateCreated
			,IdAgent
			,AgentEmail
			,AgentName
			,AgentPhoneMobile
			,WebsiteUrl
			,Comments
			,IdWebsite
			,TemplateHeaderLogo
			,ActionUrl
			,IdNotificationPreference
			,ReplyActionUrl
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = a.IdLead
			,IdContact = b.IdContact
			,IdUser = b.IdUser
			,ContactStatus = f.NAME
			,LeadType = CWL.NAME
			,LeadDateLastActive = b.DateLastActive
			,ContactName = ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '')
			,ContactEmail = ce.Email
			,ContactPhone = cp.Phone
			,ContactTag = STUFF((
					SELECT ',' + Con.NAME
					FROM ContactTag CT
					INNER JOIN Configuration_Tags con ON CT.IdTag = con.IdTag
					WHERE CT.IdContact = c.IdContact
						AND ISNULL(CT.Active, 1) = 1
					FOR XML PATH('')
					), 1, 1, '')
			,ContactDateCreated = CONVERT(VARCHAR, c.DateCreated, 101)
			,IdAgent = ISNULL(d.IdAgent, '')
			,AgentEmail = COALESCE(dbo.udf_Customization_GetAgentNotificationEmail(c.IdContact, @IdNotificationType), NULLIF(d.AgentEmail, ''), g.NotificationEmail)
			,AgentName = CASE 
				WHEN c.IdAgent = ''
					THEN 'Administrator'
				ELSE LTRIM(RTRIM(ISNULL(d.AgentNameFirst, '') + ' ' + ISNULL(d.AgentNameLast, '')))
				END
			,AgentPhoneMobile = CASE 
				WHEN ISNULL(j.PrimaryPhone, '') <> ''
					THEN j.PrimaryPhone
				ELSE d.AgentPhoneMobile
				END
			,
			--WebsiteUrl   = '#', -- Temporary place holder, until refactor of Cache_ParentAccounts  
			WebsiteUrl = ISNULL(h.WebsiteURL, '#')
			,Comments = a.Comments
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo = g.TemplateHeaderLogo
			,ActionUrl = CASE 
				WHEN u.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'https://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact)
				END
			,IdNotificationPreference = ISNULL(j.IdNotificationPreference, 1)
			,ReplyActionUrl = 'https://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact) + '?action=leadupdatereply&actiondata=' + CONVERT(VARCHAR, r.idleadactivity) ---+ '| http://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact) + '?action=leadupdatereply&actiondata=' + CONVERT(VARCHAR, r.idleadactivity)  
		FROM dbo.Queue_EmailNotification a
		LEFT JOIN RequestLeadUpdateActivityLog r ON r.IdNotificationEmail = a.IdNotificationEmail
		INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		LEFT JOIN dbo.Configuration_LeadTypes e ON b.IdLeadType = e.IdLeadType
		LEFT JOIN dbo.Configuration_Website_LeadTypes CWL ON CWL.IdLeadType = e.IdLeadType
			AND CWL.IdWebsite = 0
		CROSS APPLY (
			SELECT TOP 1 [Name]
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE c.IdContactStatus = IdContactStatus
			) f
		INNER JOIN dbo.Configuration_Feature g ON (
				c.IdAccount = g.IdAccount
				OR g.IdAccount = 0
				)
			AND c.IdAccountGroup = g.IdAccountGroup
		INNER JOIN dbo.Cache_ParentAccounts h ON c.IdAccountGroup = h.IdAccountGroup
			AND c.IdAccount = h.IdAccount
		LEFT JOIN dbo.Cache_Agent d ON d.IdAgent = c.IdAgent
			AND d.IdAccountGroup = c.IdAccountGroup
			AND (
				d.IdWebsite = h.IdWebsite
				OR d.IdWebsite = h.ClientIdWebSite
				)
		LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation u ON (
				u.IdAccount = c.IdAccount
				OR u.IdAccount = 0
				)
			AND u.IdAccountGroup = c.IdAccountGroup
		LEFT JOIN dbo.vw_AppUser_AppUserContexts j ON d.IdAgent = j.IdAgent
			AND d.IdAccountGroup = j.IdAccountGroup
			AND j.RecordType = 2 -- Assume notification on agent level  
			AND j.DefaultContext = 1
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = h.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = h.ClientIdWebSite
		WHERE a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND a.IdNotificationType = @IdNotificationType
			AND c.Active = 1
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND g.IdAccount <> 0
					AND u.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_40 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_40
	END

	IF @IdNotificationType IN (44)
	BEGIN
		DECLARE @NotificationType_44 TABLE (
			IdNotificationEmail INT
			,IdAccount INT
			,IdAccountGroup INT
			,IdLead INT
			,IdContact INT
			,ContactName NVARCHAR(100)
			,IdAgent VARCHAR(50)
			,AgentEmail VARCHAR(150)
			,AgentName NVARCHAR(100)
			,WebsiteUrl VARCHAR(500)
			,IdWebsite INT
			,TemplateHeaderLogo VARCHAR(500)
			,ActionUrl VARCHAR(500)
			,Requester_Email VARCHAR(500)
			,ReplyActivityComments VARCHAR(MAX)
			,ReplyActivityDate DATETIME
			)

		INSERT INTO @NotificationType_44 (
			IdNotificationEmail
			,IdAccount
			,IdAccountGroup
			,IdLead
			,IdContact
			,ContactName
			,IdAgent
			,AgentEmail
			,AgentName
			,WebsiteUrl
			,IdWebsite
			,TemplateHeaderLogo
			,ActionUrl
			,Requester_Email
			,ReplyActivityComments
			,ReplyActivityDate
			)
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = a.IdLead
			,IdContact = b.IdContact
			,ContactName = ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '')
			,IdAgent = ISNULL(d.IdAgent, '')
			,AgentEmail = d.AgentEmail
			,AgentName = CASE 
				WHEN c.IdAgent = ''
					THEN 'Administrator'
				ELSE LTRIM(RTRIM(ISNULL(d.AgentNameFirst, '') + ' ' + ISNULL(d.AgentNameLast, '')))
				END
			,WebsiteUrl = ISNULL(h.WebsiteURL, '#')
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo = g.TemplateHeaderLogo
			,ActionUrl = CASE 
				WHEN u.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'https://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact)
				END
			,Requester_Email = AP.Email
			,ReplyActivityComments = LA.Comments
			,ReplyActivityDate = LA.DateCreated
		FROM dbo.Queue_EmailNotification a
		LEFT JOIN RequestLeadUpdateActivityLog L WITH (NOLOCK) ON L.IdNotificationEmail_Reply = A.IdNotificationEmail
		LEFT JOIN LeadActivity LA WITH (NOLOCK) ON LA.IdLeadActivity = L.IdLeadActivity_ReplyToRequestUpdate
		LEFT JOIN LeadActivity LaRe WITH (NOLOCK) ON LaRe.IdLeadActivity = L.IdLeadActivity
		LEFT JOIN AppUser AP WITH (NOLOCK) ON AP.IdAppUser = LaRe.IdAppUser
		INNER JOIN dbo.Lead b ON la.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		INNER JOIN dbo.Configuration_Feature g ON (
				c.IdAccount = g.IdAccount
				OR g.IdAccount = 0
				)
			AND c.IdAccountGroup = g.IdAccountGroup
		INNER JOIN dbo.Cache_ParentAccounts h ON c.IdAccountGroup = h.IdAccountGroup
			AND c.IdAccount = h.IdAccount
		LEFT JOIN dbo.Cache_Agent d ON d.IdAgent = c.IdAgent
			AND d.IdAccountGroup = c.IdAccountGroup
			AND (
				d.IdWebsite = h.IdWebsite
				OR d.IdWebsite = h.ClientIdWebSite
				)
		LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation u ON (
				u.IdAccount = c.IdAccount
				OR u.IdAccount = 0
				)
			AND u.IdAccountGroup = c.IdAccountGroup
		LEFT JOIN dbo.vw_AppUser_AppUserContexts j ON d.IdAgent = j.IdAgent
			AND d.IdAccountGroup = j.IdAccountGroup
			AND j.RecordType = 2 -- Assume notification on agent level  
			AND j.DefaultContext = 1
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = h.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = h.ClientIdWebSite
		WHERE a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND a.IdNotificationType = @IdNotificationType
			AND c.Active = 1
			AND cr.IdWebsite IS NULL
			AND LA.ActivityType = @ActivityType
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND g.IdAccount <> 0
					AND u.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_44 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_44
	END

	IF @IdNotificationType = 100
	BEGIN
		EXEC dbo.usp_Utility_AE_ProjectManager_ProcessNotificationEmail

		SELECT 100 AS IdNotificationType
	END

	IF @IdNotificationType IN (
			1
			,2
			,3
			,4
			,5
			,6
			,7
			,8
			,9
			,14
			,15
			,30
			,31
			,17
			,18
			)
	BEGIN
		DECLARE @NotificationType_Users TABLE (
			FirstName NVARCHAR(100)
			,LastName NVARCHAR(100)
			,Name NVARCHAR(100)
			,AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,HostName VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,ClickHere VARCHAR(500)
			,UpdatePropertyWebsite VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			,UpdatePassword NVARCHAR(500)
			,PropertyDomain NVARCHAR(500)
			,Subject NVARCHAR(MAX)
			,DateUpdated Datetime
			,PropertyAddress VARCHAR(500)
			,UpdatePropertyWebsiteLink VARCHAR(500)
			,SupportServiceLink VARCHAR(500)
			,PropertyWebsiteDomainName VARCHAR(500)
			,AgentWebsiteLink VARCHAR(500)
			,AgentProfilePicture VARCHAR(500)
			)

		INSERT INTO @NotificationType_Users (
			FirstName
			,LastName
			,Name
			,AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,HostName
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,ClickHere
			,UpdatePropertyWebsite
			,Unsubscribe
			,UpdatePassword
			,PropertyDomain
			,Subject
			,DateUpdated
			,PropertyAddress
			,UpdatePropertyWebsiteLink
			,SupportServiceLink
			,PropertyWebsiteDomainName
			,AgentWebsiteLink
			,AgentProfilePicture
			)
		SELECT DISTINCT b.FirstName
			,b.LastName
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](REPLACE(a.NotificationData,'{"Message":',''), 'Name') AS Name
			,AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,d.WebsiteUrl AS HostName
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,a.NotificationData
			,a.Comments
			,a.IdNotificationEmail
			,CASE WHEN b.IdAccountGroup = 680 THEN 'https://cityhomes.com/agent-products' ELSE '' END
			,'https://velocity.site/ListingDetail/'+ pw.IdListing +'?action=updatePropertyWebsite'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken
			,UpdatePassword = CASE WHEN @IdNotificationType=2 THEN  ISNULL(CANL.UpdatePasswordLink_Pre,'')+ATLTD.Token+ISNULL(UpdatePasswordLink_Post,'')
			ELSE ISNULL(CANL.UpdatePasswordLink_Pre,'')+ATLTD1.Token+ISNULL(UpdatePasswordLink_Post,'') END
			,PropertyDomain = (SELECT VALUE FROM OpenJson(a.NotificationData) where [key] = 'PropertyWebsiteUrl')
			,Subject = CASE WHEN CP.IdWebsite = 180 AND a.IdNotificationType = 8 THEN (SELECT VALUE FROM OpenJson(pw.ResponseLog) where [key] = 'Address') +' Property Website Is Live' 

			ELSE '' END
			,b.DateUpdated
			,PropertyAddress=CASE WHEN ISNULL(pw.ListingAddress,'') <>'' THEN LEFT(SUBSTRING(pw.ListingAddress, 1, LEN(pw.ListingAddress) - CHARINDEX(' ', REVERSE(pw.ListingAddress))), LEN(SUBSTRING(pw.ListingAddress, 1, LEN(pw.ListingAddress) - CHARINDEX(' ', REVERSE(pw.ListingAddress)))) - 1) ELSE '' END
			,UpdatePropertyWebsiteLink=ISNULL(CANL.PropertyWebsiteLink_Pre,'')+ATLTD1.Token+'/DashboardPage%3Faction%3DupdatePropertyWebsite%2526idListing%3D'+Pw.IdListing
			,SupportServiceLink = ISNULL(CANL.PropertyWebsiteLink_Pre,'')+ATLTD1.Token+'/DashboardPage%3Faction%3DsupportServiceRequest'
			,PropertyWebsiteDomainName = REPLACE((SELECT VALUE FROM OpenJson(a.NotificationData) where [key] = 'PropertyWebsiteUrl'),'http://','')
			,AgentWebsiteLink = ISNULL(CANL.PropertyWebsiteLink_Pre,'')+ATLTD1.Token+'/AgentWebsitePage%3Faction%3Dwelcome'
			,CASE 
				WHEN ISNULL(p.ProfileRoundelImageUrl,'')<>''
					THEN ISNULL(p.ProfileRoundelImageUrl, '')
				ELSE p.ProfileImageUrl
				END AgentProfilePicture
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation d ON b.IdAccountGroup = d.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = d.IdAccount
				OR d.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN PropertyWebsiteRequest pw on pw.idappuser=a.IdAppUser and pw.IdRequest= CASE WHEN a.NotificationData like '%Idrequest%'  THEN  TRIM(REPLACE( SUBSTRING(NotificationData, CHARINDEX('Idrequest',NotificationData)+11,LEN(NotificationData)-2),'}','')) ELSE 0 END		
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_AgentNewListings CANL WITH (NOLOCK) ON cp.IdWebsite = CANL.IdWebsite
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD WITH (NOLOCK) ON dbo.[udf_CRM_GetConfigurationInfoKeyValue](REPLACE(a.NotificationData,'{"Message":',''), 'Email') = ATLTD.LoginEmail AND ATLTD.IdAccountGroup=cp.IdAccountGroup
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD1 WITH (NOLOCK) ON a.IdAppUser=ATLTD1.IdAppUser
		LEFT JOIN AppUser_ProfileInfo p WITH (NOLOCK) ON p.IdAppUser = b.IdAppUser		
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_Users b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_Users
	END


	IF @IdNotificationType =68
	BEGIN
		DECLARE @NotificationType_Users_68 TABLE (
			FirstName NVARCHAR(100)
			,LastName NVARCHAR(100)
			,Name NVARCHAR(100)
			,AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,HostName VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,ClickHere VARCHAR(500)
			,UpdatePropertyWebsite VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			,UpdatePassword NVARCHAR(500)
			,PropertyDomain NVARCHAR(500)
			,Subject NVARCHAR(MAX)
			,DateUpdated Datetime
			)

		INSERT INTO @NotificationType_Users_68 (
			FirstName
			,LastName
			,Name
			,AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,HostName
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,ClickHere
			,UpdatePropertyWebsite
			,Unsubscribe
			,UpdatePassword
			,DateUpdated
			)
		SELECT DISTINCT b.FirstName
			,b.LastName
			,Name = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,d.WebsiteUrl AS HostName
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,a.NotificationData
			,a.Comments
			,a.IdNotificationEmail
			,CASE WHEN b.IdAccountGroup = 680 THEN 'https://cityhomes.com/agent-products' ELSE '' END
			,'https://velocity.site/ListingDetail/'+ pw.IdListing +'?action=updatePropertyWebsite'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken
			,UpdatePassword = ISNULL(CANL.UpdatePasswordLink_Pre,'')+ATLTD1.Token+ISNULL(UpdatePasswordLink_Post,'') 
			,b.DateUpdated
			
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation d ON b.IdAccountGroup = d.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = d.IdAccount
				OR d.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN PropertyWebsiteRequest pw on pw.idappuser=a.IdAppUser and pw.IdRequest= CASE WHEN a.NotificationData like '%Idrequest%'  THEN  TRIM(REPLACE( SUBSTRING(NotificationData, CHARINDEX('Idrequest',NotificationData)+11,LEN(NotificationData)-2),'}','')) ELSE 0 END		
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_AgentNewListings CANL WITH (NOLOCK) ON cp.IdWebsite = CANL.IdWebsite
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD WITH (NOLOCK) ON dbo.[udf_CRM_GetConfigurationInfoKeyValue](REPLACE(a.NotificationData,'{"Message":',''), 'Email') = ATLTD.LoginEmail AND ATLTD.IdAccountGroup=cp.IdAccountGroup
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD1 WITH (NOLOCK) ON a.IdAppUser=ATLTD1.IdAppUser
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_Users_68 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_Users_68
	END

	IF @IdNotificationType = 13
	BEGIN
		DECLARE @NotificationType_13 TABLE (
			FirstName NVARCHAR(100)
			,LastName NVARCHAR(100)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,ActionUrl VARCHAR(500)
			,CampainName VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_13 (
			FirstName
			,LastName
			,AgentEmail
			,TemplateHeaderLogo
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,ActionUrl
			,CampainName
			,Unsubscribe
			)
		SELECT b.FirstName
			,b.LastName
			,CASE 
				WHEN ISNULL(b.ContactEmail, '') <> ''
					AND b.IsEmailSESVerfied = 1
					THEN b.ContactEmail
				ELSE b.Email
				END AS AgentEmail
			,c.TemplateHeaderLogo
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,a.NotificationData
			,a.IdNotificationEmail
			,CASE 
				WHEN cp.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'https://' + cp.WebsiteUrl + '/CampaignDetail/' + a.NotificationData
				END
			,ca.Name
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken
		FROM Queue_EmailNotification a
		INNER JOIN Campaign ca ON Convert(INT, a.NotificationData) = ca.IdCampaign
		INNER JOIN Queue_DripEmail qd ON ca.IdCampaign = qd.IdCampaign
		INNER JOIN AppUser au ON qd.AuthenticationToken = au.AuthenticationToken
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON au.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation d ON b.IdAccountGroup = d.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = d.IdAccount
				OR d.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_13 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_13
	END

	IF @IdNotificationType = 51
	BEGIN
		DECLARE @NotificationType_51 TABLE (
			AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,AgentWebsiteUrl VARCHAR(500)
			,AgentProfileUrl VARCHAR(500)
			,ClickHere VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_51 (
			AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,AgentWebsiteUrl
			,AgentProfileUrl
			,ClickHere
			,Unsubscribe
			)
		SELECT AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,'{}'
			,a.Comments
			,a.IdNotificationEmail
			,CASE 
				WHEN CA.AgentUrl LIKE '%http%'
					THEN CA.AgentUrl
				ELSE 'https://' + CA.AgentUrl + '.' + CASE 
						WHEN d.WebsiteUrl LIKE '%www%'
							THEN REPLACE(d.WebsiteUrl, 'www', '')
						ELSE d.WebsiteUrl
						END
				END
			,'https://' + CASE 
				WHEN d.WebsiteUrl LIKE '%www%'
					THEN REPLACE(d.WebsiteUrl, 'www', '')
				ELSE d.WebsiteUrl
				END + '/agent/' + CAST(cp.ClientIdWebSite AS VARCHAR) + '-a-' + b.IdAgent
			,'https://cityhomes.com/agent-products'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken 
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Cache_Agent CA ON CA.IdAgent = B.IdAgent
			AND CA.IdAccountGroup = b.IdAccountGroup
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		INNER JOIN vw_CMS_WebsiteURLsPerId d ON d.IdWebsite = cp.ClientIdWebSite
			AND d.IsDefault = 1
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_51 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_51
	END

	IF @IdNotificationType = 52
	BEGIN
		DECLARE @NotificationType_52 TABLE (
			AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,PackageName VARCHAR(150)
			,ClickHere VARCHAR(500)
			,PropertyWebsiteCreation VARCHAR(500)
			,AgentProfileUpdate VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			,AgentProfilePicture VARCHAR(500)
			)

		INSERT INTO @NotificationType_52 (
			AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,PackageName
			,ClickHere
			,PropertyWebsiteCreation
			,AgentProfileUpdate
			,Unsubscribe
			,AgentProfilePicture
			)
		SELECT AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,'{}'
			,a.Comments
			,a.IdNotificationEmail
			,''
			,'https://cityhomes.com/agent-products'			
			,'https://velocity.site/dashboardpage?action=createPropertyWebsite'
			,'https://velocity.site/dashboardpage?action=updateProfile'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken 
			,CASE 
				WHEN ISNULL(p.ProfileRoundelImageUrl,'')<>''
					THEN ISNULL(p.ProfileRoundelImageUrl, '')
				ELSE p.ProfileImageUrl
				END AgentProfilePicture
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		
		LEFT JOIN AppUser_ProfileInfo p WITH (NOLOCK) ON p.IdAppUser = b.IdAppUser	
				WHERE a.IdNotificationType = @IdNotificationType

			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_52 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_52
	END

	IF @IdNotificationType  = 53
	BEGIN
		DECLARE @NotificationType_53 TABLE (
			AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,PropertyWebsiteLink VARCHAR(500)			
			,ClickHere VARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			,PackageName VARCHAR(500)
			)

		INSERT INTO @NotificationType_53 (
			AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,PropertyWebsiteLink			
			,ClickHere	
			,Unsubscribe
			,PackageName
			)
		SELECT AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,'{}'
			,a.Comments
			,a.IdNotificationEmail	
			,'https://' + ISNULL(P.DedicatedDomain, P.InitialDedicatedDomain)
			,'https://cityhomes.com/agent-products'		
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken 
			,'Property Website'
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN Listing_PropertyWebsite P ON P.IdListing = a.NotificationData
		LEFT JOIN dbo.Configuration_RedisClients cr WITH (NOLOCK) ON cr.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND cr.IdWebsite IS NULL
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_53 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_53
	END

	IF @IdNotificationType = 16
	BEGIN
		DECLARE @NotificationType_16 TABLE (
			AgentFirstName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,ListingAddress NVARCHAR(500)
			,[Address] NVARCHAR(500)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,PropertyWebsiteLink NVARCHAR(500)
			,Subject NVARCHAR(MAX)
			,IdNotificationType INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,IdAccountGroup INT
			,IdAccount INT
			,OfficeName NVARCHAR(500)
			,Address1 NVARCHAR(500)
			,Address2 NVARCHAR(500)
			,AgentName NVARCHAR(500)
			,ClickHere  NVARCHAR(500)
			,PropertyWebsiteMontlyCharge INT
			,Unsubscribe NVARCHAR(500)
			,PropertyWebsiteCreateLink NVARCHAR(500)
			)

		INSERT INTO @NotificationType_16 (
			AgentFirstName
			,AgentEmail
			,ListingAddress
			,[Address]
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,PropertyWebsiteLink
			,Subject
			,IdNotificationType
			,NotificationData
			,Comments
			,IdNotificationEmail
			,IdAccountGroup
			,IdAccount
			,OfficeName
			,Address1
			,Address2
			,AgentName
			,ClickHere
			,PropertyWebsiteMontlyCharge
			,Unsubscribe
			,PropertyWebsiteCreateLink
			)
		SELECT AgentFirstName = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentName')
			,AgentEmail = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentEmail')
			---,AgentEmail=b.Email

			,ListingAddress = REPLACE(ISNULL(ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingAddress'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingCity'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingState'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingZip'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingCountry'), ''), ''), ', ,', ',')
			,[Address] = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'Address')
			,TemplateHeaderLogo = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'TemplateHeaderLogo')
			,TemplateHeaderLogoDark = 'https:' + REPLACE(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'TemplateHeaderLogo'), '/bright/', '/dark/')
			,PropertyWebsiteLink = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ClientURL') + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdListing') + '?referer=mylistingmanager&action=showpropertywebsite'
			,Subject = 'Impress Your Seller: ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'Address'), '') 
			,a.IdNotificationType
			,a.NotificationData
			,a.Comments
			,a.IdNotificationEmail
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccountgroup') AS IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccountgroup'), dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccount')) AS IdAccount
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'OfficeName') AS OfficeName
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentAddress1') AS Address1
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentAddress2') AS Address2
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentFullName') AS AgentName
			,'https://cityhomes.com/agent-products'
			,5
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken 
			,PropertyWebsiteCreateLink = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'PropertyWebsiteCreateLink')
		FROM Queue_EmailNotification a
		--inner join AppUser b
		--on a.IdAppUser=b.IdAppUser
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
				AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE (IdAppuser = a.IdAppuser OR IdAgent = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAgent')) AND IdNotificationType = a.IdNotificationType)



		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_16 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_16
	END
	
	IF @IdNotificationType = 55
	BEGIN
		DECLARE @NotificationType_55 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)
			,AgentProfilePicture VARCHAR(500)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,AgentProfileUpdate VARCHAR(500)
			,ClickHere NVARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_55 (
			AgentName
			,AgentEmail
			,IdAgent
			,AgentProfilePicture
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,Comments
			,IdNotificationEmail
			,AgentProfileUpdate
			,ClickHere
			,Unsubscribe
			)
		SELECT ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '') AS AgentName
			,a.Email
			,a.IdAgent
			,CASE 
				WHEN ISNULL(p.ProfileRoundelImageUrl,'')<>''
					THEN ISNULL(p.ProfileRoundelImageUrl, '')
				ELSE p.ProfileImageUrl
				END AgentProfilePicture
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,'{}'
			,b.Comments
			,IdNotificationEmail
			,'https://velocity.site/dashboardpage?action=updateProfile'			
			,'https://gabrielstechnology.com/real-estate-crm/'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser	
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount		
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN AppUser_ProfileInfo p WITH (NOLOCK) ON p.IdAppUser = a.IdAppUser		
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'
			AND IdNotificationType = @IdNotificationType
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)	
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_55 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_55

	END
	
	IF @IdNotificationType = 56
	BEGIN
		DECLARE @NotificationType_56 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,IdListing VARCHAR(200)
			,ListingAddress VARCHAR(200)
			,ClickHere NVARCHAR(500)
			,Link NVARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_56 (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,IdListing
			,ListingAddress
			,ClickHere
			,Link
			,Unsubscribe
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,'{}'			
			,b.IdNotificationEmail
			,pw.IdListing
			,(SELECT TOP 1  ListingAddress FROM PropertyWebsiteRequest pr WHERE pr.IdListing = Pw.IdListing  ORDER BY DateCreated DESC)
			,'https://cityhomes.com/agent-products'
			,'https://velocity.site/ListingDetail/'+ p.IdListing +'?referer=mylistingmanager'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
	    INNER JOIN Payments_Logs P ON P.IdAppuser= a.IdAppUser
		INNER JOIN PropertyWebsiteRequest pw WITH (NOLOCK) ON pw.IdAppUser = a.IdAppUser  
           AND pw.IdListing = p.IdListing  AND b.Comments=p.IdListing
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON  UR.IdAccountGroup = c.IdAccountGroup	
			AND ( UR.IdAccount = c.IdAccount
					OR UR.IdAccount = 0
					)
			LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_56 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_56

	END

	IF @IdNotificationType IN ( 57,58)
	BEGIN
		DECLARE @NotificationType_PostEmailsForCityHomeUsers TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,[Login] NVARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_PostEmailsForCityHomeUsers (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,[Login]
			,Unsubscribe
			)
			SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,'{}'			
			,b.IdNotificationEmail
			,'https://cityhomes.com/agent-products'
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON  UR.IdAccountGroup = c.IdAccountGroup	
			AND ( UR.IdAccount = c.IdAccount
					OR UR.IdAccount = 0
					)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_PostEmailsForCityHomeUsers b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_PostEmailsForCityHomeUsers
		END

	IF @IdNotificationType IN ( 59,60)
	BEGIN
		DECLARE @NotificationType_NotPurchased TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,[Subject] VARCHAR(100)
			,Product VARCHAR(500)
			,Link NVARCHAR(500)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_NotPurchased (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,[Subject]
			,Product
			,Link
			,Unsubscribe
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,'{}'
			,b.IdNotificationEmail
			,b.Subject			
			,CP.DisplayName
			,'https://' + UR.WebsiteUrl
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts ca ON a.IdAccountGroup = ca.IdAccountGroup
			AND a.IdAccount = ca.IdAccount
	    INNER JOIN Payments_Logs P WITH (NOLOCK) ON P.IdAppuser= a.IdAppUser AND P.PaymentStatus = 'unpaid'
		INNER JOIN Configuration_PaymentTypes CP ON CP.IdPaymentType = P.IdPaymentType		
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON  UR.IdAccountGroup = c.IdAccountGroup	
			AND ( UR.IdAccount = c.IdAccount
					OR UR.IdAccount = 0
					)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = ca.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType
			AND CP.DisplayName = CASE WHEN  @IdNotificationType = 59 THEN   'Velocity CRM' WHEN @IdNotificationType = 60 THEN 'Agent Website' END			
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_NotPurchased b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_NotPurchased

	END
	IF @IdNotificationType IN ( 61,62,63)
	BEGIN
		DECLARE @NotificationType_FollowUpList TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT	
			,[Subject] VARCHAR(100)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_FollowUpList (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,[Subject]
			,Unsubscribe
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,b.NotificationData			
			,b.IdNotificationEmail
			,b.Subject
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount		
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON  UR.IdAccountGroup = c.IdAccountGroup	
			AND ( UR.IdAccount = c.IdAccount
					OR UR.IdAccount = 0
					)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType					
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_FollowUpList b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_FollowUpList

	END
	IF @IdNotificationType = 64
	BEGIN
		DECLARE @NotificationType_64 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT	
			,PackageName VARCHAR(100)
			,Unsubscribe NVARCHAR(500)
			)

		INSERT INTO @NotificationType_64 (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,PackageName
			,Unsubscribe
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,'{}'		
			,b.IdNotificationEmail
			,CP.DisplayName
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken 
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser	
		INNER JOIN Cache_ParentAccounts ca ON a.IdAccountGroup = ca.IdAccountGroup
			AND a.IdAccount = ca.IdAccount
		INNER JOIN Payments_Logs P WITH (NOLOCK) ON P.IdAppUser=b.IdAppUser AND P.PaymentStatus='paid' AND P.SubscriptionId = b.Comments
		INNER JOIN Configuration_PaymentTypes CP ON CP.IdPaymentType=P.IdPaymentType
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON  UR.IdAccountGroup = c.IdAccountGroup	
			AND ( UR.IdAccount = c.IdAccount
					OR UR.IdAccount = 0
					)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = ca.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType					
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = b.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_64 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_64

	END

	IF @IdNotificationType = 65
	BEGIN
		DECLARE @NotificationType_65 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT	
			)
			
		INSERT INTO @NotificationType_65 (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			)	
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,b.NotificationData	
			,b.IdNotificationEmail
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType	
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_65 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_65

	END

	IF @IdNotificationType = 66
	BEGIN
		DECLARE @NotificationType_66 TABLE (
			AgentEmail VARCHAR(150) 
			,ListingAddress NVARCHAR(500) 
			,[Address] NVARCHAR(300)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,Subject NVARCHAR(MAX)
			,IdNotificationType INT
			,NotificationData VARCHAR(MAX)
			,Comments VARCHAR(MAX)
			,IdNotificationEmail INT
			,IdAccountGroup INT
			,IdAccount INT
			,OfficeName NVARCHAR(500)
			,Address1 NVARCHAR(500)
			,Address2 NVARCHAR(500)
			,AgentName NVARCHAR(500) 
			,Unsubscribe NVARCHAR(500)
			,PropertyWebsiteCreateLink NVARCHAR(500)
			)
			INSERT INTO @NotificationType_66 (
			AgentEmail 
			,ListingAddress 
			,[Address] 
			,TemplateHeaderLogo 
			,TemplateHeaderLogoDark 
			,Subject 
			,IdNotificationType 
			,NotificationData 
			,Comments 
			,IdNotificationEmail 
			,IdAccountGroup 
			,IdAccount 
			,OfficeName 
			,Address1 
			,Address2 
			,AgentName 
			,Unsubscribe 
			,PropertyWebsiteCreateLink 
			)
			SELECT AgentEmail = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentEmail')
			,ListingAddress = REPLACE(ISNULL(ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingAddress'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingCity'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingState'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingZip'), '') + ', ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'ListingCountry'), ''), ''), ', ,', ',')
			,[Address] = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'Address')
			,TemplateHeaderLogo = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'TemplateHeaderLogo')
			,TemplateHeaderLogoDark = 'https:' + REPLACE(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'TemplateHeaderLogo'), '/bright/', '/dark/')
			,Subject = 'Don''t Forget: ' + ISNULL(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'Address'), '') 
			,a.IdNotificationType
			,a.NotificationData
			,a.Comments
			,a.IdNotificationEmail
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccountgroup') AS IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccountgroup'), dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAccount')) AS IdAccount
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'OfficeName')
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentAddress1')
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentAddress2')
			,dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'AgentFullName')
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken 
			,PropertyWebsiteCreateLink = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'PropertyWebsiteCreateLink')
		FROM Queue_EmailNotification a
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			 AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE (IdAppuser = a.IdAppuser OR IdAgent = dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdAgent')) AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_66 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_66
	END

	IF @IdNotificationType IN (
			67
			,69
			,70
			,84
			)
	BEGIN
		DECLARE @NotificationType_67 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,Unsubscribe NVARCHAR(500)
			,UpdatePassword NVARCHAR(500)
			,AgentWebsiteUrl NVARCHAR(500)
			,[Subject] VARCHAR(100)
			,SubscriptionType VARCHAR(200)
			,DatePurchased DATETIME
			,LoginLink NVARCHAR(500)
			,SupportServiceLink NVARCHAR(500)
			)

		INSERT INTO @NotificationType_67 (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,Unsubscribe
			,UpdatePassword
			,AgentWebsiteUrl
			,[Subject]
			,SubscriptionType
			,DatePurchased
			,LoginLink
			,SupportServiceLink
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,b.NotificationData
			,b.IdNotificationEmail
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl') + '/unsubscribe?verificationcode=' + b.PublicAccessToken
			,UpdatePassword = ISNULL(CANL.UpdatePasswordLink_Pre, '') + ATLTD.Token + ISNULL(UpdatePasswordLink_Post, '')
			,a.AgentWebsiteUrl
			,b.Comments
			,'Monthly'
			,CONVERT(DATE, a.DateCreated)
			,ATLTD.LoginLink
			,'https://' + UR.WebsiteUrl + '/login_with_email/' + ATLTD.Token + '/supportservice'
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON UR.IdAccountGroup = c.IdAccountGroup
			AND (
				UR.IdAccount = c.IdAccount
				OR UR.IdAccount = 0
				)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_AgentNewListings CANL WITH (NOLOCK) ON cp.IdWebsite = CANL.IdWebsite
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD WITH (NOLOCK) ON a.IdAppUser = ATLTD.IdAppuser
		WHERE a.ActiveContext = 1
			AND Active = 'Y'
			AND b.IdNotificationType = @IdNotificationType
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM [Configuration_UnsubscribedNotifications]
				WHERE IdAppuser = a.IdAppuser
					AND IdNotificationType = b.IdNotificationType
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_67 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_67
	END
	
	IF @IdNotificationType IN (71,72,73,74,75,76,77,78,79,80,81)
	BEGIN
		DECLARE @NotificationType_71 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,Unsubscribe NVARCHAR(500)
			,GTSAssignee VARCHAR(500)
			,TicketId INT
			,DateCreated DATETIME
			,ProductType VARCHAR(100)
			,TicketType VARCHAR(100)
			,RequestURL VARCHAR(500)
			,CompanyName VARCHAR(500)
			,Name VARCHAR(500)
			,Email VARCHAR(100)
			,AddCommentURL VARCHAR(500)
			)

		INSERT INTO @NotificationType_71 (
			AgentName
			,AgentEmail
			,IdAgent
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,Unsubscribe
			,GTSAssignee
			,TicketId
			,DateCreated
			,ProductType
			,TicketType
			,RequestURL
			,CompanyName
			,Name
			,Email
			,AddCommentURL
			)
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,b.NotificationData
			,b.IdNotificationEmail
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl') + '/unsubscribe?verificationcode=' + b.PublicAccessToken
			,ISNULL(TRIM(z.FirstName), '') + ' ' + ISNULL(TRIM(z.LastName), '')
			,ST.IdTicket
			,ST.DateCreated
			,PT.Name
			,TT.Name
			,'https://' + UR.WebsiteUrl + '/supportservice'
			,X.AccountName
			,ISNULL(TRIM(Y.FirstName), '') + ' ' + ISNULL(TRIM(Y.LastName), '')
			,Y.Email
			,'https://' + UR.WebsiteUrl + '/supportservice'
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN Configuration_AccountGroupCRMUrlAssociation UR ON UR.IdAccountGroup = c.IdAccountGroup
			AND (
				UR.IdAccount = c.IdAccount
				OR UR.IdAccount = 0
				)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		INNER JOIN SupportService_Tickets ST WITH (NOLOCK) ON ST.IdTicket = b.Comments
		LEFT JOIN vw_AppUser_AppUserContexts z WITH (NOLOCK) ON ST.GTSAssignee = z.IdAppUser
			AND z.ActiveContext = 1
		LEFT JOIN Configuration_SupportService_ProductTypes PT WITH (NOLOCK) ON ST.IdProductType = PT.IdProductType
		LEFT JOIN Configuration_SupportService_TicketTypes TT WITH (NOLOCK) ON ST.IdTicketType = TT.IdTicketType
		LEFT JOIN vw_AppUser_AppUserContexts Y WITH (NOLOCK) ON ST.IdAppUser = Y.IdAppUser
			AND Y.ActiveContext = 1
		LEFT JOIN Cache_ParentAccounts X WITH (NOLOCK) ON Y.IdAccountGroup = X.IdAccountGroup
			AND X.IdAccount = Y.IdAccount
		WHERE a.ActiveContext = 1
			AND a.Active = 'Y'
			AND b.IdNotificationType = @IdNotificationType
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM [Configuration_UnsubscribedNotifications]
				WHERE IdAppuser = a.IdAppuser
					AND IdNotificationType = b.IdNotificationType
				)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_71 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_71
	END

	IF @IdNotificationType = 82
	BEGIN
		DECLARE @NotificationType_82 TABLE (
			AgentName VARCHAR(255)
			,AgentEmail VARCHAR(150)
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,IdNotificationEmail INT
			,Unsubscribe NVARCHAR(500)
			,Subject NVARCHAR(MAX)
			,PropertyAddress VARCHAR(500)
			,SupportServiceLink VARCHAR(500)
			,PropertyWebsiteDomainName VARCHAR(500)
			,PropertyWebsiteCreateLink VARCHAR(500)
			)

		INSERT INTO @NotificationType_82 (
			AgentName
			,AgentEmail
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,IdNotificationEmail
			,Unsubscribe
			,Subject
			,PropertyAddress
			,SupportServiceLink
			,PropertyWebsiteDomainName
			,PropertyWebsiteCreateLink
			)
		SELECT DISTINCT
			AgentName = LTRIM(RTRIM(ISNULL(b.FirstName + ' ' + b.LastName, '')))
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,a.IdNotificationType
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,a.IdNotificationEmail
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + a.PublicAccessToken
			,Subject = 'Property Website Canceled Subscription'
			,PropertyAddress=CASE WHEN ISNULL(pw.ListingAddress,'') <>'' THEN LEFT(SUBSTRING(pw.ListingAddress, 1, LEN(pw.ListingAddress) - CHARINDEX(' ', REVERSE(pw.ListingAddress))), LEN(SUBSTRING(pw.ListingAddress, 1, LEN(pw.ListingAddress) - CHARINDEX(' ', REVERSE(pw.ListingAddress)))) - 1) ELSE '' END
			,SupportServiceLink = ISNULL(CANL.PropertyWebsiteLink_Pre,'')+ATLTD1.Token+'/DashboardPage%3Faction%3DsupportServiceRequest'
			,PropertyWebsiteDomainName = 'https://'+(SELECT VALUE FROM OpenJson(pw.Responselog) where [key] = 'WebsiteUrl')
			,PropertyWebsiteCreateLink = 'https:' + dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'PropertyWebsiteCreateLink')
		FROM Queue_EmailNotification a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
			AND b.DefaultContext = 1
		INNER JOIN Configuration_Feature c ON b.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		LEFT JOIN PropertyWebsiteRequest pw on pw.idappuser=a.IdAppUser and pw.IdRequest= dbo.[udf_CRM_GetConfigurationInfoKeyValue](a.NotificationData, 'IdRequest')
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		LEFT JOIN dbo.Configuration_AgentNewListings CANL WITH (NOLOCK) ON cp.IdWebsite = CANL.IdWebsite
		LEFT JOIN dbo.AppUser_TemporaryLoginTokenDetails ATLTD1 WITH (NOLOCK) ON a.IdAppUser=ATLTD1.IdAppUser
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = a.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_82 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_82
	END

	IF @IdNotificationType IN (83,85)
	BEGIN
		DECLARE @NotificationType_8385 TABLE (
			AgentName VARCHAR(500)
			,AgentEmail VARCHAR(100)
			,IdAgent VARCHAR(100)			
			,TemplateHeaderLogo VARCHAR(500)
			,TemplateHeaderLogoDark VARCHAR(500)
			,IdNotificationType INT
			,IdAccountGroup INT
			,IdAccount INT
			,NotificationData VARCHAR(MAX)
			,IdNotificationEmail INT
			,Unsubscribe NVARCHAR(500)
			,[Subject] VARCHAR(100)		
			,MLSName NVARCHAR(500)
			)
			
		INSERT INTO @NotificationType_8385 (
			AgentName
			,AgentEmail
			,IdAgent
			,TemplateHeaderLogo
			,TemplateHeaderLogoDark
			,IdNotificationType
			,IdAccountGroup
			,IdAccount
			,NotificationData
			,IdNotificationEmail
			,Unsubscribe
			,[Subject]
			,MLSName
			)	
		SELECT DISTINCT ISNULL(TRIM(a.FirstName), '') + ' ' + ISNULL(TRIM(a.LastName), '') AS AgentName
			,a.Email
			,a.IdAgent			
			,c.TemplateHeaderLogo
			,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
			,b.IdNotificationType
			,a.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
			,b.NotificationData	
			,b.IdNotificationEmail
			,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken
			,b.Comments
			,MLSName = dbo.[udf_CRM_GetConfigurationInfoKeyValue](b.NotificationData, 'MLSName')
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
				OR c.IdAccount = 0
				)
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.ActiveContext = 1			
			AND Active = 'Y'			
			AND b.IdNotificationType = @IdNotificationType	
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			AND b.ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = b.IdNotificationType)

		UPDATE a
		SET a.ProcessStatus = 2
		FROM Queue_EmailNotification a
		INNER JOIN @NotificationType_8385 b ON a.IdNotificationEmail = b.IdNotificationEmail

		SELECT *
		FROM @NotificationType_8385
		END

		IF @IdNotificationType IN (86,87,88,89)
		BEGIN
			DECLARE @NotificationType_86878889 TABLE (
				FirstName VARCHAR(500)
				,AgentEmail VARCHAR(100)
				,IdAgent VARCHAR(100)			
				,TemplateHeaderLogo VARCHAR(500)
				,TemplateHeaderLogoDark VARCHAR(500)
				,IdNotificationType INT
				,IdAccountGroup INT
				,IdAccount INT
				,NotificationData VARCHAR(MAX)
				,IdNotificationEmail INT
				,Unsubscribe NVARCHAR(500)
				,[Subject] VARCHAR(100)		
				)
			
			INSERT INTO @NotificationType_86878889 (
				FirstName
				,AgentEmail
				,IdAgent
				,TemplateHeaderLogo
				,TemplateHeaderLogoDark
				,IdNotificationType
				,IdAccountGroup
				,IdAccount
				,NotificationData
				,IdNotificationEmail
				,Unsubscribe
				,[Subject]
				)	
			SELECT DISTINCT ISNULL(a.FirstName, '') 
				,a.Email
				,a.IdAgent			
				,c.TemplateHeaderLogo
				,TemplateHeaderLogoDark = REPLACE(c.TemplateHeaderLogo, '/bright/', '/dark/')
				,b.IdNotificationType
				,a.IdAccountGroup
				,dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) AS IdAccount
				,b.NotificationData	
				,b.IdNotificationEmail
				,Unsubscribe = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')+ '/unsubscribe?verificationcode=' + b.PublicAccessToken
				,b.Comments
			FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
			INNER JOIN Queue_EmailNotification b WITH (NOLOCK) ON b.IdAppuser = a.IdAppUser
			INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
				AND a.IdAccount = cp.IdAccount
			INNER JOIN Configuration_Feature c ON a.IdAccountGroup = c.IdAccountGroup
				AND (
					dbo.udf_CRM_GetPrimaryAccount(a.idaccountgroup, a.idaccount) = c.IdAccount
					OR c.IdAccount = 0
					)
			LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
			WHERE a.ActiveContext = 1			
				AND Active = 'Y'			
				AND b.IdNotificationType = @IdNotificationType	
				AND (
					(
						cwp.IdWebsite IS NOT NULL
						AND c.IdAccount <> 0
						)
					OR cwp.IdWebsite IS NULL
					)
				AND b.ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = b.IdNotificationType)

			UPDATE a
			SET a.ProcessStatus = 2
			FROM Queue_EmailNotification a
			INNER JOIN @NotificationType_86878889 b ON a.IdNotificationEmail = b.IdNotificationEmail

			SELECT *
			FROM @NotificationType_86878889
	END

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessNotificationEmail
	TO [crm]