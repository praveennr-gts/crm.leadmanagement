SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_PushEmailQueue]
@IdClient INT = 0,
@DripContactsTVP DripContactsTVP READONLY
AS
BEGIN

	Declare @IdContact INT
		,@IdCampaign INT = 0
		,@IdRecords VARCHAR(MAX) = ''
		,@IdAgent VARCHAR(50) = ''
		,@ActivityComments VARCHAR(MAX) = NULL
		,@FromAddress VARCHAR(4000)
		,@ReplyToAddress VARCHAR(4000) = ''
		,@ToAddress VARCHAR(4000)
		,@CCAddress VARCHAR(4000) = ''
		,@BCCAddress VARCHAR(4000) = ''
		,@Subject NVARCHAR(200) = ''
		,@Body NVARCHAR(MAX) = ''
		,@MassEmail CHAR(1) = 'N'
		,@IdDripEmail INT = 0
		,@BodyText NVARCHAR(MAX) = NULL
		,@ValidationGuid VARCHAR(500) = NULL
		,@IdAccountGroup INT = NULL
		,@IdAccount INT = NULL
		,@AccountName VARCHAR(500) = NULL
		,@IdWebsite INT = NULL
		,@PublicAccessToken VARCHAR(500) = NULL
		,@MinIdContact INT
		,@MaxIdContact INT

	Select	@MinIdContact = MIN(IdContact),
			@MaxIdContact = MAX(IdContact)
	FROM @DripContactsTVP

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	WHILE @MinIdContact <= @MaxIdContact
	Begin

	SELECT @IdContact = IdContact
	,@IdCampaign = IdCampaign
	,@IdRecords = IdRecords
	,@IdAgent = IdAgent
	,@ActivityComments = ActivityComments
	,@FromAddress = FromAddress
	,@ReplyToAddress = ReplyToAddress
	,@ToAddress = ToAddress
	,@CCAddress = CCAddress
	,@BCCAddress = BCCAddress
	,@Subject = Subject
	,@Body = Body
	,@MassEmail = MassEmail
	,@IdDripEmail = IdDripEmail
	,@BodyText = BodyText
	,@ValidationGuid = ValidationGuid
	,@IdAccountGroup = IdAccountGroup
	,@IdAccount = IdAccount
	,@AccountName = IdAccountName
	,@IdWebsite = IdWebsite
	,@PublicAccessToken = PublicAccessToken
	FROM @DripContactsTVP
	WHERE IdContact = @MinIdContact

	-----------------------------------------------------------------------------------------------------------------
	-- Declare Variables
	-----------------------------------------------------------------------------------------------------------------
	DECLARE @ServiceUrl VARCHAR(200)
		,@CRMEnvironment VARCHAR(200)
		,@EmailEnableTracking VARCHAR(200)
		,@EmailEnableUnsubscription VARCHAR(200)
		,@IdLeadActivity INT
		,@Comments VARCHAR(MAX)
		,@ActivityType INT = 10
		,--Default "Email" Activity
		@TrackBody VARCHAR(MAX)
		,@TrackClick VARCHAR(MAX)
		,@IdCampaignEmail INT
		,@TrackOpen VARCHAR(MAX)
		,@TrackOpenText VARCHAR(MAX)
		,@Unsubscribe VARCHAR(MAX) = ''
		,@UnsubscribeText VARCHAR(MAX) = ''
		,@IdSMTPConfig INT = 0
		,@IdEmail INT
		,@FooterCode NVARCHAR(4000)
		,@FooterCodeText NVARCHAR(4000)
		,@FooterChange CHAR(1) = 'N'
		,@IdParentContact INT
		,@CampaignPublicAccessUrl VARCHAR(500) = 'http://stmservice.crm.gabriels.net/viewInBrowser?accesstoken='
		,@PoweredBy VARCHAR(MAX)
		,@PoweredByText VARCHAR(MAX)
		,@RomanYear VARCHAR(100)
		,@Year VARCHAR(4)
		,@AccountHierarchy NVARCHAR(400)
		,@Query NVARCHAR(MAX)
		,@TableName VARCHAR(100)

	SET @RomanYear = (
			SELECT dbo.fnConvertIntToRoman(YEAR(GETDATE()))
			)
	SET @Year = YEAR(GETDATE())

	SELECT @TableName = TableName
	FROM Configuration_Client_QueueEmail_Table
	WHERE IdWebsite = @IdClient

	-----------------------------------------------------------------------------------------------------------------
	-- Get Environment Variables
	-----------------------------------------------------------------------------------------------------------------
	SET @ServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')
	SET @CRMEnvironment = dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment')
	SET @EmailEnableTracking = dbo.udf_CRM_GetEnvironmentVariable('EmailEnableTracking') --'Y'
	SET @EmailEnableUnsubscription = dbo.udf_CRM_GetEnvironmentVariable('EmailEnableUnsubscription')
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
	-----------------------------------------------------------------------------------------------------------------
	-- Get Other Variables
	-----------------------------------------------------------------------------------------------------------------
	SET @ValidationGuid = CASE 
			WHEN ISNULL(@ValidationGuid, '') = ''
				THEN NEWID()
			ELSE @ValidationGuid
			END

	IF @IdAccountGroup = 434
		AND @IdAccount = 435
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@IdParentContact = IdParentContact
		FROM dbo.Contact
		WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT 1
				FROM dbo.Contact
				WHERE IdContact = @IdParentContact
					AND IdContactStatus < 1000
				)
			AND EXISTS (
				SELECT 1
				FROM dbo.Campaign
				WHERE IdCampaign = @IdCampaign
					AND IdCampaignType = 50
				)
		BEGIN
			SET @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:600px;text-decoration:none;"><span style="font-size:7.5pt; font-family:"Arial","sans-serif"; color:#666666"> @' + @Year + ' <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> 9 East 40th Street, 2nd Floor New York, NY 10016 <br> <a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a> | <a target="_blank" href="https://www.gabriels.net/">Privacy Policy</a>'
			SET @UnsubscribeText = '@' + @Year + ' https://www.gabriels.net/ Gabriels Technology Solutions 9 East 40th Street, 2nd Floor New York, NY 10016' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + ' https://www.gabriels.net/ Privacy Policy'
		END
	END

	-- To Remove CC recipient for Rodeo Mass Email
	IF ISNULL(@CCAddress, '') <> ''
		OR ISNULL(@BCCAddress, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM Queue_DripEmail_ProcessLog WITH (NOLOCK)
				WHERE IdDripEmail = @IdDripEmail
				)
		BEGIN
			SET @CCAddress = ''
			SET @BCCAddress = ''
		END
		ELSE
		BEGIN
			INSERT INTO Queue_DripEmail_ProcessLog (IdDripEmail)
			VALUES (@IdDripEmail)
		END
	END

	IF ISNULL(@PublicAccessToken, '') <> ''
	BEGIN
		SET @CampaignPublicAccessUrl = @CampaignPublicAccessUrl + @PublicAccessToken
	END
	ELSE
		SET @CampaignPublicAccessUrl = ''

	-- Keep unsubscription link for all emails
	-- Exclude single recipient email for Kuper Realty.
	IF NOT EXISTS (
			SELECT 1
			FROM dbo.Campaign_MassEmail WITH (NOLOCK)
			WHERE IdCampaign = @IdCampaign
			)
		AND @IdWebsite = 452
		SET @EmailEnableUnsubscription = 'N'

	--Kuper Service URL change--KUPER-441
	IF @IdWebsite = 452
		SET @ServiceUrl = 'http://subscription.kupersir.com'

	SELECT @AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdCampaign <> 0
	BEGIN
		--SELECT @PublicAccessToken=PublicAccessToken FROM dbo.Campaign_MassEmail  WITH(NOLOCK)
		--							WHERE IdCampaign=@IdCampaign
		-- Listing Alert Campaign doesn't have its own public access url, need to exclude. --11/04/2016 by Brian
		IF @PublicAccessToken IS NOT NULL
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LinkToViewMailInBrowser
					WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
					)
				SELECT @Body = REPLACE(REPLACE(HTML, '@ServiceUrl', @ServiceUrl), '@PublicAccessToken', @PublicAccessToken) + @Body
				FROM Configuration_LinkToViewMailInBrowser
				WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
			ELSE
				SELECT @Body = REPLACE(REPLACE(HTML, '@ServiceUrl', @ServiceUrl), '@PublicAccessToken', @PublicAccessToken) + @Body
				FROM Configuration_LinkToViewMailInBrowser
				WHERE AccountHierarchy = '0'

			SET @BodyText = 'Having difficulty reading this e-mail? ' + @ServiceUrl + '/viewInBrowser?accesstoken=' + @PublicAccessToken + 'View it in your Web Browser' + @BodyText
		END
	END

	-----------------------------------------------------------------------------------------------------------------
	IF (
			@IdAccountGroup IN (
				514
				,562
				)
			OR (
				@IdAccountGroup IN (
					493
					,170
					)
				AND @IdAccount IN (
					495
					,82278
					)
				)
			)
		AND @IdCampaign <> 0
	BEGIN
		--SELECT @CampaignPublicAccessUrl=@CampaignPublicAccessUrl+PublicAccessToken FROM dbo.Campaign_MassEmail  WITH(NOLOCK)
		--	WHERE IdCampaign=@IdCampaign
		SET @Body = REPLACE(@Body, '{CampaignPublicAccessUrl}', @CampaignPublicAccessUrl)
	END

	SET @Comments = COALESCE(@ActivityComments, @Body)

	IF @CRMEnvironment = 'GTS'
	BEGIN
		SET @ActivityType = CASE 
				WHEN @MassEmail = 'N'
					THEN 10
				ELSE 1020
				END
	END

	-----------------------------------------------------------------------------------------------------------------
	-- Processing
	-----------------------------------------------------------------------------------------------------------------
	IF @ToAddress <> ''
		AND @ToAddress <> 'none@none.com'
	BEGIN
		-------------------------------------------
		-- Add Email Activity
		-------------------------------------------
		EXEC @IdLeadActivity = [usp_CRM_AppendLeadActivity] @IdLeadContact = @IdContact
			,@ActivityType = @ActivityType
			,@IdAgent = @IdAgent
			,@IdRecord = ''
			,@Comments = @Comments
			,@IdContact = @IdContact
			,@IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccount
			,@IdWebsite = @IdWebsite -- POTENTIAL CHANGE -- TEMP LOGIC

		-------------------------------------------
		-- Tracking
		-------------------------------------------
		IF @EmailEnableTracking = 'Y'
		BEGIN
			--Add Campaign Email
			INSERT INTO dbo.CampaignEmail (
				IdCampaign
				,IdContact
				,IdRecords
				,DateCreated
				,ValidationGuid
				,ValidationStatus
				,IdDripEmail
				)
			VALUES (
				@IdCampaign
				,-- IdCampaign - int
				@IdContact
				,@IdRecords
				,-- IdRecords - varchar(max)
				GETDATE()
				,@ValidationGuid
				,-- ValidationGuid - varchar(200)
				0
				,@IdDripEmail
				)

			SET @IdCampaignEmail = SCOPE_IDENTITY()

			--Update Log Activity with IdCampaignEmail
			UPDATE dbo.LeadActivity
			WITH (ROWLOCK)

			SET IdCampaignEmail = @IdCampaignEmail
			WHERE IdLeadActivity = @IdLeadActivity

			--Set SMTP Configurations (0 = GTS hosted mail server, otherwise client is using their own mail server)
			--Added IdAccount = 0 for "enableSingleAccount" = false
			SELECT @IdSMTPConfig = ISNULL(IdSMTPConfig, 0)
			FROM dbo.Configuration_CustomSMTP WITH (NOLOCK)
			WHERE (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND IdAccountGroup = @IdAccountGroup
				AND Active = 'Y'

			---------------------------------------------------------------------------------------------------------				
			--Rodeo Footer Code
			IF @IdAccountGroup = 546
			BEGIN
				SET @FooterCode = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>
								<td style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">Rodeo Realty,Inc does not guarantee the accuracy of the square footage, lot size or other information concerning the conditions or other features of property provided by the seller or obtained from public records or other sources, and the buyer is advised to independently verify the accuracy of the information through personal inspection and with appropriate professionals. This is not intended as a solicitation if your property is currently listed with another broker.<br>
								Equal Housing Opportunity. CalBRE Lic#00951359<br>Rodeo Realty, Inc, CalBRE Lic#00951359<br>
											 </td>
												</tr></tbody></table></div>'
				SET @FooterCodeText = 'Rodeo Realty,Inc does not guarantee the accuracy of the square footage, lot size or other information concerning the conditions or other features of property provided by the seller or obtained from public records or other sources, and the buyer is advised to independently verify the accuracy of the information through personal inspection and with appropriate professionals. This is not intended as a solicitation if your property is currently listed with another broker.
								Equal Housing Opportunity. CalBRE Lic#00951359
								Rodeo Realty, Inc, CalBRE Lic#00951359'
				SET @FooterChange = 'Y'
			END

			---------------------------------------------------------------------------------------------------------
			--AFH Footer Code
			IF @IdWebsite = 258
			BEGIN
				SET @FooterCode = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>
												<td style="color:#737373; font-size: 6pt; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">&copy;' + @RomanYear + ' Sothebyï¿½s International Realty Affiliates LLC. All rights reserved. Sothebyï¿½s International Realtyï¿½ and the Sothebyï¿½s International Realty Logo are service marks licensed to Sothebyï¿½s International Realty Affiliates LLC and used with permission. Atlanta Fine Homes, LCC fully supports the principles of the Fair Housing Act and the Equal Opportunity Act. Each franchise is independently owned and operated.
												</tr></tbody></table></div>'
				SET @FooterCodeText = 'ï¿½' + @RomanYear + ' Sothebyï¿½s International Realty Affiliates LLC. All rights reserved. Sothebyï¿½s International Realtyï¿½ and the Sothebyï¿½s International Realty Logo are service marks licensed to Sothebyï¿½s International Realty Affiliates LLC and used with permission. Atlanta Fine Homes, LCC fully supports the principles of the Fair Housing Act and the Equal Opportunity Act. Each franchise is independently owned and operated.'
				SET @FooterChange = 'Y'
			END

			------------------------------------------------------------------------------------------------------------
			--Decker Unsubscribe change
			IF @EmailEnableUnsubscription = 'Y'
				AND ISNULL(@IdSMTPConfig, 0) <> 1
			BEGIN
				IF @IdAccountGroup = 10
					AND @IdAccount = 83246 -------------For Decker Bullock	
					SELECT @Unsubscribe = '<div style="margin:0;padding-bottom:20px;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:600px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of GoldenGate SIR 
                                                <br> located at 100 Tiburon Blvd., Suite 200, Mill Valley, CA 94941.<br>Golden Gate Sothebys International Realty respects your privacy. To opt-out of this mailing, please click here: ' --------------Line Break remove
						+ '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of GoldenGate SIR 
                                                <br> located at 100 Tiburon Blvd., Suite 200, Mill Valley, CA 94941.<br>Golden Gate Sothebys International Realty respects your privacy. To opt-out of this mailing, please click here: ' --------------Line Break remove
						+ @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
						--FROM vw_Admin_Accounts a  WITH(NOLOCK)
						--                LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b  WITH(NOLOCK)
						--                                ON a.IdAccount = b.IdAccount AND a.IdAccountGroup = b.IdAccountGroup
						--WHERE a.IdAccount = @IdAccount AND a.IdAccountGroup = @IdAccountGroup
				ELSE IF @IdAccount = 0 -- For Independent Broker Company Shared Contacts
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + '.<br>' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + '.' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, 
									please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					WHERE a.IdAccount = 1
						AND a.IdAccountGroup = @IdAccountGroup
				ELSE IF @IdWebsite = 258
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
							WHEN ISNULL(b.AccountAddress2, '') = ''
								THEN ''
							ELSE ' '
							END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + '<br>' + ISNULL(@AccountName,'') + ' respects your privacy' + '.<br>' + 'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
							WHEN ISNULL(b.AccountAddress2, '') = ''
								THEN ''
							ELSE ' '
							END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + ISNULL(@AccountName,'') + ' respects your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
				ELSE IF @IdWebsite = 493
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br/>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + ISNULL(@AccountName,'') + ' respect your privacy' + '.<br/>' + 
						'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + ISNULL(@AccountName,'') + ' respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
				ELSE IF @IdWebsite = 452
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by ' + ISNULL(a.AccountName, '') + '<br>located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.<br>' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
				ELSE IF @IdWebsite = 434
					OR @IdAccountGroup = 434
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> ' + 'located at ' + b.AccountAddress1 + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.<br>To unsubscribe, please ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">follow this link</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + a.AccountName + ' located at ' + b.AccountAddress1 + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.To unsubscribe, please ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + 'follow this link'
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
							'<div style="text-align:center;">' + ISNULL(@AccountName,'') + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Christie''s International Real Estate ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' +1 212 974 4529' + '<br><br>' + ISNULL(@AccountName,'') + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
									BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + COALESCE(@AccountName, A.AccountName, '') + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by  ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + ISNULL(@AccountName,'') + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
							<span style="color:#AAAAAA">' + ISNULL(@AccountName,'') + '</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.
							BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + ISNULL(@AccountName,'') + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + ISNULL(@AccountName,'') + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
					SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.<br>' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + 
						'/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
						,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + ISNULL(@AccountName,'') + ' respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
					FROM vw_Admin_Accounts a WITH (NOLOCK)
					LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
						AND a.IdAccountGroup = b.IdAccountGroup
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
			END

			SET @TrackOpen = '<img alt="tracking pixel" onerror="this.onerror = null; this.src = ''data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7''" src="' + @ServiceUrl + '/tracking?action=open&verificationcode=' + @ValidationGuid + '" style="width: 1px; height: 1px;" />'
			SET @TrackOpenText = 'data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7' + @ServiceUrl + '/tracking?action=open&verificationcode=' + @ValidationGuid
			SET @TrackClick = CASE 
					WHEN @IdAccountGroup = 10
						AND @IdAccount = 696
						THEN ''
					ELSE @ServiceUrl + '/tracking?action=redirect&verificationcode=' + @ValidationGuid + '&redirect='
					END
			SET @TrackBody = CASE 
					WHEN @FooterChange = 'Y'
						THEN REPLACE(@Body, '(TrackClick)', @TrackClick) + '<div>' + @TrackOpen + @FooterCode + ISNULL(@Unsubscribe,'') + '</div><br/>' + @PoweredBy
					ELSE REPLACE(@Body, '(TrackClick)', @TrackClick) + '<div>' + @TrackOpen + ISNULL(@Unsubscribe,'') + '</div><br/>' + @PoweredBy
					END
			SET @BodyText = CASE 
					WHEN @FooterChange = 'Y'
						THEN REPLACE(@BodyText, '(TrackClick)', @TrackClick) + @TrackOpenText + @FooterCodeText + ISNULL(@UnsubscribeText,'') + @PoweredByText
					ELSE REPLACE(@BodyText, '(TrackClick)', @TrackClick) + @TrackOpenText + ISNULL(@UnsubscribeText,'') + @PoweredByText
					END
			SET @Body = REPLACE(@Body, '(TrackClick)', '')
			SET @BodyText = REPLACE(@BodyText, '(TrackClick)', '')
		END

		-------------------------------------------
		-- Create Main Email
		-------------------------------------------
		SET @TrackBody = Replace(@TrackBody, '''', '''''')
		SET @BodyText = Replace(@BodyText, '''', '''''')
		SET @FromAddress = Replace(@FromAddress, '''', '''''')
		SET @Subject = Replace(@Subject, '''', '''''')
		SET @ToAddress = Replace(@ToAddress, '''', '')


		SET @Query = '
		INSERT INTO dbo.' + @TableName + ' (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			,IdCampaignEmail
			,CampaignPublicAccessUrl
			,BodyText
			,ValidationGuid
			)
		VALUES (''' + @FromAddress + '''' + ',' 
		+ ISNULL('''' + @ReplyToAddress + '''', '''''') + ',' 
		+ ISNULL('''' + @ToAddress + '''', '''''') + ',' 
		+ ISNULL('''' + @CCAddress + '''', '''''') + ',' 
		+ ISNULL('''' + @BCCAddress + '''', '''''') + ',' 
		+ ISNULL('''' + @Subject + '''', '''''') + ',' 
		+ ISNULL('''' + @TrackBody + '''', '''''') +  ',' 
		+ 'GETDATE()' + ',' 
		+ Convert(VARCHAR, @IdSMTPConfig) + ',' 
		+ Convert(VARCHAR, @IdCampaignEmail) + ',' 
		+ ISNULL('''' + @CampaignPublicAccessUrl + '''', '''''') + ',' 
		+ ISNULL('''' + @BodyText + '''', '''''') + ',' 
		+ ISNULL('''' + @ValidationGuid + '''', '''''') + 
		')'

		EXEC sp_executesql @Query
	END

	SELECT @IdContact = NULL
	,@IdCampaign = 0
	,@IdRecords = ''
	,@IdAgent = ''
	,@ActivityComments = NULL
	,@FromAddress = ''
	,@ReplyToAddress = ''
	,@ToAddress = ''
	,@CCAddress = ''
	,@BCCAddress = ''
	,@Subject = ''
	,@Body = ''
	,@MassEmail = 'N'
	,@IdDripEmail = 0
	,@BodyText = NULL
	,@ValidationGuid = NULL
	,@IdAccountGroup = NULL
	,@IdAccount = NULL
	,@AccountName = NULL
	,@IdWebsite = NULL
	,@PublicAccessToken = NULL
	
	SELECT @MinIdContact = MIN(IdContact)
	FROM @DripContactsTVP
	WHERE IdContact > @MinIdContact

	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_PushEmailQueue
	TO [crm]