SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetQuickSearchConfiguration') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetQuickSearchConfiguration
GO

CREATE PROCEDURE usp_CRM_GetQuickSearchConfiguration @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_QuickSearch WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SELECT Json
		FROM Configuration_QuickSearch WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT Json
		FROM Configuration_QuickSearch WITH (NOLOCK)
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetQuickSearchConfiguration
	TO [crm]