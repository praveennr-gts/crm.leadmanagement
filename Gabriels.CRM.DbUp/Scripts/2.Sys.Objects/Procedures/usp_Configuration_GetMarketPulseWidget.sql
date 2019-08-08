SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetMarketPulseWidget') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetMarketPulseWidget
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetMarketPulseWidget] @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_MarketPulseWidget
			WHERE IdWebsite = @IdWebsite
			)
		SELECT *
		FROM Configuration_MarketPulseWidget
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT *
		FROM Configuration_MarketPulseWidget
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetMarketPulseWidget
	TO [crm]