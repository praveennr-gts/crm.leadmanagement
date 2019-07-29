SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetDailyZillowTruliaLead_UnlimitedSIR') IS NOT NULL
	DROP PROCEDURE usp_Report_GetDailyZillowTruliaLead_UnlimitedSIR
GO

CREATE PROCEDURE [dbo].[usp_Report_GetDailyZillowTruliaLead_UnlimitedSIR]
AS
BEGIN

	DECLARE @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>',
			@ToAddress VARCHAR(4000) = 'marketing@unlimitedsir.com,marketingteam@unlimitedsir.com',
			@CCAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com,praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net,tmorgan@GABRIELS.NET',
			@Subject VARCHAR(200) = 'Daily Zillow/Trulia Leads Report '+CONVERT(VARCHAR,CONVERT(DATE,GETDATE()-1)),
			@Body NVARCHAR(MAX) = '',
			@Body1 NVARCHAR(MAX) = '',
			@Date varchar(50)
			
			

		CREATE TABLE #TEMP(LeadName VARCHAR(300), LeadEmail VARCHAR(300), PhoneNumber VARCHAR(100), DateCreated VARCHAR(100), LeadType VARCHAR(100), [InquiryFromURL] VARCHAR(500))

		INSERT INTO #TEMP
		SELECT DISTINCT '<a target="_blank" href="http://unlimited.crm.gabriels.net/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(b.Idlead,''))+'">'+ISNULL(a.FirstName+' '+a.LastName,'')+'</a>',
		ce.Email,cp.Phone,MAX(A.DateCreated),C.Name,REPLACE(D.ReferrerUrl,'http://www.zillow.com/http://','http://')
			FROM Contact A WITH (NOLOCK)
			INNER JOIN Lead B WITH (NOLOCK)
			ON A.IdContact = B.IdContact
			INNER JOIN LeadType C WITH (NOLOCK)
			ON B.IdLeadType = C.IdLeadType
			INNER JOIN LeadRecordAssociation D WITH (NOLOCK)
			ON B.IdLead = D.IdLead
			LEFT JOIN ContactEmails ce
			ON a.IdContact=ce.IdContact and ce.[Primary] =1 
			LEFT JOIN ContactPhones cp
			ON a.IdContact=cp.IdContact and cp.[Primary]=1	
		WHERE A.IdAccount = 4039 and B.IdLeadType in(30,35,36)	
		AND CONVERT(DATE,A.DateCreated) = CONVERT(DATE,GETDATE()-1)
		GROUP BY '<a target="_blank" href="http://unlimited.crm.gabriels.net/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(b.Idlead,''))+'">'+ISNULL(a.FirstName+' '+a.LastName,'')+'</a>',
		ce.Email,cp.Phone,C.Name,D.ReferrerUrl 
		
		
		--IF EXISTS (SELECT 1 FROM #TEMP)--color:#000000; font-family: Georgia, serif; font-size:14px;
		--BEGIN	
			
		SET @Body = '<body style="min-height: 1000px;background-color: #ebebeb;">
<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">
<tr>
	<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;">
		<table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">
			<tr>
				<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;">
					<table style="border-collapse: collapse;">
						<tr>
							<td></td>
						</tr>
						<tr>
							<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;">
								<a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;">
									<img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/unlimitedsir.png" title="Unlimited SIR" width="200" alt="Unlimited SIR" style="width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;">
								</a>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
					<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Dear Team,</p>
					<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Please Find your Zillow/Trulia Leads incoming list below: </p>
				</td>
			</tr>
			<tr>
				<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;">
					<table style="border-collapse: collapse;background-color: #ffffff;">
						<tr>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">LeadName</th>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">LeadEmail</th>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">PhoneNumber</th>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">DateCreated</th>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">LeadType</th>
							<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #000000;background-color: #ffffff;">InquiryFromURL</th>
						</tr>'


			SELECT
				@Body = @Body
						 
						+ '<tr> <td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + LeadName + '</td>'
						+ '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + LeadEmail + '</td>'
						+ '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + PhoneNumber + '</td>'
						+ '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + DateCreated + '</td>'
						+ '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + LeadType + '</td>'
						+ '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #2196f3;vertical-align: top;">' + InquiryFromURL + '</td>'
						+ '</tr>'
			FROM  #TEMP

		


		SET @BODY	= @Body +'</table></td></tr><tr><td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
		<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Thanks,<br />Xcelerate CRM</p></td></tr></table></td></tr></table></body>'
		
		
		SET @Date = (SELECT CONVERT(date,GETDATE()-1))
		
		SET @Body1 = '<body style="min-height: 1000px;background-color: #ebebeb;">
<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">
<tr>
	<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;">
		<table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">
			<tr>
				<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;">
					<table style="border-collapse: collapse;">
						<tr>
							<td></td>
						</tr>
						<tr>
							<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;">
								<a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;">
									<img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/unlimitedsir.png" title="Xcelerate CRM" width="200" height="48" alt="Xcelerate CRM" style="height: 48px;width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;">
								</a>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
					<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Dear Team,</p>
					<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">There is no Zillow/Trulia Leads for the day '+@date+'</p>
					
				</td>
			</tr>'
		   	
		   	
	SET @BODY1	= @Body1 +'<tr><td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
	<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Thanks,<br />Xcelerate CRM</p></td></tr></table></td></tr></table></body>'	 
		
		
	IF EXISTS (SELECT 1 FROM #TEMP)
		BEGIN	
			
		INSERT INTO dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig
		)
		VALUES
		(
			@FromAddress, '', @ToAddress, '', @CCAddress, @Subject, @Body, '', '', GETDATE(), 100
		)		
	   END	
	
	ELSE 
		BEGIN
	
		INSERT INTO dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig
		)
		VALUES
		(
			@FromAddress, '', @ToAddress, 'marketingteam@unlimitedsir.com', @CCAddress, @Subject, @Body1, '', '', GETDATE(), 100
		)		
	   END	

			
END	


GO

GRANT EXEC
	ON [dbo].usp_Report_GetDailyZillowTruliaLead_UnlimitedSIR
	TO [crm]

