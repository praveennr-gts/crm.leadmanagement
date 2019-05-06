IF OBJECT_ID('usp_Configuration_GetPropertyPurposes') IS NOT NULL
	DROP PROCEDURE [dbo].[usp_Configuration_GetPropertyPurposes]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetPropertyPurposes] @IdWebsite INT = NULL
AS
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM dbo.[Configuration_PropertyPurposes]
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	SELECT *
	FROM dbo.[Configuration_PropertyPurposes] WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetPropertyPurposes
	TO [crm]