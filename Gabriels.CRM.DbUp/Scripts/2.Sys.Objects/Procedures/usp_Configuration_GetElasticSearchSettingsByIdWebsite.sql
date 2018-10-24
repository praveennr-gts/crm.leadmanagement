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
	IF(NOT EXISTS(SELECT 1 FROM Configuration_ElasticSearch WHERE IdWebsite = @IdWebsite))
		SET @IdWebsite = 0;
	
	SELECT * FROM Configuration_ElasticSearch
	WHERE IdWebsite = @IdWebsite
END

GO


GRANT EXEC ON [dbo].[usp_Configuration_GetElasticSearchSettingsByIdWebsite] TO [crm]