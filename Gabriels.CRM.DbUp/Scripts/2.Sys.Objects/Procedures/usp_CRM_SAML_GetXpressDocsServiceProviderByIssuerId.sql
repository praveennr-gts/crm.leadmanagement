SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId]
	@issuerId VARCHAR(500)
AS
BEGIN

	SELECT IdServiceProvider, IssuerId, CompanyId, IdWebsite, SSOHttpRedirectBinding
		FROM Configuration_SAML_XpressDocsServiceProviders
		WHERE IssuerId = @issuerId

END

GO

GRANT EXEC ON [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId] TO [crm]

