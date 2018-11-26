SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplatesForCrossMarketing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplatesForCrossMarketing
GO

CREATE PROCEDURE usp_CRM_GetTemplatesForCrossMarketing @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT a.*
	FROM Templates a WITH (NOLOCK)
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	INNER JOIN TemplatesTags c WITH (NOLOCK) ON b.IdTemplateTag = c.IdTemplateTag
	WHERE c.NAME = 'Cross Marketing'
		AND a.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplatesForCrossMarketing
	TO [crm]
