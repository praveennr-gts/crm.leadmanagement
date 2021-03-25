SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_ContactTypes] @IdWebsite INT = NULL
AS
BEGIN
	DECLARE @EnableClientSpecific BIT = 0

	IF EXISTS (
			SELECT 1
			FROM Configuration_Website_ContactTypes
			WHERE IdWebsite = @IdWebsite
				AND IsClientSpecific = 1
			)
	BEGIN
		SET @EnableClientSpecific = 1
	END

	IF @IdWebsite IS NULL
		SELECT [base].IdContactType
			,[base].LeadType
			,[base].[Key] AS 'Key'
		FROM Contact_ContactTypes [base] WITH (NOLOCK)
		ORDER BY [Key]
	ELSE IF (@EnableClientSpecific = 0)
	BEGIN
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
		ORDER BY [Name]
	END
	ELSE
	BEGIN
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
			WHERE IdWebsite = @IdWebsite
			GROUP BY IdContactType
			) [website_overrides] ON [base].IdContactType = [website_overrides].IdContactType
		INNER JOIN Configuration_Website_ContactTypes [website] WITH (NOLOCK) ON [website].IdWebsite = [website_overrides].IdWebsite
			AND [website].IdContactType = [website_overrides].IdContactType
		WHERE [website].Enabled = 1
		ORDER BY [Name]
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_ContactTypes
	TO [crm]