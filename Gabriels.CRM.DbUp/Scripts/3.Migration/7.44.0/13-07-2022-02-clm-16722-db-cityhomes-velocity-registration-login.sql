IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Thank You Again - 24 Hours Post Initial'
		)
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 57
		,'Thank You Again - 24 Hours Post Initial'


GO



IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Logging Into Velocity - 48 Hours Post Initial Registration'
		)
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 58
		,'Logging Into Velocity - 48 Hours Post Initial Registration'

GO


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Thank You Again - 24 Hours Post Initial'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)  AND DB_NAME()='CRM'
BEGIN
	INSERT INTO EmailTemplate (
		IdEmailTemplateType
		,IdEmailTemplateGroup
		,IdAccount
		,IdAccountGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,CreatedBy
		,DateModified
		,Active
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppuser
		,NoOfPages
		,AdditionalData
		,AccountHierarchy
		,SocialMediaShareImageUrl
		,SourceTemplateId
		,PublicAccessToken
		)
	SELECT IdEmailTemplateType
		,IdEmailTemplateGroup
		,IdAccount
		,IdAccountGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,CreatedBy
		,GETDATE()
		,Active
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppuser
		,NoOfPages
		,AdditionalData
		,AccountHierarchy
		,SocialMediaShareImageUrl
		,SourceTemplateId
		,PublicAccessToken
	FROM [172.20.4.25].CRM_Dev.dbo.EmailTemplate
	WHERE Name = 'Thank You Again - 24 Hours Post Initial'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END


GO


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Logging Into Velocity - 48 Hours Post Initial Registration'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)  AND DB_NAME()='CRM'
BEGIN
	INSERT INTO EmailTemplate (
		IdEmailTemplateType
		,IdEmailTemplateGroup
		,IdAccount
		,IdAccountGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,CreatedBy
		,DateModified
		,Active
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppuser
		,NoOfPages
		,AdditionalData
		,AccountHierarchy
		,SocialMediaShareImageUrl
		,SourceTemplateId
		,PublicAccessToken
		)
	SELECT IdEmailTemplateType
		,IdEmailTemplateGroup
		,IdAccount
		,IdAccountGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,CreatedBy
		,GETDATE()
		,Active
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppuser
		,NoOfPages
		,AdditionalData
		,AccountHierarchy
		,SocialMediaShareImageUrl
		,SourceTemplateId
		,PublicAccessToken
	FROM [172.20.4.25].CRM_Dev.dbo.EmailTemplate
	WHERE Name = 'Logging Into Velocity - 48 Hours Post Initial Registration'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdNotificationType = 57
			AND IdAccountGroup = 680
			AND IdEmailTemplate IN (
				SELECT IdEmailTemplate
				FROM EmailTemplate
				WHERE Name = 'Thank You Again - 24 Hours Post Initial'
				AND  IdAccountGroup = 680
				AND Active ='Y'
				)
		)
BEGIN
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,680
		,IdEmailTemplate
		,57
	FROM EmailTemplate
	WHERE Name = 'Thank You Again - 24 Hours Post Initial'
	AND  IdAccountGroup = 680
				AND Active ='Y'
END

GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdNotificationType = 58
			AND IdAccountGroup = 680
			AND IdEmailTemplate IN (
				SELECT IdEmailTemplate
				FROM EmailTemplate
				WHERE Name = 'Logging Into Velocity - 48 Hours Post Initial Registration'
				AND  IdAccountGroup = 680
				AND Active ='Y'
				)
		)
BEGIN
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,680
		,IdEmailTemplate
		,58
	FROM EmailTemplate
	WHERE Name = 'Logging Into Velocity - 48 Hours Post Initial Registration'
	AND  IdAccountGroup = 680
				AND Active ='Y'
END