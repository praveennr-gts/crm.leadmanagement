SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetContactTitles') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetContactTitles
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetContactTitles] @IdWebsite INT = 0
AS
BEGIN
	DECLARE @DefaultConfig BIT = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactTitle WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @DefaultConfig = 0

	SELECT Title
	FROM dbo.Configuration_ContactTitle WITH (NOLOCK)
	WHERE IdWebsite = CASE 
			WHEN @DefaultConfig = 0
				THEN @IdWebsite
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetContactTitles
	TO [crm]