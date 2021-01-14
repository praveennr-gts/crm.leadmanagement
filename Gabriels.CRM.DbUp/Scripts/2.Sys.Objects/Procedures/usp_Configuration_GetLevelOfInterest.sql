SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_Configuration_GetLevelOfInterest (@IdWebsite INT = 0)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_LevelOfInterest_Website
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT C.IdLevelOfInterest
			,C.[Name]
			,C.[Key]
		FROM dbo.Configuration_LevelOfInterest C
		INNER JOIN dbo.Configuration_LevelOfInterest_Website CW ON C.IdLevelOfInterest = CW.IdLevelOfInterest
		WHERE CW.IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT C.IdLevelOfInterest
			,C.[Name]
			,C.[Key]
		FROM dbo.Configuration_LevelOfInterest C
		INNER JOIN dbo.Configuration_LevelOfInterest_Website CW ON C.IdLevelOfInterest = CW.IdLevelOfInterest
		WHERE CW.IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON usp_Configuration_GetLevelOfInterest
	TO CRM
	