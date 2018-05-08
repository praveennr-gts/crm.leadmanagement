SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite]
	@IdWebsite INT
AS
BEGIN

	SELECT IdServiceProvider, IssuerId, CompanyId, IdWebsite, SSOHttpRedirectBinding
		FROM Configuration_SAML_XpressDocsServiceProviders
		WHERE IdWebsite = @IdWebsite

END

GO

GRANT EXEC ON [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite] TO [crm]



