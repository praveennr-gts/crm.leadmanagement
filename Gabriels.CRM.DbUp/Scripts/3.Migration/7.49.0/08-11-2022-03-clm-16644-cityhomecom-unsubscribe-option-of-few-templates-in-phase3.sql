
DECLARE @Name VARCHAR(100)
	,@IdEmailTemplate INT
	,@MinNum INT
	,@MaxNum INT

CREATE TABLE #EmailTemplate (
	Id INT IDENTITY
	,IdEmailTemplate INT
	)

INSERT INTO #EmailTemplate (IdEmailTemplate)
SELECT 34793

UNION ALL

SELECT 36099

UNION ALL

SELECT 35540

UNION ALL

SELECT 36100

UNION ALL

SELECT 36101

UNION ALL

SELECT 36102

UNION ALL

SELECT 34690

UNION ALL

SELECT 36103

UNION ALL

SELECT 36104

UNION ALL

SELECT 36105


SELECT @MinNum = MIN(Id)
	,@MaxNum = MAX(Id)
FROM #EmailTemplate

WHILE @MinNum <= @MaxNum
BEGIN
	SELECT @IdEmailTemplate = IdEmailTemplate
	FROM #EmailTemplate
	WHERE ID = @MinNum

	SELECT @Name = [Name]
	FROM [172.20.4.25].CRM_Dev.dbo.EmailTemplate
	WHERE IdEmailTemplate = @IdEmailTemplate

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EmailTemplate
			WHERE Name = @Name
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
		WHERE Name = @Name
			AND IdAccountGroup = 680
			AND Active = 'Y'
			AND IdEmailTemplate = @IdEmailTemplate

		SET @MinNum = @MinNum + 1
	END
END