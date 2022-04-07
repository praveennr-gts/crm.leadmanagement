IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME IN ('SqFeetInterior')
		)
BEGIN
	ALTER TABLE LeadRecordAssociation ADD SqFeetInterior INT
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME IN ('SqFootAvgCost')
		)
BEGIN
	ALTER TABLE LeadRecordAssociation ADD SqFootAvgCost MONEY
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE Description = 'AgentProfileUpdated'
			AND IdNotificationType = 55
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		)
	SELECT 55
		,'AgentProfileUpdated'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE Name = 'Agent Profile Updated'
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
	WHERE Name = 'Agent Profile Updated'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdNotificationType = 55
			AND IdAccountGroup = 680
			AND IdEmailTemplate IN (
				SELECT IdEmailTemplate
				FROM EmailTemplate
				WHERE Name = 'Agent Profile Updated'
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
		,55
	FROM EmailTemplate
	WHERE Name = 'Agent Profile Updated'
	AND  IdAccountGroup = 680
				AND Active ='Y'
END