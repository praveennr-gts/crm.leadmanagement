SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteGetHomePageTemplateById] @TemplateId INT
AS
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
		,DateCreated
		,DateUpdated
		,DateActivated
		,Sections
		,PreviewImage
	FROM BrokerWebsite_HomePageTemplates WITH (NOLOCK)
	WHERE TemplateId = @TemplateId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteGetHomePageTemplateById
	TO [crm]