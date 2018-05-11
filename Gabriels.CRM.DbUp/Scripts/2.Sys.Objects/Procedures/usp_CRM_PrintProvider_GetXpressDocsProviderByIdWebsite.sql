SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite]
	@idWebsite INT
AS
BEGIN

	SELECT IdPrintProvider, IdWebsite, PrintApiEndpointUri
		FROM Configuration_PrintProviders_XpressDocsPrintProviders
		WHERE IdWebsite = @idWebsite

END

GO

GRANT EXEC ON [dbo].[usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite] TO [crm]



