SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite') IS NOT NULL
	DROP PROCEDURE usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite
GO

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite]
@IdWebsite INT

AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		[IdServiceProvider]
		,[Issuer]
		,[AssertionExpirationMinutes]
		,[Audience]
		,[Recipient]
		,[Certificate]
		,CertificatePassword
	FROM Configuration_SAML_DotloopServiceProviders
	WHERE IdWebsite = @IdWebsite
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite
	TO [crm]
