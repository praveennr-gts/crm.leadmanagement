SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSetActiveHomePageTemplate] @IdAppUser INT
	,@TemplateId INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	UPDATE BrokerWebsite_HomePageTemplates
	SET IsCurrentTemplate = 1
		,DateActivated = GETDATE()
	WHERE TemplateId = @TemplateId

	UPDATE BrokerWebsite_HomePageTemplates
	SET IsCurrentTemplate = 0
		,DateActivated = NULL
	WHERE IdWebsite = @IdWebsite
		AND TemplateId <> @TemplateId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSetActiveHomePageTemplate
	TO [crm]