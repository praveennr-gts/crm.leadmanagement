SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_PropertyWebsiteExpirationNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_PropertyWebsiteExpirationNotification
GO

IF OBJECT_ID('usp_CRM_PropertyWebsiteExpirationNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_PropertyWebsiteExpirationNotification
GO

CREATE PROCEDURE [dbo].[usp_CRM_PropertyWebsiteExpirationNotification]
AS
BEGIN
	DECLARE @FromAddress VARCHAR(200)
		,@ToAddress VARCHAR(200) = ''
		,@Subject VARCHAR(200) = ''
		,@Body NVARCHAR(MAX) = ''
		,@Min INT
		,@Max INT
		,@TempPropertyWebsiteURL VARCHAR(500)
		,@TempDateExpired DATETIME
		,@TempAgentNameFirst VARCHAR(200)
		,@TempAgentEmail VARCHAR(200)
		,@TempDateCreated DATETIME
		,@TempIdListing VARCHAR(200)
		,@TempAddress VARCHAR(300)
		,@TempExpiryDay INT
		,@Year INT = YEAR(GETDATE())
		,@Logo VARCHAR(800)
		,@BccAddress VARCHAR(4000)
		,@HelpAddress VARCHAR(400)
		,@IdWebsite INT
		,@WebsiteURL VARCHAR(800)
		,@OfficeName VARCHAR(400)
		,@OfficeAddress VARCHAR(4000)
		,@IdSMTPConfig INT = NULL

	CREATE TABLE #PropertyWebsiteExpiration (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,DateCreated DATETIME
		,IdListing VARCHAR(200)
		,PropertyWebsiteURL VARCHAR(500)
		,DateExpired DATETIME
		,FirstAgent VARCHAR(200)
		,AgentNameFirst VARCHAR(200)
		,AgentEmail VARCHAR(200)
		,Address VARCHAR(300)
		,ExpiryDay INT
		,FromAddress VARCHAR(400)
		,BccAddress VARCHAR(4000)
		,HelpAddress VARCHAR(400)
		,OfficeName VARCHAR(400)
		,OfficeAddress VARCHAR(4000)
		)

	INSERT INTO #PropertyWebsiteExpiration
	SELECT LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) AS IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
		,b.DayToBeNotified
		,b.FromAddress
		,b.BccAddress
		,b.HelpAddress
		,b.OfficeName
		,b.OfficeAddress
	FROM Listing_PropertyWebsite a WITH (NOLOCK)
	INNER JOIN Configuration_PropertyWebsiteExpirationNotification b WITH (NOLOCK) ON left(a.IdListing, CHARINDEX('-', a.IdListing) - 1) = b.IdWebsite
	INNER JOIN [10.80.0.161].[RE_SIR].dbo.Endeca_ListingsByIdWebsite c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.idwebsite = b.idwebsite
	INNER JOIN [10.80.0.161].[RE_SIR].dbo.Endeca_Listings f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [10.80.0.161].[RE_SIR].dbo.[Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON convert(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = b.Idwebsite
	WHERE a.IdListing LIKE '%-%'
		AND DATEDIFF(DAY, GETDATE(), DateExpired) = b.DayToBeNotified
		AND LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) = b.Idwebsite
		AND B.[Platform] = 'SIR'
		AND b.Active = 1

	INSERT INTO #PropertyWebsiteExpiration
	SELECT LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) AS IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,EL.IdAgent
		,EL.Agent1Name
		,EL.Agent1Email
		,EL.Address
		,b.DayToBeNotified
		,b.FromAddress
		,b.BccAddress
		,b.HelpAddress
		,b.OfficeName
		,b.OfficeAddress
	FROM Listing_PropertyWebsite a WITH (NOLOCK)
	INNER JOIN Configuration_PropertyWebsiteExpirationNotification b WITH (NOLOCK) ON a.IdListing LIKE CAST(b.IdWebsite AS VARCHAR) + '-%offline%'
	INNER JOIN [10.80.0.126].[RE_RENO_PersistentRecords].dbo.Endeca_Listings_History EL WITH (NOLOCK) ON EL.IdRecord_Web = REPLACE(a.IdListing, '-offline', '')
		AND EL.Idwebsite = b.IdWebsite
	WHERE a.ProcessStatus = 1
		AND DATEDIFF(DAY, GETDATE(), DateExpired) = b.DayToBeNotified
		AND b.Active = 1

	IF EXISTS (
			SELECT 1
			FROM #PropertyWebsiteExpiration
			)
	BEGIN
		SELECT @Min = MIN(IdNo)
			,@Max = MAX(IdNo)
		FROM #PropertyWebsiteExpiration

		WHILE @Min <= @Max
		BEGIN
			SELECT @ToAddress = AgentEmail
				,@TempPropertyWebsiteURL = PropertyWebsiteURL
				,@TempDateExpired = DateExpired
				,@TempAgentNameFirst = AgentNameFirst
				,@TempAgentEmail = AgentEmail
				,@TempDateCreated = DateCreated
				,@TempIdListing = IdListing
				,@TempAddress = Address
				,@TempExpiryDay = ExpiryDay
				,@FromAddress = FromAddress
				,@BccAddress = BccAddress
				,@HelpAddress = HelpAddress
				,@IdWebsite = IdWebsite
				,@OfficeName = OfficeName
				,@OfficeAddress = OfficeAddress
			FROM #PropertyWebsiteExpiration
			WHERE IdNo = @Min

			SELECT @IdSMTPConfig = CC.IdSMTPConfig
			FROM Configuration_CustomSMTP CC WITH (NOLOCK)
			LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite
			INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CC.IdAccountGroup = CP.IdAccountGroup
				AND CC.IdAccount = CASE 
					WHEN CW.IdWebsite IS NULL
						THEN CC.IdAccount
					ELSE CP.IdAccount
					END
			WHERE CP.ClientIdWebSite = @IdWebsite

			SELECT TOP 1 @Logo = REPLACE(CF.TemplateHeaderLogo, '/bright/', '/dark/')
				,@WebsiteURL = CASE 
					WHEN CP.WebsiteURL LIKE 'http%://%'
						THEN CP.WebsiteURL
					ELSE 'http://' + CP.WebsiteURL
					END
			FROM Configuration_Feature CF WITH (NOLOCK)
			INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CF.IdAccountGroup = CP.IdAccountGroup
				AND CF.IdAccount = CP.IdAccount
				AND CP.ClientIdWebSite = @IdWebsite

			SET @Subject = 'Property Website Expiration Notice - ' + COALESCE(@TempAddress, @TempPropertyWebsiteURL, '')
			--- Generate Message Body
			SET @Body = '<body style="min-height: 1000px;background-color: #ebebeb;">
<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">
<tr>
<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;"><table width="490" style="margin-left: auto;margin-right: auto;width: 490px;">
<tr>
<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #ffffff;"><table style="border-collapse: collapse;">
<tr>
<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;padding-top: 12px;"><a href="' + @WebsiteURL + 
				'" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;"><img src="' + ISNULL(@Logo, '') + '" width="200" alt="GGSIR" style="width: 200px;-ms-interpolation-mode: bicubic;display: block;"></a></td>
</tr>
</table></td>
</tr>
<tr>
<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;"><p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Dear {{Agent}},</p>
<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Below is a list of property websites that will expire in the next ' + CONVERT(VARCHAR, @TempExpiryDay) + 
				' day(s).<br><br>If you would like to renew the site, please reply to this email or email ' + ISNULL(@HelpAddress, '') + 
				'</p>
</tr>
<tr>
<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;"><table style="border-collapse: collapse;background-color: #ffffff;">
<tr>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Date Created</th>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Listing Details</th>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Expiration Date</th>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Expires In</th>
              </tr>
'

			SELECT @Body = @Body + '<tr bgcolor ="#FFFF99">' + '<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 14px;line-height: 19px;color: #54565c;vertical-align: top;">' + CONVERT(CHAR(10), @TempDateCreated, 126) + '</td>' + '<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;vertical-align: top;font-size: 14px;line-height: 19px;color: #54565c;">  
               <a href="' + ISNULL(@TempPropertyWebsiteURL, '') + '" target="_blank" style="font-size:0.8em;">' + ISNULL(@TempPropertyWebsiteURL, '') + '</a></td>' + '<td style="padding-bottom: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 14px;line-height: 19px;color: #54565c;vertical-align: top;">' + CONVERT(CHAR(10), @TempDateExpired, 126) + '</td>' + 
				'<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: right;vertical-align: top;width: 64px;font-size: 14px;line-height: 19px;color: #54565c;">' + Convert(VARCHAR, @TempExpiryDay) + ' Day(s)</td>' + '</tr>'

			SET @Body = @Body + '             
            </table></td>
        </tr>

        <tr>
          <td style="padding-top: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 21px;width: 544px;color: #b2b2b2;">This e-mail was sent by <a href="https://www.gabriels.net" target="_blank" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">Gabriels Technology Solutions</span></a> on behalf of ' + @OfficeName + '

located at ' + @OfficeAddress + ' <br>
            Powered by <a href="https://www.gabriels.net/velocity#email" target="_blank" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">Velocity</span></a></td>
        </tr>
      </table>
  </tr>
</table>
</body>'
			SET @Body = REPLACE(@Body, '{{Agent}}', @TempAgentNameFirst)

			INSERT INTO crm.dbo.Queue_Email (
				FromAddress
				,ReplyToAddress
				,ToAddress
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
				,@HelpAddress
				,@ToAddress				
				,@BccAddress
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				,ISNULL(@IdSMTPConfig, 100)
				)

			SET @Min = @Min + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_PropertyWebsiteExpirationNotification
	TO [crm]