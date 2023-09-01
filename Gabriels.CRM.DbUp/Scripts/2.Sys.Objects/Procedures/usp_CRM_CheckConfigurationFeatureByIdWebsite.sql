SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CheckConfigurationFeatureByIdWebsite]
	@IdWebsite INT, 
	@key NVARCHAR(300)
AS
BEGIN

	DECLARE @IdAccountGroup INT, @IdAccount INT
	
	SELECT TOP 1 @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccountPrimary
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	SELECT CASE WHEN [dbo].[udf_CRM_GetConfigurationInfoKeyValue]([Configuration], @key)='true' THEN 1 ELSE 0 END As [Value]
	FROM dbo.Configuration_Feature CF WITH (NOLOCK)
	LEFT JOIN dbo.Cache_ParentAccounts CP ON CP.IdAccountGroup = @IdAccountGroup
		AND CP.IdAccount = @IdAccount
	LEFT JOIN dbo.Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = CP.IdWebsite
	WHERE CF.IdAccountGroup = @IdAccountGroup
		AND (
			CF.IdAccount = CW.IdAccountPrimary
			OR (
				CF.IdAccount = 0
				AND CW.IdWebsite IS NULL
				)
			)

END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CheckConfigurationFeatureByIdWebsite
	TO [crm]
	