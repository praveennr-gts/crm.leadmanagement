SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetWebsiteSettingsById] @IdWebsite INT
AS
BEGIN
	SELECT a.*
		,b.Value GoogleMapKey
		,c.Configuration
		,ISNULL(ce.EmailServiceUrl, dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')) AS EmailServiceUrl
		,ISNULL(ca.AdminV4SSOUrl, dbo.udf_CRM_GetEnvironmentVariable('AdminV4SSOUrl')) AS AdminV4SSOUrl
		,c.UTCOffSetMinutes
		,(SELECT TOP 1 WebsiteURL FROM Cache_ParentAccounts WHERE ClientIdWebsite = @IdWebsite) as WebsiteURL
		,dbo.udf_CRM_GetEnvironmentVariable('StripeUrl') AS StripeUrl
		,dbo.udf_CRM_GetEnvironmentVariable('StripePublishableApiKeyAgentWebsite') AS StripePublishableApiKeyAgentWebsite
		,dbo.udf_CRM_GetEnvironmentVariable('StripePublishableApiKeyPropertyWebsite') AS StripePublishableApiKeyPropertyWebsite
		,dbo.udf_CRM_GetEnvironmentVariable('StripeSecretApiKeyAgentWebsite') AS StripeSecretApiKeyAgentWebsite
		,dbo.udf_CRM_GetEnvironmentVariable('StripeSecretApiKeyPropertyWebsite') AS StripeSecretApiKeyPropertyWebsite
		,dbo.udf_CRM_GetEnvironmentVariable('StripeSubscriptionFullVelocityPriceId') AS StripeSubscriptionFullVelocityPriceId
		,dbo.udf_CRM_GetEnvironmentVariable('StripeSubscriptionAgentWebsitePriceId') AS StripeSubscriptionAgentWebsitePriceId	
		,dbo.udf_CRM_GetEnvironmentVariable('StripeCustomDomainPriceId') AS StripeCustomDomainPriceId
		,dbo.udf_CRM_GetEnvironmentVariable('StripeSSLCertificatePriceId') AS StripeSSLCertificatePriceId
		,dbo.udf_CRM_GetEnvironmentVariable('StripeImageUrl') AS StripeImageUrl
	FROM Configuration_Website_Settings a WITH (NOLOCK)
	LEFT JOIN [ext].[vw_Affinity_GoogleMapKey] b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	LEFT JOIN Configuration_Feature c WITH (NOLOCK) ON c.IdAccountGroup = a.IdAccountGroup
		AND (
			a.IdAccount = c.IdAccount
			OR c.IdAccount = 0
			)
	LEFT JOIN Configuration_WebsitePrimaryAccount d ON d.IdWebsite = @IdWebsite
	LEFT JOIN Configuration_EmailServiceUrl ce WITH (NOLOCK) ON a.IdWebsite = ce.IdWebsite
	LEFT JOIN Configuration_AdminUrl ca WITH (NOLOCK) ON a.IdWebsite = ca.IdWebsite
	WHERE a.IdWebsite = @IdWebsite 
		AND (
			c.IdAccount = a.IdAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			OR @IdWebsite = 0
			)
END
GO
GRANT EXEC
	ON [dbo].usp_Configuration_GetWebsiteSettingsById
	TO [crm]
	
