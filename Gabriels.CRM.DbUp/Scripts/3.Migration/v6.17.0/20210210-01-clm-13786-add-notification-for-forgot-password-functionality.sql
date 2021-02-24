DELETE FROM NotificationType WHERE IdNotificationType = 14 AND Description = 'Reset Your Velocity Password Notification'

IF NOT EXISTS(SELECT 1 FROM NotificationType WHERE IdNotificationType = 14)
BEGIN
	INSERT INTO NotificationType (IdNotificationType, Description)
	VALUES(14, 'Reset Your Velocity Password Notification')
END

DELETE FROM EmailTemplate WHERE IdEmailTemplateType = 200 AND Name = 'Reset Your Velocity Password Notification Template'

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
   ,'Reset Your Velocity Password Notification Template'
   ,''
   ,''
   ,'rotar_mihai@yahoo.com'
   ,'Reset your password'
   ,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;color:#707070;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;font-size:12px;">
{{#Message}}
<p>Hi {{Name}},</p>
<p>Someone recently requested a password change for your {{WebsiteDisplayName}} account. If this was you, you can set a new password here:</p>
<a href="{{{ResetPasswordUrl}}}"><input type="button" value="Reset Password" /></a>
<p>If you don''t want to change your password or didn''t request this, just ignore and delete this message.</p>
<p>To keep your account secure, please don''t forward this email to anyone.</p>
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

DELETE FROM EventTemplateAssociation WHERE IdNotificationType = 14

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
       ,14)
