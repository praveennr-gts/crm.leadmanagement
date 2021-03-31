
DECLARE @IdEmailTemplate INT;


IF NOT EXISTS (
		SELECT *
		FROM EmailTemplate
		WHERE IdEmailTemplateType = 20
			AND Name = 'Request for Lead Type'
		)
BEGIN
	 INSERT INTO [10.80.0.134].Crm_dev.[dbo].[EmailTemplate] (
		[IdEmailTemplateType]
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
		,[NoOfPages]
		,[SocialMediaShareImageUrl]
		)
	SELECT 	[IdEmailTemplateType]
		,[IdEmailTemplateGroup]
		,0
		,526
		,[Name]
		,[DefaultFrom]
		,[DefaultCC]
		,[DefaultBCC]
		,[Subject]
		,[Body]
		,[CreatedBy]
		,getdate()
		,[Active]
		,[PreviewImageUrl]
		,[ShouldGeneratePreviewImage]
		,[IsShared]
		,[ListingSectionList]
		,[IdEmailTemplateLinked]
		,[IdListing]
		,[useTemplateStudio]
		,Null
		,[NoOfPages]
		,[SocialMediaShareImageUrl] from EmailTemplate WHERE IdEmailTemplate=65386


	SET @IdEmailTemplate = SCOPE_IDENTITY();

	
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	VALUES (
		0
		,526
		,@IdEmailTemplate
		,40
		)
    END	

		IF NOT EXISTS (
		SELECT *
		FROM EmailTemplate
		WHERE IdEmailTemplateType = 20
			AND Name = 'Request update complete'
		)
		BEGIN
		INSERT INTO [10.80.0.134].Crm_dev.[dbo].[EmailTemplate] (
		[IdEmailTemplateType]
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
		,[NoOfPages]
		,[SocialMediaShareImageUrl]
		)
	SELECT 	[IdEmailTemplateType]
		,[IdEmailTemplateGroup]
		,0
		,526
		,[Name]
		,[DefaultFrom]
		,[DefaultCC]
		,[DefaultBCC]
		,[Subject]
		,[Body]
		,[CreatedBy]
		,getdate()
		,[Active]
		,[PreviewImageUrl]
		,[ShouldGeneratePreviewImage]
		,[IsShared]
		,[ListingSectionList]
		,[IdEmailTemplateLinked]
		,[IdListing]
		,[useTemplateStudio]
		,Null
		,[NoOfPages]
		,[SocialMediaShareImageUrl] from EmailTemplate WHERE IdEmailTemplate=65835

		SET @IdEmailTemplate = SCOPE_IDENTITY();

	
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	VALUES (
		0
		,526
		,@IdEmailTemplate
		,44
		)
    
	END

 GO