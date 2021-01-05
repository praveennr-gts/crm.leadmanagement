SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_MPS_ConfigurationLeadtypes] @IdWebsite INT = NULL
	,@LeadTypeName VARCHAR(300) = NULL
AS
BEGIN
	IF (
			ISNULL(@IdWebsite, '') <> ''
			AND EXISTS (
				SELECT 1
				FROM Configuration_MPS_Leadtypes
				WHERE IdWebsite = @IdWebsite
					AND [Name] LIKE '%' + @LeadTypeName + '%'
				)
			)
	BEGIN
		SELECT TOP 1 *
		FROM Configuration_MPS_Leadtypes
		WHERE IdWebsite = @IdWebsite
			AND [Name] LIKE '%' + @LeadTypeName + '%'
	END
	ELSE
	BEGIN
		SELECT TOP 1 *
		FROM Configuration_MPS_Leadtypes
		WHERE IdWebsite = 0
		AND [Name] LIKE '%' + @LeadTypeName + '%'
	END
END
GO

GRANT EXEC
	ON [dbo].usp_MPS_ConfigurationLeadtypes
	TO [crm]