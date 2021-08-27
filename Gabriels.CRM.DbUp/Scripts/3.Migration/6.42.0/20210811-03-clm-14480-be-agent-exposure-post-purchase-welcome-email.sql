DELETE FROM NotificationType WHERE IdNotificationType = 53 AND Description = 'Post Purchase Welcome Email - Property Website Notification'

IF NOT EXISTS(SELECT 1 FROM NotificationType WHERE IdNotificationType = 53)
BEGIN
	INSERT INTO NotificationType (IdNotificationType, Description)
	VALUES(53, 'Post Purchase Welcome Email - Property Website Notification')
END

DELETE FROM EmailTemplate WHERE IdEmailTemplateType = 200 AND Name = 'Post Purchase Welcome Email - Property Website Notification'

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
   ,'Post Purchase Welcome Email - Property Website Notification'
   ,''
   ,''
   ,''
   ,'Welcome to Velocity!'
   ,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;color:#707070;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;font-size:12px;">
<p>Dear {{AgentName}}:</p>

<p>Congratulations on purchasing your first Property Website. Here is the link to your website: <a href="{[{propertyWebsiteLink]}}"><input type="button" value="[Link]" /></p>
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

DELETE FROM EventTemplateAssociation WHERE IdNotificationType = 53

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
       ,53)
