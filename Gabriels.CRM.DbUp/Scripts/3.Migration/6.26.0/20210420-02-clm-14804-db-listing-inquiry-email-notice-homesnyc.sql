DECLARE @IdEmailTemplate INT;

IF NOT EXISTS (
		SELECT *
		FROM EmailTemplate
		WHERE IdEmailTemplateType = 200
			AND Name = 'Inquiry on your listing'
			AND IdAccountGroup = 618
		)
BEGIN
	INSERT INTO [dbo].[EmailTemplate] (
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
	SELECT 200
		,0
		,0
		,618
		,[Name]
		,[DefaultFrom]
		,[DefaultCC]
		,[DefaultBCC]
		,[Subject]
		,[Body]
		,[CreatedBy]
		,GETDATE()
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
	FROM [10.80.0.134].Crm_dev.dbo.[EmailTemplate]
	WHERE IdEmailtemplate = 34340

	SET @IdEmailTemplate = SCOPE_IDENTITY();

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	VALUES (
		0
		,618
		,@IdEmailTemplate
		,20
		)
END

IF NOT EXISTS (
		SELECT *
		FROM EmailTemplate
		WHERE IdEmailTemplateType = 200
			AND Name = 'Inquiry on your page'
			AND IdAccountGroup = 618
		)
BEGIN
	INSERT INTO [EmailTemplate] (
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
	SELECT 200
	     ,0
		,0
		,618
		,[Name]
		,[DefaultFrom]
		,[DefaultCC]
		,[DefaultBCC]
		,[Subject]
		,[Body]
		,[CreatedBy]
		,GETDATE()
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
	FROM [10.80.0.134].Crm_dev.dbo.[EmailTemplate]
	WHERE IdEmailtemplate = 34341

	SET @IdEmailTemplate = SCOPE_IDENTITY();

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	VALUES (
		0
		,618
		,@IdEmailTemplate
		,26
		)
END
GO

