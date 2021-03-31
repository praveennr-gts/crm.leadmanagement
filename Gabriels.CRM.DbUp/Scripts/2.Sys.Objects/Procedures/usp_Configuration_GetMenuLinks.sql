SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_Configuration_GetMenuLinks] @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM [Configuration_MenuLinks]
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT [LinksJSON]
		FROM [Configuration_MenuLinks]
		WHERE IdWebsite = @IdWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetMenuLinks
	TO [crm]