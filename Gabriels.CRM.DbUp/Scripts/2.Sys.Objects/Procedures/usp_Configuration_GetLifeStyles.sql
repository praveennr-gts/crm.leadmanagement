SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetLifeStyles') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetLifeStyles
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetLifeStyles]
	@IdWebsite INT = 0
AS
BEGIN
	IF(EXISTS(SELECT 1 FROM Configuration_LifeStyle WHERE IdWebsite = @IdWebsite))
		BEGIN
			SELECT *
			FROM Configuration_LifeStyle
			WHERE IdWebsite = @IdWebsite
			ORDER BY Name
		END
		ELSE
		BEGIN
			SELECT *
			FROM Configuration_LifeStyle
			WHERE IdWebsite = 0
			ORDER BY Name
		END	
END
GO
GRANT EXEC
	ON [dbo].usp_Configuration_GetLifeStyles

	TO [crm]
