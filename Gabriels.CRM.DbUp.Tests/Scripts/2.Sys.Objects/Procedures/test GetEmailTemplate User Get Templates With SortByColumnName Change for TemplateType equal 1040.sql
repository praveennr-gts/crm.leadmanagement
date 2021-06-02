USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetEmailTemplate].[test GetEmailTemplate User Get Templates With SortByColumnName Change for TemplateType equal 1040]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;
	
	EXEC tSQLt.FakeTable @TableName = 'EmailTemplate',@Identity = 1,@Defaults = 1;
    EXEC tSQLt.FakeTable @TableName = 'EmailTemplate_Users',@Identity = 0,@Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'EmailTemplateShare',@Identity = 0,@Defaults = 1;

	CREATE TABLE [dbo].[Actual] (
		[IdEmailTemplate] [int]
		,[IdEmailTemplateType] [int]
		,[IdEmailTemplateGroup] [int]
		,[Name] [varchar](200)
		,[DefaultFrom] [varchar](1000)
		,[DefaultCC] [varchar](1000)
		,[DefaultBCC] [varchar](1000)
		,[Subject] [varchar](200)
		,[Body] [nvarchar](max)
		,[DateModified] [datetime]
		,[IsShared] [bit]
		,[PreviewImageUrl] [varchar](500)
		,[ShouldGeneratePreviewImage] [char](1)
		,[ListingSectionList] [varchar](1000)
		,[AllowUpdate] [char](1)
		,[useTemplateStudio] [char](1)
		,[ShareType] [bit]
		,[IsFavorite] [bit]
		,[SocialMediaShareImageUrl] [varchar](500)
		,[RowNumber] INT
		)

	CREATE TABLE [dbo].[Expected] (
		[IdEmailTemplate] [int]
		,[IdEmailTemplateType] [int]
		,[IdEmailTemplateGroup] [int]
		,[Name] [varchar](200)
		,[DefaultFrom] [varchar](1000)
		,[DefaultCC] [varchar](1000)
		,[DefaultBCC] [varchar](1000)
		,[Subject] [varchar](200)
		,[Body] [nvarchar](max)
		,[DateModified] [datetime]
		,[IsShared] [bit]
		,[PreviewImageUrl] [varchar](500)
		,[ShouldGeneratePreviewImage] [char](1)
		,[ListingSectionList] [varchar](1000)
		,[AllowUpdate] [char](1)
		,[useTemplateStudio] [char](1)
		,[ShareType] [bit]
		,[IsFavorite] [bit]
		,[SocialMediaShareImageUrl] [varchar](500)
		,[RowNumber] INT
		)

	INSERT INTO [Expected]
	EXEC tSQLt.ResultSetFilter 1, 'EXEC usp_CRM_GetEmailTemplates @IdAppUserContext = 36,@IdEmailTemplateType=1040';
	SET IDENTITY_INSERT EmailTemplate ON;

	INSERT INTO EmailTemplate (
		IdEmailTemplate
		,IdEmailTemplateType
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
		,Active
		,ShouldGeneratePreviewImage
		,useTemplateStudio
		,IdAppuser
		,AdditionalData
		,AccountHierarchy
		,SocialMediaShareImageUrl
		,IsShared
		)
	SELECT 1
		,1040
		,0
		,1
		,526
		,'Test Email1'
		,'testemailtemplatefrom1@gabriels.net'
		,'testemailtemplatecc1@gabriels.net'
		,'testemailtemplatebcc1@gabriels.net'
		,'Test Email Template1'
		,''
		,''
		,'Y'
		,'Y'
		,'N'
		,816
		,NULL
		,'526/526/1'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/media/b5e58c5c-995a-4ad2-b857-946f32c541b9.jpeg'
		,0
	UNION
	SELECT 2
		,1040
		,0
		,1
		,526
		,'Test Email'
		,'testemailtemplatefrom@gabriels.net'
		,'testemailtemplatecc@gabriels.net'
		,'testemailtemplatebcc@gabriels.net'
		,'Test Email Template'
		,''
		,''
		,'Y'
		,'Y'
		,'N'
		,816
		,NULL
		,'526/526/1'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/media/b5e58c5c-995a-4ad2-b857-946f32c541b9.jpeg'
		,1
	
	

	SET IDENTITY_INSERT EmailTemplate OFF;

	INSERT INTO Expected (
		IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,AllowUpdate
		,useTemplateStudio
		,ShareType
		,IsFavorite
		,SocialMediaShareImageUrl
		,RowNumber
		)
	SELECT IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,'Y'
		,useTemplateStudio
		,0
		,0
		,SocialMediaShareImageUrl
		,1
	FROM EmailTemplate
	WHERE IdEmailTemplate = 2
	
	INSERT INTO Expected (
		IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,AllowUpdate
		,useTemplateStudio
		,ShareType
		,IsFavorite
		,SocialMediaShareImageUrl
		,RowNumber
		)
	SELECT IdEmailTemplate
		,IdEmailTemplateType
		,IdEmailTemplateGroup
		,Name
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,Subject
		,Body
		,DateModified
		,IsShared
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,ListingSectionList
		,'Y'
		,useTemplateStudio
		,1
		,0
		,SocialMediaShareImageUrl
		,2
	FROM EmailTemplate
	WHERE IdEmailTemplate = 1
	

	INSERT INTO [Actual]
	EXEC tSQLt.ResultSetFilter 1, 'EXEC usp_CRM_GetEmailTemplates @IdAppUserContext = 36,@IdEmailTemplateType=1040';
	

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO