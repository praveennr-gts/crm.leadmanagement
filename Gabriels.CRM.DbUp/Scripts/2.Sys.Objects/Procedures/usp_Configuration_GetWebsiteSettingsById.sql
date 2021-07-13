SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Configuration_GetWebsiteSettingsById] @IdWebsite INT
AS
BEGIN
	SELECT a.*
		,b.Value GoogleMapKey
		,cf.Configuration
		,ISNULL(ce.EmailServiceUrl, dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')) AS EmailServiceUrl
		,ISNULL(ca.AdminV4SSOUrl, dbo.udf_CRM_GetEnvironmentVariable('AdminV4SSOUrl')) AS AdminV4SSOUrl
		,cf.UTCOffSetMinutes
		,(
			SELECT TOP 1 WebsiteURL
			FROM Cache_ParentAccounts
			WHERE ClientIdWebsite = @IdWebsite
			) AS WebsiteURL
		,dbo.udf_CRM_GetEnvironmentVariable('StripeUrl') AS StripeUrl
		,dbo.udf_CRM_GetEnvironmentVariable('AgentSyncOnAffinityAPI') AS AgentSyncOnAffinityAPI
	FROM Configuration_Website_Settings a WITH (NOLOCK)
	LEFT JOIN [ext].[vw_Affinity_GoogleMapKey] b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	LEFT JOIN Configuration_Feature cf WITH (NOLOCK) ON a.IdAccountGroup = cf.IdAccountGroup
		AND (
			a.IdAccount = cf.IdAccount
			OR cf.IdAccount = 0
			)
	LEFT JOIN Configuration_EmailServiceUrl ce WITH (NOLOCK) ON a.IdWebsite = ce.IdWebsite
	LEFT JOIN Configuration_AdminUrl ca WITH (NOLOCK) ON a.IdWebsite = ca.IdWebsite
	WHERE a.IdWebsite = @IdWebsite
END


GRANT EXEC
	ON [dbo].[usp_Configuration_GetWebsiteSettingsById]
	TO [crm]
GO