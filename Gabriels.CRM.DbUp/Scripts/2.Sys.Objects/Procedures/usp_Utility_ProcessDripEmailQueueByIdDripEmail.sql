SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_ProcessDripEmailQueueByIdDripEmail] @IdDripEmail INT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@AddUnsubscribeToParentContactOnly BIT = 0
		,@PublicAccessToken VARCHAR(500)
		,@IdContacts VARCHAR(MAX)
		,@IdStatusGroups VARCHAR(MAX)
		,@IdTagGroups VARCHAR(MAX)
		,@IdLeadTypeGroups VARCHAR(MAX)
		,@IdContactTypeGroups VARCHAR(MAX)
		,@IncludeChildrenContactsOnly CHAR(1)
		,@AuthenticationToken VARCHAR(500)
		,@IdCampaign INT
		,@ActivityComments VARCHAR(MAX)
		,@Subject VARCHAR(500)
		,@Body VARCHAR(MAX)
		,@FromAddress VARCHAR(200)
		,@CCAddress VARCHAR(200)
		,@BCCAddress VARCHAR(200)
		,@ReplyToAddress VARCHAR(200)
		,@IdRecords VARCHAR(MAX)
		,@ScheduledDateTime DATETIME
		,@ProcessStatus INT
		,@DateCreated DATETIME
		,@AccountName VARCHAR(200)
		,@IdWebsite INT
		,@CampaignPublicAccessUrl VARCHAR(500)
		,@ReplaceCampaignPublicAccessUrl BIT = 0
		,@EmailEnableUnsubscription CHAR(1)
		,@IdSMTPConfig INT
		,@Unsubscribe VARCHAR(MAX) = ''
		,@ServiceUrl VARCHAR(200)
		,@IdCampaignType INT
		,@UnsubscribeText VARCHAR(MAX)
		,@PrependLinkToViewMailInBrowser BIT = 0
		,@LinkToViewMailInBrowserBody VARCHAR(MAX)
		,@LinkToViewMailInBrowserText VARCHAR(MAX)
		,@PoweredBy VARCHAR(MAX)
		,@PoweredByText VARCHAR(MAX)
		,@TrackOpen VARCHAR(MAX)
		,@TrackOpenText VARCHAR(MAX)
		,@TrackClick VARCHAR(MAX)
		,@CustomTracking VARCHAR(MAX) = ''
		,@FooterCodeText VARCHAR(MAX)
		,@FooterCode VARCHAR(MAX)
		,@FooterChange BIT
		,@ActivityType INT = 10
		,@RomanYear VARCHAR(100)
		,@Year VARCHAR(4)
		,@AccountHierarchy NVARCHAR(400)
		,@IsRedisEnabled INT = 0
		,@PrimaryAccount INT
		,@CampaignName VARCHAR(500)
		,@UserName VARCHAR(200)

	SET @RomanYear = (
			SELECT dbo.fnConvertIntToRoman(YEAR(GETDATE()))
			)
	SET @Year = YEAR(GETDATE())

	SELECT @IdContacts = a.IdContacts
		,@IdStatusGroups = a.IdStatusGroups
		,@IdTagGroups = a.IdTagGroups
		,@IdLeadTypeGroups = a.IdLeadTypeGroups
		,@IdContactTypeGroups = a.IdContactTypeGroups
		,@IncludeChildrenContactsOnly = a.IncludeChildrenContactsOnly
		,@AuthenticationToken = a.AuthenticationToken
		,@IdCampaign = a.IdCampaign
		,@ActivityComments = a.ActivityComments
		,@Subject = a.[Subject]
		,@Body = a.Body
		,@FromAddress = a.FromAddress
		,@CCAddress = a.CCAddress
		,@BCCAddress = a.BCCAddress
		,@ReplyToAddress = a.ReplyToAddress
		,@IdRecords = a.IdRecords
		,@ScheduledDateTime = a.ScheduledDateTime
		,@ProcessStatus = a.ProcessStatus
		,@DateCreated = a.DateCreated
		,@IdAccountGroup = c.IdAccountGroup
		,@IdAccount = c.IdAccountPrimary
		,@AccountName = c.AccountName
		,@IdWebsite = c.IdWebsite
		,@PublicAccessToken = CM.PublicAccessToken
		,@IdCampaignType = ca.IdCampaignType
		,@AccountHierarchy = c.AccountHierarchy
		,@CampaignName = ca.[Name]
		,@UserName = b.FirstName + ISNULL(' ' + LastName, '')
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.AuthenticationToken = b.AuthenticationToken
		AND b.DefaultContext = 1
	LEFT JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	LEFT JOIN dbo.Campaign_MassEmail CM WITH (NOLOCK) ON a.IdCampaign = CM.IdCampaign
	LEFT JOIN dbo.Campaign ca WITH (NOLOCK) ON a.IdCampaign = ca.IdCampaign
	WHERE a.IdDripEmail = @IdDripEmail
		AND (
			a.ProcessStatus IN (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] IN (
						'ReadyToProcess'
						,'Preparing'
						)
				)
			OR (
				a.ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'Scheduled'
					)
				AND GETDATE() >= a.ScheduledDateTime
				)
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_RedisClients
			WHERE IdWebSite = @IdWebsite
			)
		SET @IsRedisEnabled = 1

	IF @IsRedisEnabled = 1
	BEGIN
		SET @ServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')
		SET @PoweredBy = CASE 
				WHEN (
						@IdWebsite IN (
							170
							,600
							,607
							,617
							)
						)
					THEN '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><td style="padding:0;"><p align="center" style="text-align:center;text-decoration:none;color:#666666"><span style="font-size:7.5pt; font-family:"Arial","sans-serif";">Powered By <a href="https://www.gabriels.net/velocity#email" style="text-decoration:none;" ><span style="color:#AAAAAA;">Velocity</span></a></span></p></td></tr></tbody></table></div><br /><br />'
				ELSE '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><td style="padding:0;"><p align="center" style="text-align:center;text-decoration:none;"><span style="font-size:7.5pt; font-family:"Arial","sans-serif"; color:#666666">Powered By <a href="https://www.gabriels.net/velocity#email">Velocity</a></span></p></td></tr></tbody></table></div><br /><br />'
				END
		SET @PoweredBytext = 'Powered By Velocity'
		SET @TrackOpen = '<img alt="tracking pixel" onerror="this.onerror = null; this.src = ''data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7''" src="' + @ServiceUrl + '/tracking?action=open&verificationcode={ValidationGuid}' + '" style="width: 1px; height: 1px;" />'
		SET @TrackOpenText = 'data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7' + @ServiceUrl + '/tracking?action=open&verificationcode={ValidationGuid}'
		SET @TrackClick = CASE 
				WHEN @IdAccountGroup = 10
					AND @IdAccount = 696
					THEN ''
				ELSE @ServiceUrl + '/tracking?action=redirect&verificationcode={ValidationGuid}' + '&redirect='
				END

		SELECT @PrimaryAccount = IdAccountPrimary
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = @IdWebsite

		IF (
				SELECT dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableCustomTracking')
				FROM Configuration_Feature
				WHERE IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdAccount = @PrimaryAccount
							AND @PrimaryAccount IS NOT NULL
							)
						OR (
							IdAccount = 0
							AND @PrimaryAccount IS NULL
							)
						)
				) = 'true'
		BEGIN
			SELECT @CustomTracking = '?utm_source=velocity&utm_medium=email&utm_campaign=' + REPLACE(ISNULL(@CampaignName, ''), ' ', '%20') + '&utm_content=' + REPLACE(ISNULL(@UserName, ''), ' ', '%20')
		END

		--AFH Footer Code
		IF @IdWebsite = 258
		BEGIN
			SET @FooterCode = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>
												<td style="color:#737373; font-size: 6pt; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">&copy;' + @RomanYear + ' Sotheby''s International Realty Affiliates LLC. All rights reserved. Sotheby''s International Realty® and the Sotheby''s International Realty Logo are service marks licensed to Sotheby''s International Realty Affiliates LLC and used with permission. Atlanta Fine Homes, LCC fully supports the principles of the Fair Housing Act and the Equal Opportunity Act. Each franchise is independently owned and operated.
												</tr></tbody></table></div>'
			SET @FooterCodeText = 'ï¿½' + @RomanYear + ' Sotheby''s International Realty Affiliates LLC. All rights reserved. Sotheby''s International Realty® and the Sotheby''s International Realty Logo are service marks licensed to Sotheby''s International Realty Affiliates LLC and used with permission. Atlanta Fine Homes, LCC fully supports the principles of the Fair Housing Act and the Equal Opportunity Act. Each franchise is independently owned and operated.'
			SET @FooterChange = 'Y'
		END

		IF ISNULL(@PublicAccessToken, '') <> ''
		BEGIN
			SET @CampaignPublicAccessUrl = 'http://stmservice.crm.gabriels.net/viewInBrowser?accesstoken=' + @PublicAccessToken
			SET @ReplaceCampaignPublicAccessUrl = 1
		END
		ELSE
			SET @CampaignPublicAccessUrl = ''

		SET @EmailEnableUnsubscription = dbo.udf_CRM_GetEnvironmentVariable('EmailEnableUnsubscription')

		IF NOT EXISTS (
				SELECT 1
				FROM dbo.Campaign_MassEmail WITH (NOLOCK)
				WHERE IdCampaign = @IdCampaign
				)
			AND @IdWebsite = 452
			SET @EmailEnableUnsubscription = 'N'

		SELECT @IdSMTPConfig = ISNULL(IdSMTPConfig, 0)
		FROM dbo.Configuration_CustomSMTP WITH (NOLOCK)
		WHERE (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)
			AND IdAccountGroup = @IdAccountGroup
			AND Active = 'Y'

		IF @IdCampaign > 0
			AND @PublicAccessToken IS NOT NULL
		BEGIN
			SET @PrependLinkToViewMailInBrowser = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LinkToViewMailInBrowser
					WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
					)
			BEGIN
				SELECT @LinkToViewMailInBrowserBody = REPLACE(REPLACE(HTML, '@ServiceUrl', @ServiceUrl), '@PublicAccessToken', @PublicAccessToken)
				FROM Configuration_LinkToViewMailInBrowser
				WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
			END
			ELSE
			BEGIN
				SELECT @LinkToViewMailInBrowserBody = REPLACE(REPLACE(HTML, '@ServiceUrl', @ServiceUrl), '@PublicAccessToken', @PublicAccessToken)
				FROM Configuration_LinkToViewMailInBrowser
				WHERE AccountHierarchy = '0'
			END

			SET @LinkToViewMailInBrowserText = 'Having difficulty reading this e-mail? ' + @ServiceUrl + '/viewInBrowser?accesstoken=' + @PublicAccessToken + 'View it in your Web Browser'
		END

		IF @EmailEnableUnsubscription = 'Y'
			AND ISNULL(@IdSMTPConfig, 0) <> 1
		BEGIN
			IF @IdAccountGroup = 10
				AND @IdAccount = 83246 -------------For Decker Bullock	
				SELECT @Unsubscribe = '<div style="margin:0;padding-bottom:20px;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:600px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of GoldenGate SIR 
                                                <br> located at 100 Tiburon Blvd., Suite 200, Mill Valley, CA 94941.<br>Golden Gate Sothebys International Realty respects your privacy. To opt-out of this mailing, please click here: ' --------------Line Break remove
					+ '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of GoldenGate SIR 
                                                <br> located at 100 Tiburon Blvd., Suite 200, Mill Valley, CA 94941.<br>Golden Gate Sothebys International Realty respects your privacy. To opt-out of this mailing, please click here: ' --------------Line Break remove
					+ @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
			ELSE IF @IdAccount = 0 -- For Independent Broker Company Shared Contacts
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + '.<br>' + @AccountName + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
									please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				WHERE a.IdAccount = 1
					AND a.IdAccountGroup = @IdAccountGroup
			ELSE IF @IdWebsite = 258
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
						WHEN ISNULL(b.AccountAddress2, '') = ''
							THEN ''
						ELSE ' '
						END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + '<br>' + @AccountName + ' respects your privacy' + '.<br>' + 'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
						WHEN ISNULL(b.AccountAddress2, '') = ''
							THEN ''
						ELSE ' '
						END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + @AccountName + ' respects your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
			ELSE IF @IdWebsite = 493
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br/>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + @AccountName + ' respect your privacy' + '.<br/>' + 
					'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + @AccountName + ' respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
			ELSE IF @IdWebsite = 452
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by ' + ISNULL(a.AccountName, '') + '<br>located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.<br>' + @AccountName + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
			ELSE IF @IdWebsite = 434
				OR @IdAccountGroup = 434
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> ' + 'located at ' + b.AccountAddress1 + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.<br>To unsubscribe, please ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">follow this link</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + a.AccountName + ' located at ' + b.AccountAddress1 + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.To unsubscribe, please ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + 'follow this link'
				FROM vw_Admin_Accounts a
				INNER JOIN vw_Admin_Accounts_LocationInfo b ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
			ELSE IF @IdWebsite = 170
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM Configuration_AccountAddress
						WHERE IdWebsite = @IdWebsite
							AND IdAccount = @IdAccount
						)
				BEGIN
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:Arial">
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:17px;color:#AAAAAA;font-size:11px;">
							<div style="text-align:center;text-decoration:none;"><span style="font-size:11px; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">Christie''s International Real Estate</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + '+1 212 974 4529' + '</div><br/>' + 
						'<div style="text-align:center;">' + @AccountName + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid} " style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Christie''s International Real Estate ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' +1 212 974 4529' + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [Configuration_AccountAddress] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
						AND b.IdWebsite = @IdWebsite
				END
				ELSE
				BEGIN
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:Arial">
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:17px;color:#AAAAAA;font-size:11px;">
							<p style="text-align:center;text-decoration:none;"><span style="font-size:11px; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">' + COALESCE(@AccountName, A.AccountName, '') + '</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + COALESCE(NULLIF(c.
								BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + COALESCE(@AccountName, A.AccountName, '') + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by  ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					LEFT JOIN dbo.vw_Admin_Brokers_ManuallyEntered C WITH (NOLOCK) ON a.IdAccount = C.IdAccount
						AND a.IdAccountGroup = C.IdAccountGroup
					LEFT JOIN US_Abbreviations U WITH (NOLOCK) ON U.[State] = b.AccountAddressState
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
				END
			END
			ELSE IF @IdWebsite IN (
					600
					,607
					,617
					)
			BEGIN
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:Arial">
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:17px;color:#AAAAAA;font-size:11px;">
							<p style="text-align:center;text-decoration:none;"><span style="font-size:11px; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">' + @AccountName + '</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.
						BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + @AccountName + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				LEFT JOIN US_Abbreviations U WITH (NOLOCK) ON b.AccountAddressState = U.[State]
				LEFT JOIN vw_Admin_Brokers_ManuallyEntered c WITH (NOLOCK) ON a.IdAccount = c.IdAccount
					AND a.IdAccountGroup = c.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
			END
			ELSE IF (@IdWebsite = 605)
			BEGIN
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of <a href="https://www.hamptonsre.com/" target="_blank" style="text-decoration:none;">Hamptons Real Estate Association</a>.<br>Hamptons Real Estate Association respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + 
					'">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of Hamptons Real Estate Association.Hamptons Real Estate Association respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
			END
			ELSE --Allow unsubscribe if email is GTS hosted -- Remove GTS footer if not Unlimited SIR
				SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.<br>' + @AccountName + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + 
					'/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
					,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}'
				FROM vw_Admin_Accounts a WITH (NOLOCK)
				LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
				WHERE a.IdAccount = @IdAccount
					AND a.IdAccountGroup = @IdAccountGroup
		END

		IF @IdAccountGroup = 434
			AND @IdAccount = 435
		BEGIN
			SET @AddUnsubscribeToParentContactOnly = 1

			IF @IdCampaign > 0
				SET @ActivityType = 1020

			IF @IdCampaignType = 50
			BEGIN
				SET @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:600px;text-decoration:none;"><span style="font-size:7.5pt; font-family:"Arial","sans-serif"; color:#666666"> @' + @Year + ' <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> 9 East 40th Street, 2nd Floor New York, NY 10016 <br> <a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid}' + '">Unsubscribe</a> | <a target="_blank" href="https://www.gabriels.net/">Privacy Policy</a>'
				SET @UnsubscribeText = '@' + @Year + ' https://www.gabriels.net/ Gabriels Technology Solutions 9 East 40th Street, 2nd Floor New York, NY 10016' + @ServiceUrl + '/unsubscribe?verificationcode={ValidationGuid} https://www.gabriels.net/ Privacy Policy'
			END
		END

		IF @Body IS NOT NULL
			SELECT @IdDripEmail AS 'IdDripEmail'
				,@IdContacts AS 'IdContacts'
				,@IdStatusGroups AS 'IdStatusGroups'
				,@IdTagGroups AS 'IdTagGroups'
				,@IdLeadTypeGroups AS 'IdLeadTypeGroups'
				,@IdContactTypeGroups AS 'IdContactTypeGroups'
				,@IncludeChildrenContactsOnly AS 'IncludeChildrenContactsOnly'
				,@AuthenticationToken AS 'AuthenticationToken'
				,@IdCampaign AS 'IdCampaign'
				,@ActivityComments AS 'ActivityComments'
				,@Subject AS 'Subject'
				,@Body AS 'Body'
				,@FromAddress AS 'FromAddress'
				,@CCAddress AS 'CCAddress'
				,@BCCAddress AS 'BCCAddress'
				,@ReplyToAddress AS 'ReplyToAddress'
				,@IdRecords AS 'IdRecords'
				,@ScheduledDateTime AS 'ScheduledDateTime'
				,@ProcessStatus AS 'ProcessStatus'
				,@DateCreated AS 'DateCreated'
				,@IdAccountGroup AS 'IdAccountGroup'
				,@IdAccount AS 'IdAccount'
				,@AccountName AS 'AccountName'
				,@IdWebsite AS 'IdWebsite'
				,@PublicAccessToken AS 'PublicAccessToken'
				,@AddUnsubscribeToParentContactOnly AS 'AddUnsubscribeToParentContactOnly'
				,@CampaignPublicAccessUrl AS 'CampaignPublicAccessUrl'
				,@ReplaceCampaignPublicAccessUrl AS 'ReplaceCampaignPublicAccessUrl'
				,@EmailEnableUnsubscription AS 'EmailEnableUnsubscription'
				,@IdSMTPConfig AS 'IdSMTPConfig'
				,@Unsubscribe AS 'Unsubscribe'
				,@UnsubscribeText AS 'UnsubscribeText'
				,@PrependLinkToViewMailInBrowser AS 'PrependLinkToViewMailInBrowser'
				,@LinkToViewMailInBrowserBody AS 'LinkToViewMailInBrowserBody'
				,@LinkToViewMailInBrowserText AS 'LinkToViewMailInBrowserText'
				,@PoweredBy AS 'PoweredBy'
				,@PoweredByText AS 'PoweredByText'
				,@TrackOpen AS 'TrackOpen'
				,@TrackOpenText AS 'TrackOpenText'
				,@TrackClick AS 'TrackClick'
				,@FooterCodeText AS 'FooterCodeText'
				,@FooterCode AS 'FooterCode'
				,@FooterChange AS 'FooterChange'
				,@ActivityType AS 'ActivityType'
				,@CustomTracking AS 'CustomTracking'
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessDripEmailQueueByIdDripEmail
	TO [crm]