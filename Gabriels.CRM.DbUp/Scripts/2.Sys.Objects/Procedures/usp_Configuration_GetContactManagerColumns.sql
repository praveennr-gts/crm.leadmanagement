SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_Configuration_GetContactManagerColumns] @IdWebsite INT = NULL
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactManagerColumns
			WHERE IdWebsite = @IdWebsite
			)
		SELECT [Configuration]
		FROM dbo.Configuration_ContactManagerColumns
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT [Configuration]
		FROM dbo.Configuration_ContactManagerColumns
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON usp_Configuration_GetContactManagerColumns
	TO crm
GO
