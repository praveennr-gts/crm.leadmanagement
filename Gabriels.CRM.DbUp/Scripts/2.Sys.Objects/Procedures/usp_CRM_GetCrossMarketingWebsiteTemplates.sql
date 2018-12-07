SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCrossMarketingWebsiteTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCrossMarketingWebsiteTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCrossMarketingWebsiteTemplates] @IdAppUserContext INT
AS
BEGIN
	DECLARE @CrossMarketingIdTag INT
		,@IdWebsite INT
		,@IdAppUser INT

	SELECT @IdWebsite = c.IdWebsite
		,@IdAppUser = b.IdAppUser
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @CrossMarketingIdTag = IdTemplateTag
	FROM TemplatesTags WITH (NOLOCK)
	WHERE NAME = 'Cross Marketing'

	SELECT a.*
	FROM CrossMarketing_Website_Templates t
	INNER JOIN Templates a WITH (NOLOCK) ON t.IdTemplate = a.IdTemplate
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	INNER JOIN TemplatesTags c WITH (NOLOCK) ON b.IdTemplateTag = c.IdTemplateTag
	WHERE c.IdTemplateTag = @CrossMarketingIdTag AND t.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCrossMarketingWebsiteTemplates
	TO [crm]