DELETE FROM NotificationType WHERE IdNotificationType = 52 AND Description = 'Post Purchase Welcome Email - Velocity CRM Notification'

IF NOT EXISTS(SELECT 1 FROM NotificationType WHERE IdNotificationType = 52)
BEGIN
	INSERT INTO NotificationType (IdNotificationType, Description)
	VALUES(52, 'Post Purchase Welcome Email - Velocity CRM Notification')
END

DELETE FROM EmailTemplate WHERE IdEmailTemplateType = 200 AND Name = 'Post Purchase Welcome Email - Velocity CRM Notification'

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
   ,'Post Purchase Welcome Email - Velocity CRM Notification'
   ,''
   ,''
   ,''
   ,'Welcome to {{velocity}}!'
   ,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;color:#707070;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;font-size:12px;">
<p>Dear {{name}}:</p>

<p>Let me be the first to welcome you as a partner of CityHomes and congratulations on the purchase of [your Velocity CRM/ the Free Account].</p>

<p>As a reminder, on CityHomes not only are all listings posted for free but agents receive all inquiries on their listings.</p>

<p>We are here to assist with any questions you may have or updates you may require for both your new agent website or agent information (i.e. Contact Information, Bio, etc.) so please don’t hesitate to reach out to us at agentexposure@cityhomes.com .</p>

<p>Happy to have you on board!</p>
</div>'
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

DELETE FROM EventTemplateAssociation WHERE IdNotificationType = 52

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
       ,52)
