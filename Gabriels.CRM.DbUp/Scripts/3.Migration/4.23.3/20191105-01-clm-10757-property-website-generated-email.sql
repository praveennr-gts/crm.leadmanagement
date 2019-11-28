IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE IdAccountGroup = 526
			AND IdAccount = 537
			AND [Name] = 'Create Property Website Request'
		)
BEGIN
	INSERT INTO EmailTemplate (
		IdAccount
		,IdAccountGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IdEmailTemplateType
		,Active
		,CreatedBy
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,IdEmailTemplateGroup
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppUser
		,NoOfPages
		,AdditionalData
		)
	SELECT 537
		,526
		,Name
		,'Elliman Studio <crm@gabriels.net>'
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IdEmailTemplateType
		,Active
		,CreatedBy
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,IsShared
		,IdEmailTemplateGroup
		,ListingSectionList
		,IdEmailTemplateLinked
		,IdListing
		,useTemplateStudio
		,IdAppUser
		,NoOfPages
		,AdditionalData
	FROM EmailTemplate
	WHERE IdAccountGroup = 0
		AND IdAccount = 0
		AND [Name] = 'Create Property Website Request'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdAccountGroup = 526
			AND IdNotificationType = 8
		)
BEGIN
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,526
		,(
			SELECT IdEmailTemplate
			FROM EmailTemplate
			WHERE IdAccountGroup = 526
				AND IdAccount = 537
				AND [Name] = 'Create Property Website Request'
			)
		,8
END
GO
