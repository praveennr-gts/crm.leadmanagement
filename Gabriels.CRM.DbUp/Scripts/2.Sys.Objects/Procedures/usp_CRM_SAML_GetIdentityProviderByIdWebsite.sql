SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SAML_GetIdentityProviderByIdWebsite]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SAML_GetIdentityProviderByIdWebsite]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetIdentityProviderByIdWebsite] @IdWebsite INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT IdIdentityProvider
		,IssuerId
		,IdWebsite
		,ServiceProviderEntityId
		,Certificate
		,NameIdFormat
		,SSOHttpRedirectBinding
		,AllowUnsignedSamlResponse
	FROM Configuration_SAML_IdentityProviders
	WHERE IdWebsite = @IdWebsite
END

GO

GRANT EXEC ON [dbo].[usp_CRM_SAML_GetIdentityProviderByIdWebsite] TO [crm]