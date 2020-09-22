SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_KuperSIR_DealClosed_Notification') IS NOT NULL
	DROP PROCEDURE usp_CRM_KuperSIR_DealClosed_Notification
GO

CREATE PROCEDURE [dbo].[usp_CRM_KuperSIR_DealClosed_Notification]
	@IdDeal INT
AS
BEGIN
	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = ''
		,@CCAddress VARCHAR(4000) = ''
		,@BCCAddress VARCHAR(4000) = 'xcelerate@gabriels.net'
		,@Subject VARCHAR(200) = 'Info Needed - Testimonial Request - '
		,@AgentName VARCHAR(300)
		,@AgentName1 VARCHAR(300)
		,@AgentEmail VARCHAR(300)
		,@AgentEmail1 VARCHAR(300)
		,@AgentEmail2 VARCHAR(300)
		,@ListingAddress VARCHAR(300)
		,@DealStatus VARCHAR(300)
		,@DealLink VARCHAR(500)
		,@AddressDisplay VARCHAR(300)
		,@ContractPrice MONEY

	SET @AgentName = (
			SELECT ISNULL(FirstName + ' ' + LastName, '')
			FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN Deal B WITH (NOLOCK) ON A.IdAgent = B.IdAgentlist
			WHERE IdDeal = @IdDeal
			)
	SET @AgentName1 = (
			SELECT ISNULL(FirstName + ' ' + LastName, '')
			FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN Deal B WITH (NOLOCK) ON A.IdAgent = B.IdAgentBuy
			WHERE IdDeal = @IdDeal
			)
	SET @AgentEmail = (
			SELECT ISNULL(a.Email, '')
			FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN Deal B WITH (NOLOCK) ON A.IdAgent = B.IdAgentlist
			WHERE IdDeal = @IdDeal
			)
	SET @AgentEmail1 = (
			SELECT ISNULL(a.Email, '')
			FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN Deal B WITH (NOLOCK) ON A.IdAgent = B.IdAgentBuy
			WHERE IdDeal = @IdDeal
			)
	SET @AgentEmail2 = ISNULL(@AgentEmail, @AgentEmail1)
	SET @AddressDisplay = (
			SELECT ISNULL(AddressDisplay, '')
			FROM Deal WITH (NOLOCK)
			WHERE IdDeal = @IdDeal
			)
	SET @ContractPrice = (
			SELECT ISNULL(CONVERT(VARCHAR, CAST(ContractPrice AS MONEY)), '')
			FROM Deal WITH (NOLOCK)
			WHERE IdDeal = @IdDeal
			)
	SET @ListingAddress = LTRIM(RTRIM(ISNULL(@AddressDisplay + ',', '') + CONVERT(VARCHAR, CAST(@ContractPrice AS MONEY))))
	SET @DealStatus = (
			SELECT B.NAME
			FROM Deal a WITH (NOLOCK)
			INNER JOIN Configuration_DealStatuses b WITH (NOLOCK) ON a.IdDealStatus = b.IdDealStatus
			WHERE a.IdDeal = @IdDeal
			)
	SET @DealLink = 'http://connect.kuperrealty.com/DealDetail/' + CONVERT(VARCHAR(20), ISNULL(@IdDeal, ''))
	SET @Body = 
		'<body style="min-height: 1000px;background-color: #ebebeb;">
<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">
<tr>
	<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;">
		<table width="544" style="margin-left: auto;margin-right: auto;width: 544px;background-color:#FFF;">
			<tr>
				<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;">
					<table style="border-collapse: collapse;">
						<tr>
							<td></td>
						</tr>
						<tr>
							<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;" valign="middle" >
								<a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;">
									<img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/kuper_horz.png" title="Kuper SIR" width="200" alt="Kuper SIR" style="width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;">
								</a>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			
			<tr>
				<td valign="top" width="100%">
					<table width="100%" border="0" cellpadding="0" cellspacing="0">
			
						<tr>
							<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
								<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Hi ' 
		+ ISNULL(@AgentName, @AgentName1) + ',</p>
								<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;">Congratulations on the new closed transaction!<br/><br/> Please provide the client info to initiate the automated testimonial request.</p>
								Listing Address:' + @ListingAddress + '</br> 
								Status: ' + @DealStatus + '</br>' + 
		'</td>
						</tr>
		   			</table>
		   			</td>
		   			</tr>
		   	<tr>
						<td align="center" class="eBody" style="margin-top: 0;margin-left: 0;margin-right: 0;margin-bottom: 0;padding-top: 16px;padding-bottom: 0;padding-left: 16px;padding-right: 16px;border-collapse: collapse;border-spacing: 0;-webkit-text-size-adjust: none;font-family: Arial, Helvetica, sans-serif;width: 512px;color: #54565c;background-color: #ffffff;">
						<table align="center" border="0" cellpadding="0" cellspacing="0" class="defaultBtn alignCenter" style="margin-top: 0;margin-left: auto;margin-right: auto;margin-bottom: 0;padding-top: 0;padding-bottom: 0;padding-left: 0;padding-right: 0;mso-table-lspace: 0pt;mso-table-rspace: 0pt;border-collapse: collapse;border-spacing: 0;text-align: center;">
							<tbody>
								<tr>
         <td style="padding: 10px 20px; border-radius: 5px;background-color: #235daa;"><a href="' + @DealLink + 
		'" style="display: inline-block;text-decoration: none;-webkit-text-size-adjust: none;font-family: Arial, Helvetica, sans-serif;color: #ffffff;"><span style="text-decoration: none; font-size: 16px; color: #ffffff;">View Transaction Details</span></a></td>
        </tr>' + '
							</tbody>
						</table>
						</td>
						<!-- end .eBody -->
					</tr>'
	SET @BODY = @Body + '<tr><td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;">
	<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;color: #000000;text-align: left;"></p></td></tr></table></td></tr></table></body>'

	IF (ISNULL(@AgentEmail2, '') <> '')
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
			,@AgentEmail2
			,''
			,'xcelerate@gabriels.net,ragul@gabriels.net'
			,@Subject + @AddressDisplay
			,@Body
			,''
			,''
			,GETDATE()
			,0
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_KuperSIR_DealClosed_Notification
	TO [crm]