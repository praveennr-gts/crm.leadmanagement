SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessNotificationEmailByIdNotificationEmail]
	@IdNotificationEmail INT
AS
BEGIN
	DECLARE @IdNotificationType INT,
	@IdWebsite INT,
	@IdLead INT,
	@IdAppUser INT,
	@IsRedisEnabled INT = 0

	SELECT @IdNotificationType = IdNotificationType,
	@IdLead=IdLead,
	@IdAppUser=IdAppUser
	FROM Queue_EmailNotification a
	WHERE IdNotificationEmail = @IdNotificationEmail

	IF ISNULL(@IdLead,'')<>''
	Select @IdWebsite=ClientIdWebsite
	From Cache_ParentAccounts a
	Inner Join Contact b
	ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
	Inner Join Lead c
	ON b.IdContact=c.IdContact and c.IdLead=@IdLead
	ELSE
	Select @IdWebsite=ClientIdWebsite
	From Cache_ParentAccounts a
	Inner Join dbo.vw_AppUser_AppUserContexts b
	ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount AND b.IdAppUser=@IdAppUser AND b.DefaultContext = 1

	IF EXISTS( Select Top 1 1 From Configuration_RedisClients Where IdWebSite=@IdWebsite)
	SET @IsRedisEnabled=1

	IF @IsRedisEnabled=1
	Begin

	--08/27/15: Adjust dates with UTC offset for display
	IF @IdNotificationType = 10
		-- ProcessStatus BitWise = 1
	BEGIN
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,ShowingAgent_AgentName = ISNULL(d.Firstname,'')+' '+ISNULL(d.LastName,'')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'http://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
			,@IdNotificationType AS 'IdNotificationType'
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
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus IN (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] IN (
						'ReadyToProcess'
						,'Preparing'
						)
				)
			AND a.IdNotificationType = 10
			AND b.Active = 'Y'
			AND a.IdNotificationEmail = @IdNotificationEmail
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
	END

	IF @IdNotificationType = 11
		-- ProcessStatus BitWise = 2
	BEGIN
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,AgentPhoto = c.AgentPhoto
			,ShowingAgent_AgentName = ISNULL(d.Firstname,'')+' '+ISNULL(d.LastName,'')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'http://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
			,@IdNotificationType AS 'IdNotificationType'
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
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus & 1 = 1
			AND a.ProcessStatus & 2 = 0 -- Showing Notification Has Been Sent
			AND a.IdNotificationType = 10
			AND DATEADD(HOUR, 2, b.EndDate) < GETDATE()
			AND b.IdShowingStatusOption < 6 -- DO NOT SEND NOTIFICATION FOR FOLLOW UP EVENTS
			AND b.Active = 'Y'
			AND a.IdNotificationEmail = @IdNotificationEmail
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
			-- Update ProcessStatus to 5 + 2 = 7 (111) or 1 + 2 = 3 (11) When Showing Feedback is Sent
	END

	IF @IdNotificationType = 12
		-- ProcessStatus BitWise = 4
	BEGIN
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAgent = c.IdAgent
			,IdAccount = d.IdAccount
			,IdAccountGroup = d.IdAccountGroup
			,AgentEmail = c.AgentEmail
			,AgentName = LTRIM(RTRIM(ISNULL(c.AgentNameFirst, '') + ' ' + ISNULL(c.AgentNameLast, '')))
			,AgentPhonePrimary = c.AgentPhonePrimary
			,AgentPhoneOffice = c.AgentPhoneOffice
			,AgentPhoto = c.AgentPhoto
			,ShowingAgent_AgentName = ISNULL(d.Firstname,'')+' '+ISNULL(d.LastName,'')
			,ShowingAgent_AgentEmail = ce.Email
			,ShowingAgent_AgentPhonePrimary = cp.Phone
			,ShowingAgent_ExtraInfo = d.ExtraInfo
			,StartDate = CONVERT(VARCHAR, b.StartDate, 100)
			,EndDate = CONVERT(VARCHAR, b.EndDate, 100)
			,IdListing = b.IdListing
			,Listing_Url = CASE 
				WHEN ISNULL(f.WebsiteUrl, '') = ''
					THEN ''
				ELSE 'http://' + f.WebsiteUrl + '/id/' + b.IdListing
				END
			,Listing_PropertyThumbnail = e.PropertyThumbnail
			,Listing_Title = e.Title
			,IdShowingStatusOption = b.IdShowingStatusOption
			,Note = b.Note
			,TemplateHeaderLogo = cf.TemplateHeaderLogo
			,@IdNotificationType AS 'IdNotificationType'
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
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = f.ClientIdWebSite
		WHERE a.ProcessStatus & 1 = 1
			AND a.ProcessStatus & 4 = 0
			AND a.IdNotificationType = 10
			AND c.IdWebsite = 483
			AND b.IdShowingStatusOption < 6
			AND b.Active = 'Y'
			AND b.EndDate < GETDATE()
			AND a.IdNotificationEmail = @IdNotificationEmail
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND cf.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)

			--Updating the ProcessStatus to 1 + 4 = 5 after the notification has been sent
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

		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = a.IdLead
			,IdContact = b.IdContact
			,IdUser = b.IdUser
			,ContactStatus = f.NAME
			,LeadType = CWL.NAME
			,ContactName = ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'')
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
			,AgentEmail = ISNULL(CASE 
					WHEN c.IdAccountGroup = 514
						AND b.IdLeadType = 25
						AND @IdNotificationType = 20
						THEN bo.NotificationEmail + ','
					ELSE ''
					END, '') + COALESCE(dbo.udf_Customization_GetAgentNotificationEmail(c.IdContact, @IdNotificationType), NULLIF(d.AgentEmail, ''), CASE 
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
				WHEN ISNULL(j.ContactMobile, '') <> ''
					THEN j.ContactMobile
				ELSE d.AgentPhoneMobile
				END
			,WebsiteUrl = ISNULL(h.WebsiteURL, '#')
			,Comments = a.Comments
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo = g.TemplateHeaderLogo
			,ActionUrl = CASE 
				WHEN u.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'http://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact)
				END
			,IdNotificationPreference = ISNULL(j.IdNotificationPreference, 1)
			,TemplateHeaderLogoDark = REPLACE(g.TemplateHeaderLogo, '/bright/', '/dark/')
			,@IdNotificationType AS 'IdNotificationType'
		FROM dbo.Queue_EmailNotification a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.Configuration_LeadTypes e ON b.IdLeadType = e.IdLeadType
		INNER JOIN dbo.Configuration_Website_LeadTypes CWL ON CWL.IdLeadType = e.IdLeadType AND CWL.IdWebsite = 0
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
			AND (d.IdWebsite = h.IdWebsite OR d.IdWebsite=h.ClientIdWebSite)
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
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite=h.ClientIdWebSite
		WHERE a.ProcessStatus IN (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] IN (
						'ReadyToProcess'
						,'Preparing'
						)
				)
			AND a.IdNotificationType = @IdNotificationType
			AND c.Active = 1
			AND ((cwp.IdWebsite IS NOT NULL AND g.IdAccount<>0 AND u.IdAccount <> 0) OR cwp.IdWebsite IS NULL)
			AND a.IdNotificationEmail = @IdNotificationEmail
	END

	IF @IdNotificationType IN (40)
	BEGIN
		SELECT DISTINCT IdNotificationEmail = a.IdNotificationEmail
			,IdAccount = c.IdAccount
			,IdAccountGroup = c.IdAccountGroup
			,IdLead = a.IdLead
			,IdContact = b.IdContact
			,IdUser = b.IdUser
			,ContactStatus = f.NAME
			,LeadType = CWL.NAME
			,LeadDateLastActive = b.DateLastActive
			,ContactName = ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'')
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
			,WebsiteUrl = ISNULL(h.WebsiteURL, '#')
			,Comments = a.Comments
			,IdWebsite = h.IdWebsite
			,TemplateHeaderLogo = g.TemplateHeaderLogo
			,ActionUrl = CASE 
				WHEN u.WebsiteUrl IS NULL
					THEN '#'
				ELSE 'http://' + u.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, b.IdContact)
				END
			,IdNotificationPreference = ISNULL(j.IdNotificationPreference, 1)
			,@IdNotificationType AS 'IdNotificationType'
		FROM dbo.Queue_EmailNotification a
		INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		INNER JOIN dbo.Configuration_LeadTypes e ON b.IdLeadType = e.IdLeadType
		INNER JOIN dbo.Configuration_Website_LeadTypes CWL ON CWL.IdLeadType = e.IdLeadType AND CWL.IdWebsite = 0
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
			AND (d.IdWebsite = h.IdWebsite OR d.IdWebsite = h.ClientIdWebSite)
		LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation u ON (
				u.IdAccount = c.IdAccount
				OR u.IdAccount = 0
				)
			AND u.IdAccountGroup = c.IdAccountGroup
		LEFT JOIN dbo.vw_AppUser_AppUserContexts j ON d.IdAgent = j.IdAccount
			AND d.IdAccountGroup = j.IdAccountGroup
			AND j.RecordType = 2 -- Assume notification on agent level
			AND j.DefaultContext = 1
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite=h.ClientIdWebSite	
		WHERE a.ProcessStatus IN (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] IN (
						'ReadyToProcess'
						,'Preparing'
						)
				)
			AND a.IdNotificationType = @IdNotificationType
			AND c.Active = 1
			AND ((cwp.IdWebsite IS NOT NULL AND g.IdAccount<>0 AND u.IdAccount <> 0) OR cwp.IdWebsite IS NULL)
			AND a.IdNotificationEmail = @IdNotificationEmail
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
			)
	BEGIN
		SELECT b.FirstName
			,b.LastName
			,b.Email AS AgentEmail
			,c.TemplateHeaderLogo
			,d.WebsiteUrl AS HostName			
			,b.IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(b.idaccountgroup, b.idaccount) AS IdAccount
			,a.NotificationData
			,a.Comments
			,a.IdNotificationEmail
			,@IdNotificationType AS 'IdNotificationType'
		FROM Queue_EmailNotification a
		INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser AND b.DefaultContext = 1
		INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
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
		LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = cp.ClientIdWebSite
		WHERE a.IdNotificationType = @IdNotificationType
			AND a.ProcessStatus IN (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] IN (
						'ReadyToProcess'
						,'Preparing'
						)
				)
			AND a.IdNotificationEmail = @IdNotificationEmail
			AND (
				(
					cwp.IdWebsite IS NOT NULL
					AND c.IdAccount <> 0
					)
				OR cwp.IdWebsite IS NULL
				)
		END
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_ProcessNotificationEmailByIdNotificationEmail
	TO [crm]