IF OBJECT_ID(N'EmailPrintTemplateDrafts', N'U') IS NULL
BEGIN
	EXEC sp_rename 'TemplateDrafts'
		,'EmailPrintTemplateDrafts'
END
GO

IF OBJECT_ID(N'TemplateDrafts', N'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[TemplateDrafts] (
		[IdTemplateDraft] INT IDENTITY(1, 1)
		,[IdAppuser] [INT] NOT NULL
		,[IdTemplate] [INT] NULL
		,[IdTemplateTag] [INT] NOT NULL
		,[TemplateName] [VARCHAR](200) NULL
		,[TemplateContent] [VARCHAR](MAX) NULL
		,[DocumentMetaData] [VARCHAR](MAX) NULL
		,[IsAutoDraft] BIT NOT NULL
		,[LastSavedDate] [DATETIME] DEFAULT GETDATE()
		)
END
GO



