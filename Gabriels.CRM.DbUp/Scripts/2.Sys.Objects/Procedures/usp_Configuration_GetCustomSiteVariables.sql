SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetCustomSiteVariables') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetCustomSiteVariables
GO

CREATE PROCEDURE usp_Configuration_GetCustomSiteVariables @IdWebsite INT
AS
BEGIN
	DECLARE @ClientDetails TABLE (
		[Name] VARCHAR(200)
		,[Value] VARCHAR(200)
		)

	INSERT INTO @ClientDetails
	SELECT [Name]
		,[Value]
	FROM [ext].[vw_CMS_CustomSiteVariables]
	WHERE IdWebsite = @IdWebsite
		AND Name IN (
			'ListingsBackfillProviderClientIds'
			,'GLS_IdClient'
			,'GLS_WLevel'
			,'ServiceClientId'
			)

	SELECT ListingsBackfillProviderClientIds
		,GLS_IdClient
		,GLS_WLevel
		,ServiceClientId
	FROM (
		SELECT [Value]
			,[Name]
		FROM @ClientDetails
		) M
	PIVOT(MAX([Value]) FOR [Name] IN (
				ListingsBackfillProviderClientIds
				,GLS_IdClient
				,GLS_WLevel
				,ServiceClientId
				)) P;
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetCustomSiteVariables
	TO [crm]