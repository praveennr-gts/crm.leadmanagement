SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetPropertyTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetPropertyTypes
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetPropertyTypes]
	@IdWebsite INT = 0
AS
BEGIN

	IF(EXISTS(SELECT 1 FROM Configuration_PropertyType WHERE IdWebsite = @IdWebsite))
	BEGIN
		SELECT *
		FROM Configuration_PropertyType
		WHERE IdWebsite = @IdWebsite
		ORDER BY Name
	END
	ELSE
	BEGIN
		SELECT *
		FROM Configuration_PropertyType
		WHERE IdWebsite = 0
		ORDER BY Name
	END	
END
GO
GRANT EXEC
	ON [dbo].usp_Configuration_GetPropertyTypes
	TO [crm]

