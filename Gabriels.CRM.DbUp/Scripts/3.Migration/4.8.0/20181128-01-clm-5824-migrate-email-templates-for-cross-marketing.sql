IF NOT EXISTS (
		SELECT 1
		FROM TemplatesTags
		WHERE Name = 'Cross Marketing'
		)
	INSERT INTO TemplatesTags (
		IdTemplateTag
		,Name
		)
	SELECT 1
		,'Cross Marketing'
GO

DECLARE @IdTemplateTag INT;
SET @IdTemplateTag = (SELECT IdTemplateTag FROM TemplatesTags WHERE Name = 'Cross Marketing')

DECLARE @IdTemplate INT;

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\200' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\200'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\200')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\201' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\201'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\201')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\202' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\202'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\202')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\203' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\203'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\203')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\204' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\204'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\204')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\205' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\205'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\205')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\208' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\208'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\208')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\210' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\210'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\210')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\211' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\211'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\211')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\212' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\212'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\212')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\213' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\213'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\213')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\214' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\214'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\214')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\215' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\215'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\215')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\216' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\216'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\216')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\217' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\217'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\217')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\218' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\218'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\218')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\219' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\219'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\219')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\220' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\220'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\220')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\221' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\221'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\221')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\222' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\222'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\222')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\223' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\223'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\223')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\224' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\224'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\224')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\225' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\225'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\225')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\226' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\226'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\226')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\227' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\227'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\227')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\228' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\228'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\228')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\229' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\229'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\229')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\230' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\230'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\230')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\231' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\231'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\231')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\232' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\232'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\232')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\233' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\233'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\233')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\234' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\234'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\234')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\235' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\235'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\235')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\236' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\236'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\236')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\237' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\237'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\237')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\238' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\238'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\238')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\239' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\239'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\239')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\240' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\240'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\240')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\241' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\241'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\241')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\242' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\242'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\242')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\243' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\243'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\243')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\244' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\244'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\244')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\245' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\245'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\245')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\246' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\246'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\246')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\247' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\247'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\247')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\248' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\248'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\248')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\249' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\249'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\249')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\250' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\250'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\250')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\251' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\251'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\251')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\252' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\252'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\252')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\253' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\253'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\253')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\254' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\254'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\254')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\255' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\255'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\255')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\256' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\256'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\256')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\257' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\257'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\257')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\258' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\258'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\258')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\259' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\259'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\259')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\260' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\260'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\260')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\261' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\261'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\261')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\262' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\262'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\262')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\263' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\263'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\263')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\264' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\264'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\264')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\265' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\265'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\265')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\266' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\266'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\266')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\267' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\267'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\267')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\268' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\268'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\268')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\269' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\269'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\269')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\270' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\270'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\270')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\271' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\271'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\271')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\272' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\272'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\272')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\273' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\273'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\273')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\274' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\274'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\274')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\275' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\275'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\275')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\276' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\276'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\276')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\277' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\277'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\277')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\278' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\278'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\278')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\279' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\279'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\279')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\280' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\280'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\280')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\281' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\281'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\281')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\282' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\282'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\282')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\283' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\283'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\283')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\284' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\284'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\284')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\285' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\285'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\285')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\295' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\295'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\295')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\296' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\296'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\296')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\297' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\297'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\297')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\298' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\298'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\298')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\299' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\299'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\299')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\300' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\300'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\300')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\301' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\301'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\301')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

IF NOT EXISTS (SELECT 1 FROM Templates WHERE TemplatePath = '10_email-listing\templates\302' )
BEGIN
	INSERT INTO [dbo].[Templates]
			   ([IdWebsite]
			   ,[Name]
			   ,[TemplatePath]
			   ,[Content]
			   ,[PreviewImageUrl]
			   ,[ShouldGeneratePreviewImage]
			   ,[DateCreated]
			   ,[DateUpdated]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[ForPrint]
			   ,[ForEmail]
			   ,[IsPredefined])
		 VALUES
			   (0
			   ,null
			   ,'10_email-listing\templates\302'
			   ,null
			   ,null
			   ,null
			   ,GETDATE()
			   ,GETDATE()
			   ,null
			   ,null
			   ,0
			   ,1
			   ,1
			   )

END

SET @IdTemplate = (SELECT IdTemplate FROM Templates WHERE TemplatePath = '10_email-listing\templates\302')
IF NOT EXISTS (SELECT 1 FROM Templates_TemplateTags WHERE IdTemplate = @IdTemplate )
BEGIN
	INSERT INTO [dbo].[Templates_TemplateTags]
			   ([IdTemplate]
			   ,[IdTemplateTag])
		VALUES
				(@IdTemplate
				,@IdTemplateTag)
END

