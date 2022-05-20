
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'congratulations on the purchase of your Agent Website'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'congratulations on the purchase of your Agent Website'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 34793
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 35540
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name ='Contact count limit'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Contact count limit'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 34690
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Matching buyer for a listing'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Matching buyer for a listing'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36102
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Contact Upload completion'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Contact Upload completion'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36101
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Download Contacts'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Download Contacts'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36100
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Your Follow Up List Daily'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Your Follow Up List Daily'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36103
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Your Follow Up List Weekly'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Your Follow Up List Weekly'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36104
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Your Follow Up List Monthly'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Your Follow Up List Monthly'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36105
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Velocity CRM Welcome'
			AND IdAccountGroup = 680
			AND Active = 'Y'
		)
	AND DB_NAME() = 'CRM'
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
	WHERE Name = 'Velocity CRM Welcome'
		AND IdAccountGroup = 680
		AND Active = 'Y'
		AND IdEmailTemplate = 36099
END