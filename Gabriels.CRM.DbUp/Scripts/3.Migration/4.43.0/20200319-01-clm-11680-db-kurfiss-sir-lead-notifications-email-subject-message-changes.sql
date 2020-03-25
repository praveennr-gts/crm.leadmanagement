DECLARE @IdAppUser INT = NULL

SELECT @IdAppUser = IdAppUser
FROM AppUser
WHERE IdAccountGroup = 10
	AND IdAccount = 749
	AND Email LIKE '%admin%'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTEmplate
		WHERE IdAccountGroup = 10
			AND IdAccount = 749
			AND IdEmailTemplateType = 40
		)
	INSERT INTO EmailTEmplate (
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
		,AccountHierarchy
		)
	SELECT 749
		,10
		,'Lead Routing Notification'
		,'Kurfiss SIR Lead System <no-reply@kurfiss.com>'
		,''
		,''
		,'New Lead Confirmation Required'
		,Body
		,GETDATE()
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
		,@IdAppUser
		,NoOfPages
		,AdditionalData
		,'10/10/11/2144/2190/73/749'
	FROM dbo.EmailTemplate WITH (NOLOCK)
	WHERE IdEmailTemplateType = 40
		AND Active = 'Y'
		AND IdAccountGroup = 0
		AND IdAccount = 0

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTEmplate
		WHERE IdAccountGroup = 10
			AND IdAccount = 749
			AND IdEmailTemplateType = 200
			AND [Name] = 'Lead Acknowledged & Accepted'
		)
	INSERT INTO EmailTEmplate (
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
		,AccountHierarchy
		)
	SELECT 749
		,10
		,'Lead Acknowledged & Accepted'
		,'Kurfiss SIR Lead System <no-reply@kurfiss.com>'
		,''
		,''
		,'New Lead Assigned'
		,Body
		,GETDATE()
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
		,@IdAppUser
		,NoOfPages
		,AdditionalData
		,'10/10/11/2144/2190/73/749'
	FROM dbo.EmailTemplate WITH (NOLOCK)
	WHERE IdEmailTemplateType = 200
		AND Active = 'Y'
		AND IdAccountGroup = 10
		AND IdAccount = 749
		
IF NOT EXISTS(SELECT TOP 1 1 FROM NotificationType WHERE [Description] = 'Missed Lead Routing')
INSERT INTO NotificationType
SELECT 23,'Missed Lead Routing'
GO
