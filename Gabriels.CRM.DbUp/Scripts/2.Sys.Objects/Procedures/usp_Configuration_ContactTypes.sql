SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_ContactTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_ContactTypes
GO

CREATE PROCEDURE [dbo].[usp_Configuration_ContactTypes]  @IdWebsite INT = NULL
AS
BEGIN
	IF @IdWebsite IS NULL
		SELECT [base].IdContactType
			,[base].LeadType
			,[base].[Key] AS 'Key'
		FROM Contact_ContactTypes [base] WITH (NOLOCK)
		ORDER BY [IdContactType]
	ELSE
		SELECT [website].IdContactType
			,[website].IdWebsite
			,[website].Name
			,[website].Enabled
			,[base].LeadType
			,[base].[Key] AS 'Key'
		FROM Contact_ContactTypes [base] WITH (NOLOCK)
		INNER JOIN (
			SELECT IdWebsite = MAX(IdWebsite)
				,IdContactType
			FROM Configuration_Website_ContactTypes WITH (NOLOCK)
			WHERE IdWebsite IN (
					0
					,@IdWebsite
					)
			GROUP BY IdContactType
			) [website_overrides] ON [base].IdContactType = [website_overrides].IdContactType
		INNER JOIN Configuration_Website_ContactTypes [website] WITH (NOLOCK) ON [website].IdWebsite = [website_overrides].IdWebsite
			AND [website].IdContactType = [website_overrides].IdContactType
		WHERE [website].Enabled = 1
		ORDER BY [IdContactType]
END

GO

GRANT EXEC
	ON [dbo].usp_Configuration_ContactTypes
	TO [crm]