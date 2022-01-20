DELETE FROM NotificationType WHERE IdNotificationType = 30 AND Description = 'Data Link Not Completed Notification'

IF NOT EXISTS(SELECT 1 FROM NotificationType WHERE IdNotificationType = 30)
BEGIN
	INSERT INTO NotificationType (IdNotificationType, Description)
	VALUES(30, 'Data Link Not Completed Notification')
END

DELETE FROM EmailTemplate WHERE IdEmailTemplateType = 200 AND Name = 'Data Link Not Completed Notification Template'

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
   ,'Data Link Not Completed Notification Template'
   ,''
   ,''
   ,''
   ,'Data Link process not completed'
   ,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;color:#707070;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;font-size:12px;">
{{#Message}}
<p>Hi {{Name}},</p>
<p>Your data link process was not completed.</p>
<a href="{{{dataLinkNotCompletedUrl}}}"><input type="button" value="Click here" /></a>
<p>to receive a new verification email and to complete your Data Link process.</p>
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

DELETE FROM EventTemplateAssociation WHERE IdNotificationType = 30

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
       ,30)
