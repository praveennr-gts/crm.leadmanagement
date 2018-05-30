SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SAML_GetIdentityProvider]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SAML_GetIdentityProvider]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetIdentityProvider] @IssuerId VARCHAR(256)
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
	WHERE IssuerId = @IssuerId
END

GO

GRANT EXEC ON [dbo].[usp_CRM_SAML_GetIdentityProvider] TO [crm]