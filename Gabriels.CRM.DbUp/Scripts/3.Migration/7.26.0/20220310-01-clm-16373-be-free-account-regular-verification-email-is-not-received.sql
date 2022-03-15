DELETE FROM NotificationType WHERE IdNotificationType = 31 AND Description = 'New Email Confirmation Notification'

IF NOT EXISTS(SELECT 1 FROM NotificationType WHERE IdNotificationType = 31)
BEGIN
	INSERT INTO NotificationType (IdNotificationType, Description)
	VALUES(31, 'New Email Confirmation Notification')
END

DELETE FROM EmailTemplate WHERE IdEmailTemplateType = 200 AND Name = 'New Email Confirmation Notification Template'

INSERT INTO [dbo].[EmailTemplate]
   ([IdEmailTemplateType]
   ,[IdEmailTemplateGroup]
   ,[IdAccount]
   ,[IdAccountGroup]
   ,[Name]
   ,[DefaultFrom]
   ,[DefaultCC]
   ,[DefaultBCC]
   ,[Subject]
   ,[Body]
   ,[CreatedBy]
   ,[DateModified]
   ,[Active]
   ,[PreviewImageUrl]
   ,[ShouldGeneratePreviewImage]
   ,[IsShared]
   ,[ListingSectionList]
   ,[IdEmailTemplateLinked]
   ,[IdListing]
   ,[useTemplateStudio]
   ,[IdAppuser]
   ,[NoOfPages])
VALUES
   (200
   ,0
   ,0
   ,0
   ,'New Email Confirmation Notification Template'
   ,''
   ,''
   ,''
   ,'Confirm new email'
   ,'<style type="text/css">@import url(''https://fonts.googleapis.com/css?family=Open+Sans|Montserrat''); @media only screen and (max-device-width:767px), only screen and (max-width:767px) {  .main-container, .content-wrapper{    width: 100% !important;  }  .column-wrapper {   display: block !important;   font-weight: normal;   padding: 0 0 10px 0 !important;   width: 100% !important;  }  .container {   padding:20px 0px 0px 0px !important;  }  .image-section {   text-align: center;  }  .image-section img {   max-height: none !important;   max-width: none !important;   width: 100% !important;   height: auto !important;  }  .address {   width:100% !important;  }  .address1 {   font-size: 14px !important;   line-height: 18px !important;   height: 36px !important;  }  .footer {   width:100% !important;  }  .footer-padding {   padding:0px !important;  }   } </style>
<table align="center" bgcolor="#333333" border="0" cellpadding="0" cellspacing="0" style="padding:0; margin:0; min-height:100%;" width="100%">
	<tbody>
		<tr>
			<td align="center" valign="top" width="100%">
				<table align="center" bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" class="main-container" style="max-width: 600px; margin: 0 auto;" width="600">
					<tbody>
						<tr>
							<td style="background-color:#FFFFFF;" valign="top" width="50">
								<table border="0" cellpadding="0" cellspacing="0" width="100%">
									<tbody>
										<tr>
											<td style="background-color:#FFFFFF;" valign="top"></td>
										</tr>
									</tbody>
								</table>
							</td>
							<td align="left" class="container" style="padding-bottom:30px;" valign="top" width="500">
								<table align="left" border="0" cellpadding="0" cellspacing="0" class="content-wrapper" width="100%">
									<tbody>
										<tr>
											<td align="left" valign="top">
												<img alt="logo" src="https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/dark/CityHomes.png" width="250" />
											</td>
										</tr>
									</tbody>
								</table>
							</td>
							<td style="background-color:#FFFFFF;" valign="top" width="50">
								<table border="0" cellpadding="0" cellspacing="0" width="100%">
									<tbody>
										<tr>
											<td style="background-color:#FFFFFF;" valign="top"></td>
										</tr>
									</tbody>
								</table>
							</td>
						</tr>
						<tr>
							<td style="background-color:#EEF2F8;" valign="top" width="50">
								<table border="0" cellpadding="0" cellspacing="0" style="background-color:#EEF2F8;" width="100%">
									<tbody>
										<tr>
											<td height="110" style="background-color:#FFFFFF;" valign="top"></td>
										</tr>
										<tr>
											<td height="120" style="background-color:#EEF2F8;" valign="top">
												<table border="0" cellpadding="0" cellspacing="0" style="background-color:#EEF2F8;" width="100%">
													<tbody>
														<tr>
															<td style="background-color:#EEF2F8;" valign="top"></td>
														</tr>
													</tbody>
												</table>
											</td>
										</tr>
									</tbody>
								</table>
							</td>
							<td align="center" style="background-color:#EEF2F8;" valign="top" width="500">
								<table border="0" cellpadding="0" cellspacing="0" width="100%">
									<tbody>
										<tr>
											<td align="left" class="container" style="background-color:#FFFFFF;" valign="top" width="100%">
												<table align="left" cellpadding="0" cellspacing="0" class="content-wrapper" style="border: 1px solid #EEEEEE" width="100%">
													<tbody>
														<tr>
															<td style="font-family: ''Montserrat'',Helvetica,sans-serif; color: #6E7073;padding: 20px 0 20px 20px; font-weight:600; font-size:13px;" valign="top">Dear {{name}}:</td>
														</tr>
														<tr>
															<td style="font-family: ''Montserrat'',Helvetica,sans-serif; color: #6E7073;padding: 0 20px 30px 20px;font-weight:600;font-size:13px;" valign="top">Your primary email has been changed to {{primaryEmail}}. Please verify your email to update your username as well.</td>
														</tr>
														<tr>
															<td align="center" valign="top">
																<table border="0" cellpadding="0" cellspacing="0" style="background-color: #000C58;" width="150">
																	<tbody>
																		<tr>
																			<td style="color: #FFFFFF; font-size: 13px; font-family: ''Montserrat'',Helvetica,sans-serif; padding:10px; text-align:center; font-weight:bold;" valign="top">
																				<a href="{{{emailConfirmationUrl}}}" rel="nofollow" style="text-decoration:none; color: #FFFFFF;" target="_blank">VERIFY NOW</a>
																			</td>
																		</tr>
																	</tbody>
																</table>
															</td>
														</tr>
														<tr>
															<td style="font-family: ''Montserrat'',Helvetica,sans-serif; color: #6E7073;padding: 30px 20px 30px 20px;font-weight:600;font-size:13px;word-break:break-word; max-width:460px;" valign="top">Or paste this link into your browser: 
																<a href="{{{emailConfirmationUrl}}}" rel="nofollow" style="color: #000C58; text-decoration:none;word-break:break-word;" target="_blank">{{{emailConfirmationUrl}}}</a>
															</td>
														</tr>
														<tr>
															<td style="font-family: ''Montserrat'',Helvetica,sans-serif; color: #6E7073;padding: 0 20px 30px 20px;font-weight:600;font-size:13px;" valign="top">After clicking the Verify Now button, you will need to use the new email as username, when trying to log in. The password remains the same.</td>
														</tr>
														<tr>
															<td style="font-family: ''Montserrat'',Helvetica,sans-serif; color: #6E7073;padding: 0 20px 30px 20px;font-weight:600;font-size:13px;" valign="top">Thank you.</td>
														</tr>
													</tbody>
												</table>
											</td>
										</tr>
									</tbody>
								</table>
							</td>
							<td style="background-color:#EEF2F8;" valign="top" width="50">
								<table border="0" cellpadding="0" cellspacing="0" style="background-color:#EEF2F8;" width="100%">
									<tbody>
										<tr>
											<td height="110" style="background-color:#FFFFFF;" valign="top"></td>
										</tr>
										<tr>
											<td height="110" style="background-color:#EEF2F8;" valign="top">
												<table border="0" cellpadding="0" cellspacing="0" style="background-color:#EEF2F8;" width="100%">
													<tbody>
														<tr>
															<td style="background-color:#EEF2F8;" valign="top"></td>
														</tr>
													</tbody>
												</table>
											</td>
										</tr>
									</tbody>
								</table>
							</td>
						</tr>
						<tr>
							<td style="background-color:#EEF2F8;" valign="top">
								<table border="0" cellpadding="0" cellspacing="0" style="background-color:#EEF2F8;" width="100%">
									<tbody>
										<tr>
											<td height="50" style="background-color:#EEF2F8;" valign="top" width="50"></td>
										</tr>
									</tbody>
								</table>
							</td>
							<td style="background-color:#EEF2F8;" valign="top">
								<table border="0" cellpadding="0" cellspacing="0" width="100%">
									<tbody>
										<tr>
											<td height="50" style="background-color:#EEF2F8;" valign="top" width="500"></td>
										</tr>
									</tbody>
								</table>
							</td>
							<td style="background-color:#EEF2F8;" valign="top">
								<table border="0" cellpadding="0" cellspacing="0" width="100%">
									<tbody>
										<tr>
											<td height="50" style="background-color:#EEF2F8;" valign="top" width="50"></td>
										</tr>
									</tbody>
								</table>
							</td>
						</tr>
					</tbody>
				</table>
			</td>
		</tr>
	</tbody>
</table>'
   ,''
   ,GETDATE()
   ,'Y'
   ,''
   ,'N'
   ,1
   ,'Listings'
   ,NULL
   ,NULL
   ,'N'
   ,NULL
   ,NULL)
DECLARE @IdEmailTemplate INT;
SET @IdEmailTemplate = SCOPE_IDENTITY() 

DELETE FROM EventTemplateAssociation WHERE IdNotificationType = 31

INSERT INTO [dbo].[EventTemplateAssociation]
       ([IdAccount]
       ,[IdAccountGroup]
       ,[IdEventType]
       ,[IdEmailTemplate]
       ,[IdNotificationType])
VALUES
       (0
       ,0
       ,NULL
       ,@IDEMAILTEMPLATE
       ,31)
