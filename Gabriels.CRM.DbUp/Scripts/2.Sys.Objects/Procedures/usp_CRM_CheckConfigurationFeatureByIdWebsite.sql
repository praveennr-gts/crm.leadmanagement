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


	SELECT CASE WHEN [dbo].[udf_CRM_GetConfigurationInfoKeyValue]([Configuration], 'enableThrottleAndIPFiltering')='true' THEN 1 ELSE 0 END As [Value]
	FROM Configuration_Feature WITH(NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
	AND(IdAccount = @IdAccount OR IdAccount = 0)

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckConfigurationFeatureByIdWebsite
	TO [crm]
	