SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetModelValidators') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetModelValidators
GO

CREATE PROCEDURE usp_Configuration_GetModelValidators @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_ModelValidators
			WHERE IdWebsite = @IdWebsite
			)
		SELECT *
		FROM Configuration_ModelValidators
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT *
		FROM Configuration_ModelValidators
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetModelValidators
	TO [crm]