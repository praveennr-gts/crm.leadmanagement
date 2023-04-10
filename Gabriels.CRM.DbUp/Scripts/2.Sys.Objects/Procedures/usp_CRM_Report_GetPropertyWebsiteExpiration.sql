SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_Report_GetPropertyWebsiteExpiration]

AS

 BEGIN
	DECLARE @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertRecipients'), 'crm_db_team@gabriels.net')
		,@CCAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com'
		,@Subject VARCHAR(200) = '[' + DB_NAME() + '] Weekly Report - Property Website Expiration'
		,@Body NVARCHAR(MAX) = ''
		,@WebsiteExpireCount INT
		,@ReportDate DATETIME = GETDATE() - 1

	SELECT @WebsiteExpireCount = COUNT(IdPropertyWebsite)
	FROM dbo.Listing_PropertyWebsite WITH (NOLOCK)
	WHERE DATEDIFF(dd, getdate(), DateExpired) <= 30
		AND DATEDIFF(dd, getdate(), DateExpired) >= 0
		AND ProcessStatus = 1

	IF @WebsiteExpireCount >= 1
	BEGIN
		CREATE TABLE #PropertyWebsiteExpiration (
			DateCreated DATETIME
			,Client INT
			,IdListing VARCHAR(50)
			,Websiteurl VARCHAR(500)
			,ExpirationDate DATETIME
			,ExpiresIn VARCHAR(50)
			,[Status] VARCHAR(20)
			)

		INSERT INTO #PropertyWebsiteExpiration (
			DateCreated
			,Client
			,IdListing
			,Websiteurl
			,ExpirationDate
			,ExpiresIn
			,[Status]
			)
		SELECT DateCreated = CONVERT(CHAR(10), DateCreated, 126)
			,Client = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
			,IdListing = a.IdListing
			,Websiteurl = ISNULL(DedicatedDomain, Websiteurl)
			,ExpirationDate = DateExpired
			,ExpiresIn = CAST(DATEDIFF(dd, getdate(), DateExpired) AS VARCHAR(50)) + ' Days'
			,[Status] = CASE 
				WHEN (REPLACE(a.IdListing, '-offline', '') = b.IdListing_Web)
					THEN 'Active'
				ELSE 'Inactive'
				END
		FROM dbo.Listing_PropertyWebsite a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdListing = b.idlisting_web
		WHERE DATEDIFF(dd, getdate(), DateExpired) <= 30
			AND DATEDIFF(dd, getdate(), DateExpired) >= 0
			AND ProcessStatus = 1

		--- Generate Message Body  
		SET @Body = 
			'<body style="min-height: 1000px;background-color: #ebebeb;">  
			<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">  
			<tr>  
			<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;"><table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">  
			<tr>  
			<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;"><table style="border-collapse: collapse;">  
			<tr>  
			<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;"><a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;"><img src="https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/dark/Xcelerate.png" width="200" height="48" alt="Xcelerate CRM" style="height: 48px;width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;"></a></td>  
			</tr>  
			</table></td>  
			</tr>  
			<tr>  
			<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;"><p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Dear Team,</p>  
			<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Below is a list of property websites that will expire in the next 30 days.</p>  
			</tr>  
			<tr>  
			<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;"><table style="border-collapse: collapse;background-color: #ffffff;">  
			<tr>  
			<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Date Created</th>  
			<th style="font-family: Arial, Helvetica, sans-serif;text-align: left;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Listing Details</th>  
			<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-top: 6px;padding-bottom: 6px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">Expiration Date</th>  
			<th style="font-family: Arial, Helvetica, sans-serif;text-align: right;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Expires In</th>  
						  </tr> '

		SELECT @Body = @Body + '<tr' + CASE 
				WHEN (
						DATEDIFF(dd, getdate(), a.ExpirationDate) <= 15
						AND a.STATUS = 'Active'
						)
					THEN ' bgcolor ="#FFFF99">'
				ELSE ' bgcolor ="white">'
				END + '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;vertical-align: top;">' + CONVERT(CHAR(10), a.DateCreated, 126) + '</td>' + '<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;vertical-align: top;font-size: 14px;line-height: 19px;color: #54565c;">' + ISNULL(a.IdListing, 'N/A') + '&nbsp;
               <span>(' + a.STATUS + ')</span><br/>   
               <a href="' + ISNULL(a.Websiteurl, '') + '" target="_blank" style="font-size:0.8em;">' + ISNULL(a.Websiteurl, '') + '</a></td>' + '<td style="padding-bottom: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 14px;line-height: 19px;color: #54565c;vertical-align: top;">' + CONVERT(CHAR(10), a.ExpirationDate, 126) + '</td>' + 
			'<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: right;vertical-align: top;width: 64px;font-size: 14px;line-height: 19px;color: #54565c;">' + ISNULL(a.ExpiresIn, '') + '</td>' + '</tr>'
		FROM #PropertyWebsiteExpiration a
		JOIN vw_Admin_Website b WITH (NOLOCK) ON b.IdWebsite = a.client
		LEFT JOIN RecordLookup c WITH (NOLOCK) ON a.IdListing = c.IdRecord
		ORDER BY a.ExpirationDate

		SET @Body = @Body + '               
            </table></td>  
            </tr>    
            <tr>  
          <td style="padding-top: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 21px;width: 544px;color: #b2b2b2;">© 2016 Xcelerate CRM. All Rights Reserved. <br>  
            <a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">9 East 40th St, New York, NY 10017</span></a></td>  
          </tr>  
          </table>  
		  </tr>  
		  </table>  
			</body>'

		INSERT INTO crm.dbo.Queue_Email (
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
			,''
			,@Subject
			,@Body
			,''
			,''
			,GETDATE()
			,100
			)

		CREATE TABLE #ClientPropertyWebsite (
			IdNo INT IDENTITY(1, 1)
			,IdWebsite INT
			)

		INSERT INTO #ClientPropertyWebsite (IdWebsite)
		SELECT DISTINCT Client
		FROM #PropertyWebsiteExpiration
		WHERE Client IN (
				561
				,274
				,452
				,536
				,479
				)

		DECLARE @MinId INT
			,@MaxId INT
			,@ClientIdWebsite INT

		SELECT @MinId = Min(IdNo)
			,@MaxId = Max(IdNo)
		FROM #ClientPropertyWebsite

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @WebsiteExpireCount = COUNT(*)
			FROM #PropertyWebsiteExpiration
			WHERE Client = (
					SELECT IdWebsite
					FROM #ClientPropertyWebsite
					WHERE IdNo = @MinId
					)
           SELECT @ClientIdWebsite = IdWebsite 
		   FROM #ClientPropertyWebsite
		   WHERE IdNo = @MinId

			SET @Body = 
				'<body style="min-height: 1000px;background-color: #ebebeb;">  
				<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">  
				<tr>  
				<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;"><table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">  
				<tr>  
				<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;"><table style="border-collapse: collapse;">  
				<tr>  
				<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;"><a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;"><img src="https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/dark/Xcelerate.png" width="200" height="48" alt="Xcelerate CRM" style="height: 48px;width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;"></a></td>  
				</tr>  
				</table></td>  
				</tr>  
				<tr>  
				<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;"><p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Dear Admin,</p>  
				<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Below is a list of property websites that will expire in the next 30 days.</p>  
				</tr>  
				<tr>  
				<td style="border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;"><table style="border-collapse: collapse;background-color: #ffffff;">  
				<tr>  
				<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-left: 16px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Date Created</th>  
				<th style="font-family: Arial, Helvetica, sans-serif;text-align: left;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Listing Details</th>  
				<th style="font-family: Arial, Helvetica, sans-serif;text-align: center;padding-top: 6px;padding-bottom: 6px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;vertical-align: top;">Expiration Date</th>  
				 <th style="font-family: Arial, Helvetica, sans-serif;text-align: right;vertical-align: top;width: 64px;padding-top: 6px;padding-bottom: 6px;padding-right: 16px;font-size: 12px;line-height: 16px;font-weight: bold;text-transform: uppercase;border-bottom: 1px solid #ebebeb;color: #a1a2a5;background-color: #ffffff;">Expires In</th>  
				 </tr>  
				'

			SELECT @Body = @Body + '<tr' + CASE 
					WHEN (
							DATEDIFF(dd, getdate(), a.ExpirationDate) <= 15
							AND a.STATUS = 'Active'
							)
						THEN 'bgcolor ="#FFFF99">'
					ELSE 'bgcolor ="white">'
					END + '<td style="padding-bottom: 14px;padding-right: 8px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 18px;color: #a1a2a5;vertical-align: top;">' + CONVERT(CHAR(10), a.DateCreated, 126) + '</td>' + '<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;vertical-align: top;font-size: 14px;line-height: 19px;color: #54565c;">' + ISNULL(a.IdListing, 'N/A') + '&nbsp;
                    <span>(' + a.STATUS + ')</span><br/>   
                    <a href="' + ISNULL(a.Websiteurl, '') + '" target="_blank" style="font-size:0.8em;">' + ISNULL(a.Websiteurl, '') + '</a></td>' + '<td style="padding-bottom: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 14px;line-height: 19px;color: #54565c;vertical-align: top;">' + CONVERT(CHAR(10), a.ExpirationDate, 126) + '</td>' + 
				    '<td style="padding-bottom: 14px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: right;vertical-align: top;width: 64px;font-size: 14px;line-height: 19px;color: #54565c;">' + ISNULL(a.ExpiresIn, '') + '</td>' + '</tr>'
			FROM #PropertyWebsiteExpiration a
			JOIN vw_Admin_Website b WITH (NOLOCK) ON b.IdWebsite = a.client
			LEFT JOIN RecordLookup c WITH (NOLOCK) ON a.IdListing = c.IdRecord
			WHERE a.client = (
					SELECT IdWebsite
					FROM #ClientPropertyWebsite
					WHERE IdNo = @MinId
					)
			ORDER BY a.ExpirationDate

			SET @Body = @Body + '               
					</table></td>  
				    </tr>  
			    	<tr>  
				  <td style="padding-top: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 21px;width: 544px;color: #b2b2b2;">© 2016 Xcelerate CRM. All Rights Reserved. <br>  
				  <a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">9 East 40th St, New York, NY 10017</span></a></td>  
				  </tr>  
			      </table>  
		          </tr>  
				  </table>  
				  </body>'
            
			IF @ClientIdWebsite = 561
			BEGIN
				SELECT @Body = REPLACE(@Body, 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/dark/Xcelerate.png', TemplateLogo)
				FROM Configuration_ClientLogoPropertyWebsiteExpiration
				WHERE IdWebsite = @ClientIdWebsite
			END
			
			SET @ToAddress = CASE 
					WHEN 561 = (
							SELECT IdWebsite
							FROM #ClientPropertyWebsite
							WHERE IdNo = @MinId
							)
						THEN 'a.tamaras@ggsir.com,m.sheppard@ggsir.com,w.koon@ggsir.com'						
					WHEN 274 = (
							SELECT IdWebsite
							FROM #ClientPropertyWebsite
							WHERE IdNo = @MinId
							)
						THEN 'candrews@klsir.com,lnovella@klsir.com'
					WHEN 452 = (
							SELECT IdWebsite
							FROM #ClientPropertyWebsite
							WHERE IdNo = @MinId
							)
						THEN 'caroline.timmins@kupersir.com'
					WHEN 536 = (
							SELECT IdWebsite
							FROM #ClientPropertyWebsite
							WHERE IdNo = @MinId
							)
						THEN 'sonja.salinas@johndaugherty.com'
					WHEN 479 = (
							SELECT IdWebsite
							FROM #ClientPropertyWebsite
							WHERE IdNo = @MinId
							)
						THEN 'listings@listsir.com'
					ELSE (
							SELECT NotificationEmail
							FROM Configuration_Feature a WITH (NOLOCK)
							INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
								AND a.IdAccount = b.IdAccount
							WHERE b.IdWebsite = (
									SELECT IdWebsite
									FROM #ClientPropertyWebsite
									WHERE IdNo = @MinId
									)
							)
					END

			INSERT INTO crm.dbo.Queue_Email (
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
				,'crm_db_team@gabriels.net'
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				,100
				)

			SET @MinId = @MinId + 1
		END
	END
	ELSE
	BEGIN
		SET @Body = 
			'<body style="min-height: 1000px;background-color: #ebebeb;">  
			<table id="emailBody" width="100%" style="height: 100%;width: 100%;min-height: 1000px;background-color: #ebebeb;">  
			<tr>  
			<td align="center" valign="top"  style="padding-top: 32px;padding-bottom: 32px;padding-left: 16px;padding-right: 16px;font-family: Arial, Helvetica, sans-serif;min-height: 1000px;background-color: #ebebeb;"><table width="544" style="margin-left: auto;margin-right: auto;width: 544px;">  
			<tr>  
			<td style="padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;width: 512px;background-color: #235daa;"><table style="border-collapse: collapse;">  
			<tr>  
			<td style="font-family: Arial, Helvetica, sans-serif;height: 48px;text-align: left;font-weight: bold;color: #ffffff;"><a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #ffffff;height: 48px;text-align: left;font-size: 18px;font-weight: bold;"><img src="https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/dark/Xcelerate.png" width="200" height="48" alt="Xcelerate CRM" style="height: 48px;width: 200px;;-ms-interpolation-mode: bicubic;display: block;vertical-align: top;"></a></td>  
			</tr>  
			</table></td>  
			</tr>  
			<tr>  
			<td style="padding-top: 16px;padding-bottom: 16px;padding-left: 16px;padding-right: 16px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: left;width: 512px;color: #54565c;background-color: #ffffff;"><p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">Dear Admin,</p>  
			<p style="margin-bottom: 24px;font-family: Arial, Helvetica, sans-serif;font-size: 14px;line-height: 22px;text-align: left;">There are no property websites going to expire in the next 30 days.</p>  
			</tr>'
		SET @Body = @Body + '               
						</td>  
					</tr>  
  
					<tr>  
					  <td style="padding-top: 14px;border-collapse: collapse;font-family: Arial, Helvetica, sans-serif;text-align: center;font-size: 12px;line-height: 21px;width: 544px;color: #b2b2b2;">© 2016 Xcelerate CRM. All Rights Reserved. <br>  
						<a href="#" style="display: inline-block;font-family: Arial, Helvetica, sans-serif;color: #b2b2b2;cursor: pointer;"><span style="color: #b2b2b2;cursor: pointer;">9 East 40th St, New York, NY 10017</span></a></td>  
					</tr>  
				  </table>  
			  </tr>  
			</table>  
			</body>'

		INSERT INTO crm.dbo.Queue_Email (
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
			,''
			,@Subject
			,@Body
			,''
			,''
			,GETDATE()
			,100
			)
	END
	
			-- Add Email to Queue  
			-- IdSMTPConfig = 100, use gts.xcelerate@gmail.com for reporting purpose  
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Report_GetPropertyWebsiteExpiration
	TO [crm]