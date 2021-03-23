SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetWebsiteSettingsById') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetWebsiteSettingsById
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetWebsiteSettingsById] @IdWebsite INT
AS
BEGIN
	SELECT a.*
		,b.Value GoogleMapKey
		,cf.Configuration
		,ISNULL(ce.EmailServiceUrl, dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')) AS EmailServiceUrl
		,ISNULL(ca.AdminV4SSOUrl, dbo.udf_CRM_GetEnvironmentVariable('AdminV4SSOUrl')) AS AdminV4SSOUrl
		,cf.UTCOffSetMinutes
		,cpa.WebsiteURL
	FROM Configuration_Website_Settings a WITH (NOLOCK)
	LEFT JOIN [ext].[vw_Affinity_GoogleMapKey] b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	LEFT JOIN Configuration_Feature cf WITH (NOLOCK) ON a.IdAccountGroup = cf.IdAccountGroup
		AND (
			a.IdAccount = cf.IdAccount
			OR cf.IdAccount = 0
			)
	LEFT JOIN Configuration_EmailServiceUrl ce WITH (NOLOCK) ON a.IdWebsite = ce.IdWebsite
	LEFT JOIN Configuration_AdminUrl ca WITH (NOLOCK) ON a.IdWebsite = ca.IdWebsite
	LEFT JOIN Cache_ParentAccounts cpa WITH (NOLOCK) ON a.IdWebsite = cpa.IdWebsite
	WHERE a.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetWebsiteSettingsById
	TO [crm]
GO
