SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteGetHomePageTemplates] @IdAppUser INT
	,@IdCategory INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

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
	FROM BrokerWebsite_HomePageTemplates WITH (NOLOCK)
	WHERE (
			IdWebsite = 0
			OR IdWebsite = @IdWebsite
			)
		AND IsDeleted = 0
		AND (
			ISNULL(@IdCategory, '') = ''
			OR (
				ISNULL(@IdCategory, '') <> ''
				AND IdCategory = @IdCategory
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteGetHomePageTemplates
	TO [crm]