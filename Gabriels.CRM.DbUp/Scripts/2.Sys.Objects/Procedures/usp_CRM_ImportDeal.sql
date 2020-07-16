SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ImportDeal') IS NOT NULL
	DROP PROCEDURE usp_CRM_ImportDeal
GO

CREATE PROCEDURE [dbo].[usp_CRM_ImportDeal]
AS
BEGIN
	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = ''
		,@CCAddress VARCHAR(4000) = ''
		,@BCCAddress VARCHAR(4000) = 'xcelerate@gabriels.net'
		,@Subject VARCHAR(200) = 'Info Needed - Testimonial Request - '
		,@AgentName VARCHAR(300)
		,@AgentEmail VARCHAR(300)
		,@ListingAddress VARCHAR(300)
		,@DealStatus VARCHAR(300)
		,@DealLink VARCHAR(500)
		,@IdDeal INT
		,@AddressDisplay VARCHAR(300)
		,@Address VARCHAR(300)
		,@City VARCHAR(100)
		,@State VARCHAR(100)
		,@Zip VARCHAR(100)
		,@Concat VARCHAR(max)
		,@ContractPrice MONEY

	SELECT *
	INTO #TempDealImport
	FROM [$ListingsDatabase$].dbo.DealImport
	WHERE IdAccountGroup = 10
		AND IdAccount IN (
			SELECT idaccount
			FROM Cache_ParentAccounts
			WHERE IdWebsite = 452
			)
		AND CONVERT(CHAR(10), ImportDate, 126) = CONVERT(CHAR(10), GetDate() - 1, 126)
		AND DATEDIFF(MM, ClosingDate, GETDATE()) <= 2

	DECLARE @Min INT
		,@Max INT
		,@IdAccount INT
		,@Sales_Manager_EmailId1 VARCHAR(500)

	SELECT @Min = MIN(IdDeal)
		,@Max = MAX(IdDeal)
	FROM #TempDealImport

	WHILE @Min <= @Max
	BEGIN
		IF NOT EXISTS (
				SELECT *
				FROM RecordLookup
				WHERE IdRecord IN (
						SELECT '452-l-' + IdListing
						FROM #TempDealImport
						WHERE IdDeal = @Min
						)
				)
		BEGIN
			INSERT INTO RecordLookup (
				IdRecord
				,Title
				,Channel
				)
			SELECT '452-l-' + IdListing
				,AddressDisplay
				,'Sales'
			FROM #TempDealImport
			WHERE IdDeal = @Min
		END

		IF NOT EXISTS (
				SELECT 1
				FROM dbo.Deal
				WHERE IdAccountGroup = 10
					AND IdAccount = 874
					AND IdListing IN (
						SELECT '452-l-' + IdListing
						FROM #TempDealImport
						WHERE IdDeal = @Min
						)
					AND Idlead = 0
					AND IdDealSide = 2
					AND CommissionBuy = 0.00
					AND CommissionList = 0.00
					AND CreatedBy IN (
						SELECT IdAppUser
						FROM Appuser
						WHERE IdRecord = '874-admin'
						)
					AND Active = 'Y'
					AND IdDealStatus = 20
					AND IdDealType = 10
					AND IdAgentBuy = ''
				)
		BEGIN
			UPDATE Deal
			SET Active = 'N'
			WHERE IdAccountGroup = 10
				AND IdAccount = 874
				AND IdListing IN (
					SELECT '452-l-' + IdListing
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
				AND Idlead = 0
				AND IdDealSide = 2
				AND CommissionBuy = 0.00
				AND CommissionList = 0.00
				AND CreatedBy IN (
					SELECT IdAppUser
					FROM Appuser
					WHERE IdRecord = '874-admin'
					)
				AND Active = 'Y'
				AND IdDealStatus = 20
				AND IdDealType = 10
				AND IdAgentBuy = ''

			INSERT INTO Deal (
				IdAccountGroup
				,IdAccount
				,IdLead
				,IdListing
				,AddressDisplay
				,ListingPrice
				,MLSId
				,ContractPrice
				,ClosingDate
				,IdDealSide
				,IdAgentBuy
				,IdAgentList
				,CommissionBuy
				,CommissionList
				,DateCreated
				,CreatedBy
				,Active
				,IdDealStatus
				,IdDealType
				,AccountHierarchy
				)
			SELECT 10
				,874
				,0
				,'452-l-' + IdListing
				,AddressDisplay
				,ListingPrice
				,MLSId
				,ContractPrice
				,ClosingDate
				,2
				,''
				,COALESCE(IdAgentList, CoIdAgentList, IdAgentSeller, '')
				,0.00
				,0.00
				,getdate()
				,(
					SELECT IdAppUser
					FROM Appuser
					WHERE Email = 'kuper-admin'
					)
				,'Y'
				,20
				,10
				,'10/10/11/2144/2190/34/874'
			FROM #TempDealImport
			WHERE IdDeal = @Min

			SET @IdDeal = SCOPE_IDENTITY()
			SET @IdAccount = (
					SELECT IdAccount
					FROM Deal
					WHERE IdDeal = @IdDeal
					)
			--SET @AgentEmail=NULL
			SET @Sales_Manager_EmailId1 = (
					SELECT DISTINCT STUFF((
								SELECT ',' + Email
								FROM AppUser
								WHERE IdAppuser IN (
										SELECT IdAppuser_Salesmanager
										FROM KuperSIR_SalesManager
										WHERE IdAccount = @IdAccount
										)
								FOR XML PATH('')
								), 1, 1, '')
					FROM AppUser A
					)
			SET @CCAddress = ISNULL(@Sales_Manager_EmailId1, '')
			SET @AgentName = (
					SELECT ISNULL(FirstName + ' ' + LastName, '')
					FROM dbo.Appuser A
					INNER JOIN Deal B ON A.IdRecord = B.IdAgentlist
					WHERE IdDeal = @IdDeal
					)
			SET @AgentEmail = (
					SELECT a.Email
					FROM dbo.Appuser A
					INNER JOIN Deal B ON A.IdRecord = B.IdAgentlist
					WHERE IdDeal = @IdDeal
					)
			SET @Address = (
					SELECT ISNULL(Address1, '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @State = (
					SELECT ISNULL(STATE, '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @City = (
					SELECT ISNULL(city, '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @Zip = (
					SELECT ISNULL(zip, '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @Concat = ISNULL(@Address + ',' + @State + ',' + @City + ',' + @Zip, '')
			SET @AddressDisplay = (
					SELECT ISNULL(Address1, '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @ContractPrice = (
					SELECT ISNULL(CONVERT(VARCHAR, CAST(ContractPrice AS MONEY)), '')
					FROM #TempDealImport
					WHERE IdDeal = @Min
					)
			SET @ListingAddress = LTRIM(RTRIM(ISNULL(@Concat + ',', '') + CONVERT(VARCHAR, CAST(@ContractPrice AS MONEY))))

			SELECT @DealStatus = B.NAME
			FROM Deal a
			INNER JOIN Configuration_DealStatuses b ON a.IdDealStatus = b.IdDealStatus
			WHERE a.IdDeal = @IdDeal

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
									<img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/kuper_horz.png" title="Kuper SIR" width="200" alt="Kuper SIR" style="width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;">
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
				+ @AgentName + ',</p>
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

			IF ISNULL(@AgentEmail, '') <> ''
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
					,@AgentEmail
					,''
					,@BCCAddress
					,@Subject + @AddressDisplay
					,@Body
					,''
					,''
					,GETDATE()
					,0
					)
		END

		SELECT @Min = MIN(IdDeal)
		FROM #TempDealImport
		WHERE IdDeal > @Min
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ImportDeal
	TO [crm]