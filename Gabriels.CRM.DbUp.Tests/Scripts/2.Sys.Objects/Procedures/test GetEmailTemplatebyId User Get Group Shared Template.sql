USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetEmailTemplatebyId].[test GetEmailTemplatebyId User Get Group Shared Template]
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
		,[ListingSectionList] [varchar](1000)
		,[PreviewImageUrl] [varchar](500)
		,[AllowUpdate] [char](1)
		,[useTemplateStudio] [char](1)
		,[AdditionalData] [varchar](max)
		,[SocialMediaShareImageUrl] [varchar](500)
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
		,[ListingSectionList] [varchar](1000)
		,[PreviewImageUrl] [varchar](500)
		,[AllowUpdate] [char](1)
		,[useTemplateStudio] [char](1)
		,[AdditionalData] [varchar](max)
		,[SocialMediaShareImageUrl] [varchar](500)
		)

		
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
		)
	SELECT 1
		,20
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
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/media/b5e58c5c-995a-4ad2-b857-946f32c541b9.jpeg';

	SET IDENTITY_INSERT EmailTemplate OFF;
	
	INSERT INTO EmailTemplateShare (
		IdAppUserContext
		,IdTemplate
		,IdRegion
		,IdAccount
		,IdRole
		) 
		SELECT 36
			,1
			,6
			,548
			,68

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
		,ListingSectionList
		,PreviewImageUrl
		,AllowUpdate
		,useTemplateStudio
		,AdditionalData
		,SocialMediaShareImageUrl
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
		,ListingSectionList
		,PreviewImageUrl
		,'N'
		,useTemplateStudio
		,AdditionalData
		,SocialMediaShareImageUrl
	FROM EmailTemplate
	WHERE IdEmailTemplate = 1

	INSERT INTO [Actual]
	EXEC tSQLt.ResultSetFilter 1, 'EXEC usp_CRM_GetEmailTemplateById @IdEmailTemplate=1, @IdAppUserContext = 535';

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO