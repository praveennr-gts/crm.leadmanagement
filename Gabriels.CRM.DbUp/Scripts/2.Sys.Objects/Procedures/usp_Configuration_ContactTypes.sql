
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_ContactTypes') IS NOT NULL
    DROP PROCEDURE usp_Configuration_ContactTypes
GO

CREATE PROCEDURE [dbo].[usp_Configuration_ContactTypes]
@IdWebsite INT

AS
BEGIN

    SELECT [website].IdContactType, [website].IdWebsite, [website].Name, [website].Enabled,
            [base].LeadType
        FROM 
            Contact_ContactTypes [base] 
                INNER JOIN
            (SELECT IdWebsite = MAX(IdWebsite), IdContactType
                FROM Configuration_Website_ContactTypes
                WHERE IdWebsite IN (0, @IdWebsite)
                GROUP BY IdContactType) [website_overrides]
                    ON [base].IdContactType = [website_overrides].IdContactType
                INNER JOIN Configuration_Website_ContactTypes [website]
                    ON [website].IdWebsite = [website_overrides].IdWebsite AND [website].IdContactType = [website_overrides].IdContactType
        WHERE [website].Enabled = 1
        
END
GO

GRANT EXEC ON [dbo].usp_Configuration_ContactTypes TO [crm]


