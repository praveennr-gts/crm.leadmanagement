SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_PushEmailQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_PushEmailQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_PushEmailQueue] @ContactsTVP ContactsTVP READONLY
	,@IdCampaign INT = 0
	,@IdRecords VARCHAR(MAX) = ''
	,@IdAgent VARCHAR(50) = ''
	,@ActivityComments VARCHAR(MAX) = NULL
	,@FromAddress VARCHAR(4000)
	,@ReplyToAddress VARCHAR(4000) = ''
	,@CCAddress VARCHAR(4000) = ''
	,@BCCAddress VARCHAR(4000) = ''
	,@Subject VARCHAR(200) = ''
	,@Body VARCHAR(MAX) = ''
	,@Headers VARCHAR(MAX) = ''
	,@Attachments VARCHAR(MAX) = ''
	,@MassEmail CHAR(1) = 'N'
	,@IdDripEmail INT = 0
	,@BodyText VARCHAR(MAX) = NULL
	,@IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
	,@AccountName VARCHAR(500) = NULL
	,@IdWebsite INT = NULL
	,@IdContactGroup INT = NULL
	,@PublicAccessToken VARCHAR(500) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from  
	-- interfering with SELECT statements.  
	SET NOCOUNT ON;

	DECLARE @IdContact INT
		,@ToAddress VARCHAR(4000)
		,@ValidationGuid VARCHAR(500) = NULL
		,@Min INT
		,@Max INT

	SELECT @Min = Min(IdContact)
		,@Max = Max(IdContact)
	FROM @ContactsTVP

	WHILE @Min <= @Max
	BEGIN
		SELECT @IdContact = Idcontact
			,@ToAddress = ContactEmail
			,@ValidationGuid = ValidationGuid
		FROM @ContactsTVP
		WHERE IdContact = @Min

		IF @IdAccountGroup = 279
		BEGIN
			DECLARE @AgentName VARCHAR(200) = NULL
				,@ContactIdAgent VARCHAR(50)

			SELECT @ContactIdAgent = IdAgent
			FROM [172.20.21.21].CRM.dbo.Contact WITH (NOLOCK)
			WHERE Idcontact = @IdContact

			IF ISNULL(@ContactIdAgent, '') <> ''
			BEGIN
				SELECT @AgentName = AgentNameFirst + ' ' + AgentNameLast
				FROM [172.20.21.21].CRM.dbo.Cache_Agent WITH (NOLOCK)
				WHERE IdWebsite = 279
					AND IdAgent = @ContactIdAgent

				SET @Subject = @Subject + ' ' + ISNULL(@AgentName, 'Agent')
			END
			ELSE
				SET @Subject = @Subject + ' Agent'
		END

		-----------------------------------------------------------------------------------------------------------------  
		-- Declare Variables  
		-----------------------------------------------------------------------------------------------------------------  
		DECLARE @ServiceUrl VARCHAR(200)
			,@CRMEnvironment VARCHAR(200)
			,@EmailEnableTracking VARCHAR(200)
			,@EmailEnableUnsubscription VARCHAR(200)
			,@IdLeadActivity INT
			,@Comments VARCHAR(MAX)
			,@ActivityType INT = 1160
			,--Default "Email" Activity  
			@TrackBody VARCHAR(MAX)
			,@TrackClick VARCHAR(MAX)
			,@IdCampaignEmail INT
			,
			---@ValidationGuid VARCHAR(200),  
			@TrackOpen VARCHAR(MAX)
			,@TrackOpenText VARCHAR(MAX)
			,@Unsubscribe VARCHAR(MAX) = ''
			,@UnsubscribeText VARCHAR(MAX) = ''
			,@IdSMTPConfig INT = 0
			,@IdEmail INT
			,@FooterCode NVARCHAR(4000)
			,@FooterCodeText NVARCHAR(4000)
			,@FooterChange CHAR(1) = 'N'
			,@CampaignPublicAccessUrl VARCHAR(500) = 'http://stmservice.crm.gabriels.net/viewInBrowser?accesstoken='
			,@IdListing VARCHAR(MAX)
			,@IdLead INT

		SELECT @CCAddress = ContactAgentEmail
		FROM Process_ListingAlert
		WHERE IdCampaign = @IdCampaign
			AND IdWebsite = 567

		-----------------------------------------------------------------------------------------------------------------  
		-- Get Environment Variables  
		-----------------------------------------------------------------------------------------------------------------  
		SET @ServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')
		SET @CRMEnvironment = dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment')
		SET @EmailEnableTracking = dbo.udf_CRM_GetEnvironmentVariable('EmailEnableTracking') --'Y'  
		SET @EmailEnableUnsubscription = dbo.udf_CRM_GetEnvironmentVariable('EmailEnableUnsubscription')
		-----------------------------------------------------------------------------------------------------------------  
		-- Get Other Variables  
		-----------------------------------------------------------------------------------------------------------------  
		SET @ValidationGuid = CASE 
				WHEN ISNULL(@ValidationGuid, '') = ''
					THEN NEWID()
				ELSE @ValidationGuid
				END

		--   
		IF ISNULL(@PublicAccessToken, '') <> ''
		BEGIN
			SET @CampaignPublicAccessUrl = @CampaignPublicAccessUrl + @PublicAccessToken
		END
		ELSE
			SET @CampaignPublicAccessUrl = ''

		IF ISNULL(@IdContactGroup, '') = 325
			SET @EmailEnableUnsubscription = 'N'

		--Kuper Service URL change--KUPER-441  
		IF @IdWebsite = 452
			SET @ServiceUrl = 'http://subscription.kupersir.com'

		-----------------------------------------------------------------------------------------------------------------  
		--Decker Bullock link to view the mail in the browser  
		IF @IdAccountGroup = 10
			AND @IdAccount IN (
				517
				,4246
				,83246
				)
			AND @IdCampaign <> 0
		BEGIN
			-- Listing Alert Campaign doesn't have its own public access url, need to exclude. --11/04/2016 by Brian  
			IF @PublicAccessToken IS NOT NULL
				SET @Body = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><td style="padding:
0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666">Having difficulty reading this e-mail? <a href="http://stmservice.crm.gabr
iels.net/viewInBrowser?accesstoken=' + @PublicAccessToken + '">View it in your Web Browser</a></span></p></td></tr></tbody></table></div><br /><br />' + @Body
			SET @BodyText = 'Having difficulty reading this e-mail? http://stmservice.crm.gabriels.net/viewInBrowser?accesstoken=' + @PublicAccessToken + 'View it in your Web Browser' + @BodyText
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
			EXEC @IdLeadActivity = [172.20.21.21].CRM.dbo.[usp_CRM_AppendLeadActivity] @IdLeadContact = @IdContact
				,@ActivityType = @ActivityType
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = @Comments
				,@IdContact = @IdContact
				,@IdAccountGroup = @IdAccountGroup
				,@IdWebsite = @IdWebsite -- POTENTIAL CHANGE -- TEMP LOGIC  

			SELECT @IdLead = IdLead
			FROM [172.20.21.21].CRM.dbo.Lead WITH (NOLOCK)
			WHERE Idcontact = @IdContact

			INSERT INTO [172.20.21.21].CRM.dbo.Log_ListingAlert (
				IdLead
				,IdCampaign
				,IdListings
				,DateProcessed
				)
			SELECT @IdLead
				,@IdCampaign
				,@IdRecords
				,getdate()

			IF @EmailEnableTracking = 'Y'
			BEGIN
				DECLARE @sql NVARCHAR(max)

				CREATE TABLE #CampaignEmail (IdCampaignEmail INT)

				SET @sql = N'INSERT INTO CRM.dbo.CampaignEmail  
     (  
      IdCampaign, IdContact, IdRecords, DateCreated, ValidationGuid, ValidationStatus, IdDripEmail  
     )  
     VALUES  
     (  
      ''' + convert(VARCHAR, @IdCampaign) + ''',   
      ''' + convert(VARCHAR, @IdContact) + ''',  
      ''' + @IdRecords + ''',    
      GETDATE(),  
      ''' + @ValidationGuid + ''',    
      0,  
      ''' + convert(VARCHAR, @IdDripEmail) + '''  
     );  
       SELECT SCOPE_IDENTITY()';

				INSERT INTO #CampaignEmail
				EXEC [172.20.21.21].master..sp_executesql @sql

				SELECT @IdCampaignEmail = IdCampaignEmail
				FROM #CampaignEmail

				--Update Log Activity with IdCampaignEmail  
				UPDATE [172.20.21.21].CRM.dbo.LeadActivity
				WITH (ROWLOCK)

				SET IdCampaignEmail = @IdCampaignEmail
				WHERE IdLeadActivity = @IdLeadActivity

				--Set SMTP Configurations (0 = GTS hosted mail server, otherwise client is using their own mail server)  
				--Added IdAccount = 0 for "enableSingleAccount" = false  
				SELECT @IdSMTPConfig = ISNULL(IdSMTPConfig, 0)
				FROM [172.20.21.21].CRM.dbo.Configuration_CustomSMTP WITH (NOLOCK)
				WHERE (
						IdAccount = @IdAccount
						OR IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
					AND Active = 'Y'

				---------------------------------------------------------------------------------------------------------      
				--BHHSNJ Footer Code  
				IF @IdAccountGroup = 514
				BEGIN
					SET @FooterCode = 
						'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>  
        <td style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">&copy;2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees 
of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or gu
aranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.  
            <img style="height:7px; vertical-align:top; display:inline;padding-right: 5px;" idfile="4191" src="https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif" title="equalHousing.gif" height="7"/><img style="heigh
t:7px; vertical-align:top; display:inline;" idfile="4192" src="https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png" title="Realtor_logo.png" height="7"/></td>  
            </tr></tbody></table></div>'
					SET @FooterCodeText = '©2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and th
e Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing O
pportunity.  
            https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png'
					SET @FooterChange = 'Y'
				END

				---------------------------------------------------------------------------------------------------------      
				--Rodeo Footer Code  
				IF @IdAccountGroup = 546
				BEGIN
					SET @FooterCode = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>  
        <td style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">Rodeo Realty,Inc does not guarantee the accuracy of the square footage, lot size or other information concerning t
he conditions or other features of property provided by the seller or obtained from public records or other sources, and the buyer is advised to independently verify the accuracy of the information through personal inspection and with appropriate professi
onals. This is not intended as a solicitation if your property is currently listed with another broker.<br>  
        Equal Housing Opportunity. CalBRE Lic#00951359<br>Rodeo Realty, Inc, CalBRE Lic#00951359<br>  
            </td>  
            </tr></tbody></table></div>'
					SET @FooterCodeText = 'Rodeo Realty,Inc does not guarantee the accuracy of the square footage, lot size or other information concerning the conditions or other features of property provided by the seller or obtained from public records or other sour
ces, and the buyer is advised to independently verify the accuracy of the information through personal inspection and with appropriate professionals. This is not intended as a solicitation if your property is currently listed with another broker.  
        Equal Housing Opportunity. CalBRE Lic#00951359  
        Rodeo Realty, Inc, CalBRE Lic#00951359'
					SET @FooterChange = 'Y'
				END

				---------------------------------------------------------------------------------------------------------  
				--AFH Footer Code  
				IF @IdWebsite = 258
				BEGIN
					SET @FooterCode = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr>  
            <td style="color:#737373; font-size: 6pt; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">&copy;MMXVII Sotheby’s International Realty and the Sotheby’s International Realty logo are registered (or unr
egistered) service marks used with permission. Each Office Is Independently Owned And Operated. Equal Housing Opportunity.  
            </tr></tbody></table></div>'
					SET @FooterCodeText = '©MMXVII Sotheby’s International Realty and the Sotheby’s International Realty logo are registered (or unregistered) service marks used with permission. Each Office Is Independently Owned And Operated. Equal Housing Opportunity
.'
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
						SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + '.<br>' + @AccountName + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
									please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
						FROM vw_Admin_Accounts a WITH (NOLOCK)
						WHERE a.IdAccount = 1
							AND a.IdAccountGroup = @IdAccountGroup
					ELSE IF @IdWebsite = 258
						SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
								WHEN ISNULL(b.AccountAddress2, '') = ''
									THEN ''
								ELSE ' '
								END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + '<br>' + @AccountName + ' respects your privacy' + '.<br>' + 'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + CASE 
								WHEN ISNULL(b.AccountAddress2, '') = ''
									THEN ''
								ELSE ' '
								END + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + 'Office: 404.237.5000' + @AccountName + ' respects your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
						FROM vw_Admin_Accounts a WITH (NOLOCK)
						LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
							AND a.IdAccountGroup = b.IdAccountGroup
						WHERE a.IdAccount = @IdAccount
							AND a.IdAccountGroup = @IdAccountGroup
					ELSE IF @IdWebsite = 493
						SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by <a href="https://www.gabriels.net/" target="_blank" style="text-decoration:none;">Gabriels Technology Solutions</a> on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + '<br/>' + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + @AccountName + ' respect your privacy' + '.<br/>' + 
							'To opt-out of this mailing, please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + LTRIM(RTRIM(ISNULL(b.AccountAddressCity, ''))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '. ' + ' Office: 404.237.5000' + ' ' + @AccountName + ' respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
						FROM vw_Admin_Accounts a WITH (NOLOCK)
						LEFT JOIN [Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
							AND a.IdAccountGroup = b.IdAccountGroup
						WHERE a.IdAccount = @IdAccount
							AND a.IdAccountGroup = @IdAccountGroup
					ELSE IF @IdWebsite = 452
						SELECT @Unsubscribe = '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><tr><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666"> This e-mail was sent by ' + ISNULL(a.AccountName, '') + '<br>located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.<br>' + @AccountName + ' respect your privacy. To opt-out of this mailing, <br />please click here: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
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
						INNER JOIN [Cache_Accounts_LocationInfo] b ON a.IdAccount = b.IdAccount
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
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:21px;color:#AAAAAA;font-size:11pt;">
							<div style="text-align:center;text-decoration:none;"><span style="font-size:11pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">Christie''s International Real Estate</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + '+1 212 974 4529' + '</div><br/>' + 
								'<div style="text-align:center;">' + @AccountName + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
								,@UnsubscribeText = 'This e-mail was sent by Christie''s International Real Estate ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(ISNULL(b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' +1 212 974 4529' + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:21px;color:#AAAAAA;font-size:11pt;">
							<p style="text-align:center;text-decoration:none;"><span style="font-size:11pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">' + COALESCE(@AccountName, A.AccountName, '') + '</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + COALESCE(
									NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + COALESCE(@AccountName, A.AccountName, '') + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
								,@UnsubscribeText = 'This e-mail was sent by  ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
							<table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="padding:0;line-height:21px;color:#AAAAAA;font-size:11pt;">
							<p style="text-align:center;text-decoration:none;"><span style="font-size:11pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#AAAAAA"> 
							This email was sent by:<br> <a href="https://www.christiesrealestate.com/" target="_blank" style="text-decoration:none;">
							<span style="color:#AAAAAA">' + @AccountName + '</span></a> <br>' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.
								BrokerPhoneOffice, '') + '</p>' + '<div style="text-align:center;">' + @AccountName + ' Group respects your privacy' + '.</div>' + '<div style="text-align:center;">' + 'To opt out of this mailing, please click to: ' + '<a target="_blank" href="' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid + '" style="text-decoration-color:#AAAAAA;"><span style="color:#AAAAAA;">Unsubscribe</span></a></span></div></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by ' + COALESCE(@AccountName, A.AccountName, '') + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress1, ''))) + ' ' + LTRIM(RTRIM(ISNULL(b.AccountAddress2, ''))) + ' ' + '| ' + dbo.INITCAP(LTRIM(RTRIM(ISNULL(b.AccountAddressCity, '')))) + ', ' + LTRIM(RTRIM(COALESCE(U.Abbreviation, b.AccountAddressState, ''))) + ' ' + '| ' + LTRIM(RTRIM(ISNULL(b.AccountAddressZip, ''))) + '<br/>' + ' ' + COALESCE(NULLIF(c.BrokerPhonePrimary, ''), c.BrokerPhoneOffice, '') + '<br><br>' + @AccountName + ' Group respect your privacy' + '.' + 'To opt-out of this mailing, please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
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
							'/unsubscribe?verificationcode=' + @ValidationGuid + '">Unsubscribe</a>.</span></p></td></tr></tbody></table></div>'
							,@UnsubscribeText = 'This e-mail was sent by Gabriels Technology Solutions on behalf of ' + ISNULL(a.AccountName, '') + ' located at ' + ISNULL(b.AccountAddress1, '') + ' ' + ISNULL(b.AccountAddress2, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.' + @AccountName + ' respect your privacy. To opt-out of this mailing, 
														please click here: ' + @ServiceUrl + '/unsubscribe?verificationcode=' + @ValidationGuid
						FROM vw_Admin_Accounts a WITH (NOLOCK)
						LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
							AND a.IdAccountGroup = b.IdAccountGroup
						WHERE a.IdAccount = @IdAccount
							AND a.IdAccountGroup = @IdAccountGroup
				END

				---select @body  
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
							THEN REPLACE(@Body, '(TrackClick)', @TrackClick) + '<div>' + @TrackOpen + @FooterCode + @Unsubscribe + '</div>'
						ELSE REPLACE(@Body, '(TrackClick)', @TrackClick) + '<div>' + @TrackOpen + @Unsubscribe + '</div>'
						END
				SET @BodyText = CASE 
						WHEN @FooterChange = 'Y'
							THEN REPLACE(@BodyText, '(TrackClick)', @TrackClick) + @TrackOpenText + @FooterCodeText + @UnsubscribeText
						ELSE REPLACE(@BodyText, '(TrackClick)', @TrackClick) + @TrackOpenText + @UnsubscribeText
						END
				SET @Body = REPLACE(@Body, '(TrackClick)', '')
				SET @BodyText = REPLACE(@BodyText, '(TrackClick)', '')
			END

			-------------------------------------------  
			-- Create Main Email  
			-------------------------------------------  
			INSERT INTO [172.20.21.21].CRM.dbo.Queue_Email (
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
				,IdCampaignEmail
				,CampaignPublicAccessUrl
				,BodyText
				,ValidationGuid
				)
			VALUES (
				@FromAddress
				,@ReplyToAddress
				,@ToAddress
				,@CCAddress
				,'praveennrjobs@gmail.com'
				,@Subject
				,@TrackBody
				,@Headers
				,@Attachments
				,GETDATE()
				,ISNULL(@IdSMTPConfig, 0)
				,@IdCampaignEmail
				,@CampaignPublicAccessUrl
				,ISNULL(@BodyText, '')
				,@ValidationGuid
				)

			SET @IdEmail = SCOPE_IDENTITY()
		END

		SELECT @Min = Min(IdContact)
		FROM @ContactsTVP
		WHERE IdContact > @Min
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_PushEmailQueue
	TO [crm]