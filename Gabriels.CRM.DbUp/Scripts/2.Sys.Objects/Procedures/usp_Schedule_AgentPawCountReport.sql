SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Schedule_AgentPawCountReport') IS NOT NULL
	DROP PROCEDURE usp_Schedule_AgentPawCountReport
GO

CREATE PROCEDURE [dbo].[usp_Schedule_AgentPawCountReport] -- '02/01/2017'
	@SnapShotDate VARCHAR(100)
AS
BEGIN
	DECLARE @FromAddress VARCHAR(4000) = '<crm@gabriels.net>'
		,@ToAddress VARCHAR(4000) = 'praveen@gabriels.net'
		,@CCAddress VARCHAR(4000) = 'agarcia@GABRIELS.NET'
		,@Subject VARCHAR(200) = 'PAW Count Report'
		,@Body VARCHAR(MAX) = ''
		,@Min INT
		,@Max INT
		,@WebsiteName VARCHAR(500)
		,@AgentCount INT
		,@MinId INT
		,@MaxId INT
		,@IdWebsite INT

	CREATE TABLE #PAWWebsites (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		)

	INSERT INTO #PAWWebsites
	SELECT DISTINCT IdWebSite
	FROM dbo.Cache_PawCount

	SELECT @MinId = MIN(IdNo)
		,@MaxId = MAX(IdNo)
	FROM #PAWWebsites

	CREATE TABLE #ClientEmail (
		IdNo INT IDENTITY(1, 1)
		,Email VARCHAR(100)
		,IdWebSite INT
		)

	CREATE TABLE #Active_PAW_Agents (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,IdAgent VARCHAR(50)
		,AgentName VARCHAR(100)
		,ActivateDate VARCHAR(100)
		,PAWURL VARCHAR(200)
		)

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @IdWebsite = IdWebSite
		FROM #PAWWebsites
		WHERE IdNo = @MinId

		INSERT INTO #ClientEmail
		SELECT d.Email
			,@IdWebsite
		FROM dbo.GTS_CustomerInfo a
		INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		INNER JOIN dbo.Contact d ON c.IdContact = d.IdParentContact
		INNER JOIN dbo.Cache_PawCount e ON a.IdWebsite = e.Idwebsite
		INNER JOIN Contacttag ct ON d.IdContact = ct.IdContact
		WHERE a.IdWebsite = @IdWebsite
			AND ct.Tag LIKE '%A/P%'
			AND c.IdContactStatus >= 1000

		IF EXISTS (
				SELECT 1
				FROM #ClientEmail
				WHERE IdWebSite = @IdWebsite
				)
		BEGIN
			SET @ToAddress = STUFF((
						SELECT ',' + Email
						FROM #ClientEmail
						WHERE IdWebSite = @IdWebsite
						ORDER BY IdNo
						FOR XML PATH('')
						), 1, 1, '')

			INSERT INTO #Active_PAW_Agents (
				IdWebsite
				,IdAgent
				,AgentName
				,ActivateDate
				,PAWURL
				)
			SELECT IdWebsite
				,IdAgent
				,AgentName
				,DateActivated
				,PAWurl
			FROM dbo.GTS_Billing_PAW
			WHERE IdWebsite = @IdWebsite
				AND SnapShotDate = @SnapShotDate

			SELECT @AgentCount = COUNT(*)
			FROM #Active_PAW_Agents
			WHERE IdWebsite = @IdWebsite

			SELECT @WebsiteName = Customername
			FROM dbo.Cache_PAWCount
			WHERE Idwebsite = @Idwebsite

			--- Generate Message Body
			SET @Body = 
				'<body style="min-height: 1000px;background-color: #ebebeb;">
<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">
<tr>
<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;"><table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">
<tr>
<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #FFFFFF;"><table style="border-collapse: collapse;">
<tr>
<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;"><a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;"><img src="https://s3.amazonaws.com/gtsmedia/[921e210f-e920-4a58-a7bb-df4ea3112e71]Blue-Logo-small.png" width="200" height="48" alt="Xcelerate CRM" style="height: 48px;width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;"></a></td>
</tr>
</table></td>
</tr>
<tr>
<td style="padding: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;"><p style="font-family: Arial, Helvetica, sans-serif;font-size: 14px;text-align: left;">Dear Admin,</p>
<p style="margin-bottom: 5px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;text-align: left;">
Below is a list of all Premium Agent Websites (PAW) for ' 
				+ @WebsiteName + ' active in the previous month.<br><br>Total PAW Count = ' + CONVERT(VARCHAR(10), @AgentCount) + 
				'<br><br>Please note the following:
<ol type="1" style="margin-top:5px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;">
<li>All PAWs activated prior to 01/01/2015 are listed with that date.</li>
<li>Your invoice reflects PAWs active in the previous month.</li>
</ol>
</p>
</td></tr>
<tr>
<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;"><table width="544" style="border-collapse: collapse;background-color: #ffffff;">
<tr>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Agent Id</th>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Agent Name</th>
<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-top: 6px;padding-bottom: 6px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">Activation Date</th>
 <th style="font-family: Arial, Helvetica, sans-serif;text-align: center;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">PAW URL</th>
              </tr>'

			SELECT @Body = @Body + '<tr>' + '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">' + IdAgent + '</td>' + '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">' + AgentName + '</td>' + '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">' + ActivateDate + '</td>' + 
				'<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">' + PAWURL + '</td>' + '</tr>'
			FROM #Active_PAW_Agents
			WHERE Idwebsite = @Idwebsite
			ORDER BY AgentName

			SET @Body = @Body + '
						</table></td>
        </tr>'
			SET @Body = @Body + '</tr>
		<tr>
<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;"><table width="544" style="border-collapse: collapse;background-color: #ffffff;">
        <tr>
          <td style="padding-top: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 21px;width: 544px;color: #b2b2b2;">© 2016 Xcelerate CRM. All Rights Reserved. <br>
            <a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">9 East 40th St, New York, NY 10017</span></a></td>
        </tr>
      </table>
  </tr>
</table>
</body>'

			SELECT @Subject = Customername + ' - PAW Count Report'
			FROM dbo.Cache_PAWCount
			WHERE Idwebsite = @Idwebsite

			-- Add Email to Queue
			-- IdSMTPConfig = 100, use gts.xcelerate@gmail.com for reporting purpose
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
				,@CCAddress
				,'praveen@gabriels.net'
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				,0
				)
		END

		SET @MinId = @MinId + 1
		SET @ToAddress = ''
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Schedule_AgentPawCountReport
	TO [crm]