SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplateById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplateById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplateById] @IdTemplate INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAppUser INT

	SELECT @IdWebsite = c.IdWebsite
		,@IdAppUser = b.IdAppUser
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT a.*
	FROM Templates a WITH (NOLOCK)
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	WHERE a.IdTemplate = @IdTemplate
		AND (
			a.IdWebsite IN (
				0
				,@IdWebsite
				)
			OR a.CreatedBy = @IdAppUser
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateById
	TO [crm]

