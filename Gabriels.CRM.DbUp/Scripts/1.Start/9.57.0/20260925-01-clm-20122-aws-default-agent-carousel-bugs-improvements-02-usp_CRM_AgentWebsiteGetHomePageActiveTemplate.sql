/****** Object:  StoredProcedure [dbo].[usp_CRM_AgentWebsiteGetHomePageActiveTemplate]    Script Date: 25-Sep-26 12:05:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteGetHomePageActiveTemplate] @IdAppUser INT

AS

BEGIN

	DECLARE @IdWebsite INT, @RecordType INT

	SELECT @IdWebsite = IdWebsite, @RecordType = RecordType
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	DECLARE @AgentTemplates BIT = 0
	IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_HomePageTemplates WHERE IdAppUser = @IdAppUser AND @RecordType = 2 AND IsDeleted = 0 AND IsCurrentTemplate = 1)
		SET @AgentTemplates = 1


	IF @AgentTemplates = 1

	BEGIN

		SELECT TemplateId
			,PrimaryColor
			,SecondaryColor
			,TertiaryColor
			,AccentColor
			,PrimaryFont
			,SecondaryFont
			,IdCategory
			,Title
			,UserTheme
			,IsCurrentTemplate
			,DATEDIFF(s, '1970-01-01 00:00:00', DateCreated) AS DateCreated
			,DATEDIFF(s, '1970-01-01 00:00:00', DateUpdated) AS DateUpdated
			,DATEDIFF(s, '1970-01-01 00:00:00', DateActivated) AS DateActivated
			,Sections
			,PreviewImage
		FROM AgentWebsite_HomePageTemplates WITH (NOLOCK)
		WHERE (
				IdWebsite = 0
				OR IdWebsite = @IdWebsite
				)
			AND IsDeleted = 0
			
			AND @RecordType = 2 AND IdAppUser = @IdAppUser
			AND IsCurrentTemplate = 1

	END

	ELSE

	BEGIN

		SELECT TemplateId
			,PrimaryColor
			,SecondaryColor
			,TertiaryColor
			,AccentColor
			,PrimaryFont
			,SecondaryFont
			,IdCategory
			,Title
			,UserTheme
			,IsCurrentTemplate
			,DATEDIFF(s, '1970-01-01 00:00:00', DateCreated) AS DateCreated
			,DATEDIFF(s, '1970-01-01 00:00:00', DateUpdated) AS DateUpdated
			,DATEDIFF(s, '1970-01-01 00:00:00', DateActivated) AS DateActivated
			,Sections
			,PreviewImage
		FROM AgentWebsite_HomePageTemplates WITH (NOLOCK)
		WHERE (
				IdWebsite = 0
				OR IdWebsite = @IdWebsite
				)
			AND IsDeleted = 0
			
			AND IdAppUser = 0
			AND IdWebsite = @IdWebsite 
			AND IsCurrentTemplate = 1

	END

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteGetHomePageActiveTemplate]
	TO [crm]
GO