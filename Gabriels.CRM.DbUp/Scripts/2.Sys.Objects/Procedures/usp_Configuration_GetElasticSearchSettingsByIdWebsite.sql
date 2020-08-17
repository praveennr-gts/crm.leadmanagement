SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetElasticSearchSettingsByIdWebsite') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetElasticSearchSettingsByIdWebsite
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetElasticSearchSettingsByIdWebsite] @IdWebsite INT
AS
BEGIN
	DECLARE @IsDefaultWebsite BIT = 0

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ElasticSearch
			WHERE IdWebsite = @IdWebsite
			)
		SET @IsDefaultWebsite = 1;

	SELECT *
	FROM Configuration_ElasticSearch
	WHERE IdWebsite = CASE 
			WHEN @IsDefaultWebsite = 1
				THEN 0
			ELSE @IdWebsite
			END

	SELECT [Value] AS ElasticSearchDxPort
	FROM ext.vw_CMS_CustomSiteVariables
	WHERE [Name] = 'ElasticSearchDxPort'
		AND IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].[usp_Configuration_GetElasticSearchSettingsByIdWebsite]
	TO [crm]
