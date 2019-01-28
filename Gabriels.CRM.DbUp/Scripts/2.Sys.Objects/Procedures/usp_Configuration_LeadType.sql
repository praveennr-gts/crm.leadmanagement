SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadType') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadType
GO

CREATE PROCEDURE dbo.[usp_Configuration_LeadType]  @IdWebsite INT = NULL
AS
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_WebsiteLeadTypes 
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM Configuration_WebsiteLeadTypes 
		WHERE IdWebsite = 0
		ORDER BY Name ASC
	END
	ELSE
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM Configuration_WebsiteLeadTypes 
		WHERE IdWebsite = @IdWebsite
		ORDER BY Name ASC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadType
	TO [crm]

GO