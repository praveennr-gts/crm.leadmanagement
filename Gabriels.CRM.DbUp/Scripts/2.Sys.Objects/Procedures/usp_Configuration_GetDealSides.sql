SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetDealSides') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetDealSides
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetDealSides] @IdWebsite INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_DealSides WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	SELECT IdDealSide
		,[Name]
		,[Description]
	FROM Configuration_DealSides WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetDealSides
	TO [crm]