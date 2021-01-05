SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplateFooterHtml] @IdAppUserContext INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT = 0
		,@AccountHierarchy NVARCHAR(400)

	SELECT @IdWebsite = IdWebsite
		,@AccountHierarchy = AC.AccountHierarchy
	FROM AppUser_Contexts AC
	INNER JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON AC.IdAccountGroup = CP.IdAccountGroup
		AND AC.IdAccount = CP.IdAccount
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT TemplateFooterHtml
	FROM dbo.Configuration_TemplateFooter WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
		AND @AccountHierarchy LIKE AccountHierarchy+'%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateFooterHtml
	TO [crm]