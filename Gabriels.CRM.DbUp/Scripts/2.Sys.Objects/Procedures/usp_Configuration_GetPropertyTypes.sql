SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetPropertyTypes] @IdWebsite INT = 0
	,@Name VARCHAR(200) = NULL
AS
BEGIN
	IF (
			EXISTS (
				SELECT 1
				FROM Configuration_PropertyType
				WHERE IdWebsite = @IdWebsite
				)
			)
	BEGIN
		SELECT *
		FROM Configuration_PropertyType
		WHERE IdWebsite = @IdWebsite
			AND (
				ISNULL(@Name, '') = ''
				OR (
					ISNULL(@Name, '') <> ''
					AND Name = @Name
					)
				)
		ORDER BY Name
	END
	ELSE
	BEGIN
		SELECT *
		FROM Configuration_PropertyType
		WHERE IdWebsite = 0
			AND (
				ISNULL(@Name, '') = ''
				OR (
					ISNULL(@Name, '') <> ''
					AND Name = @Name
					)
				)
		ORDER BY Name
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetPropertyTypes
	TO [crm]