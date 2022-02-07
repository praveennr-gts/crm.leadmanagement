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
   ,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;color:#707070;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;font-size:12px;">
{{#Message}}
<p>Hi {{Name}},</p>
<p>Your primary email has been changed.</p>
<a href="{{{dataLinkNotCompletedUrl}}}"><input type="button" value="Click here" /></a>
<p>to confirm it and update your username with the same email as well. After clicking this button, you will need to use the new email as username, when trying to log in. The password remains the same. Thank you.</p>
{{/Message}}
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
