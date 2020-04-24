SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplates] @IdAppUserContext INT
	,@ForEmail BIT = NULL
	,@IdTemplateTags IntTVP READONLY
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAppUser INT
		,@TemplateTagName VARCHAR(50)

	SELECT @TemplateTagName = [Name]
	FROM TemplatesTags
	WHERE IdTemplateTag IN (
			SELECT [Value]
			FROM @IdTemplateTags
			)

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
	WHERE a.IdWebsite IN (
			0
			,@IdWebsite
			)
		AND b.IdTemplateTag IN (
			SELECT [Value]
			FROM @IdTemplateTags
			)
		AND (
			(@ForEmail IS NULL)
			OR (
				@ForEmail = 0
				AND a.ForPrint = 1
				)
			OR (
				@ForEmail = 1
				AND a.ForEmail = 1
				)
			)
		AND (
			ISNULL(@TemplateTagName, '') <> 'Welcome Cards'
			OR (
				ISNULL(@TemplateTagName, '') = 'Welcome Cards'
				AND a.CreatedBy = @IdAppUser
				)
			)
		ORDER BY DateUpdated DESC, DateCreated DESC
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplates
	TO [crm]
