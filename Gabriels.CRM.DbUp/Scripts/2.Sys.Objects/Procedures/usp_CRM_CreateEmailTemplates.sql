SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateEmailTemplates] --1,618,'','Test Name','defaultcc@gabriels.net','defaultbcc@gabriels.net','Test Subject','Test Body',20,0,NULL,'N',8696,NULL,'Test Addtional Data','',1,'',NULL
	@IdAccount INT
	,@IdAccountGroup INT
	,@IdAgent VARCHAR(50)
	,@Name VARCHAR(200)
	,@DefaultCC VARCHAR(200)
	,@DefaultBCC VARCHAR(200)
	,@Subject VARCHAR(200)
	,@Body NVARCHAR(MAX)
	,@IdEmailTemplateType INT = 20
	,@IdEmailTemplateGroup INT = 0
	,@IdListing VARCHAR(200) = NULL
	,@useTemplateStudio CHAR(1) = 'N'
	,@IdAppuser INT = NULL
	,@NoOfPages INT = NULL
	,@AdditionalData VARCHAR(MAX) = NULL
	,@PreviewImageUrl VARCHAR(500) = ''
	,@ReturnResult BIT = 1
	,@SocialMediaShareImageUrl VARCHAR(500) = ''
	,@SourceTemplateId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdEmailTemplate INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdEmailTemplateGroup = 200
		SET @IdEmailTemplateGroup = 0 --ONLY Xcelerate Admin COULD CREATE TEMPLATES IN THE SHARED LIBRARY

	IF @IdEmailTemplateGroup = 100
		IF @IdAccountGroup <> 10
			OR @IdAccount NOT IN (
				11
				,517
				,3001
				,83246
				,601
				)
			SET @IdEmailTemplateGroup = 0 --ONLY SIR CORP COULD CREATE TEMPLATES IN SIR BRANDING FOLDER (AS IT IS A SHREAD FOLDER)	

	INSERT INTO dbo.EmailTemplate (
		IdAccount
		,IdAccountGroup
		,CreatedBy
		,NAME
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,IdListing
		,useTemplateStudio
		,IdAppuser
		,NoOfPages
		,AdditionalData
		,AccountHierarchy
		,PreviewImageUrl
		,SocialMediaShareImageUrl
		,SourceTemplateId
		)
	VALUES (
		@IdAccount
		,-- IdAccount - int
		@IdAccountGroup
		,-- IdAccountGroup - int
		ISNULL(@IdAgent, '')
		,@Name
		,-- Name - varchar(200)
		''
		,@DefaultCC
		,-- DefaultCC - varchar(1000)
		@DefaultBCC
		,-- DefaultBCC - varchar(1000)
		@Subject
		,-- Subject - varchar(200)
		@Body
		,-- Body - varchar(max)
		GETDATE()
		,-- DateModified - datetime
		@IdEmailTemplateType
		,@IdEmailTemplateGroup
		,ISNULL(@IdListing, '')
		,ISNULL(@useTemplateStudio, 'N')
		,@IdAppuser
		,@NoOfPages
		,@AdditionalData
		,@AccountHierarchy
		,@PreviewImageUrl
		,@SocialMediaShareImageUrl
		,@SourceTemplateId
		)

	SET @IdEmailTemplate = SCOPE_IDENTITY()

	IF @IdEmailTemplateType = 25
	BEGIN
		INSERT INTO EmailTemplate_Listings (
			IdEmailTemplate
			,IdListing
			)
		SELECT @IdEmailTemplate
			,a.Value
		FROM dbo.Split(@IdListing, ',') a
		WHERE ISNULL(a.Value, '') <> ''
	END

	IF @IdEmailTemplateType = 20
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = NULL
			,@TemplateType = 4
	ELSE
		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = NULL
			,@TemplateType = 2

	IF @ReturnResult = 1
		SELECT @IdEmailTemplate AS IdEmailTemplate

	RETURN @IdEmailTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateEmailTemplates
	TO [crm]