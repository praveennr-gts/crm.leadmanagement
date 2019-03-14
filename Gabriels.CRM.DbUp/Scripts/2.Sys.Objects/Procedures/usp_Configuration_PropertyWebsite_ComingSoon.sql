SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_PropertyWebsite_ComingSoon') IS NOT NULL
	DROP PROCEDURE usp_Configuration_PropertyWebsite_ComingSoon
GO

CREATE PROCEDURE usp_Configuration_PropertyWebsite_ComingSoon @IdWebsite INT
AS
BEGIN
	SELECT PropertyWebsiteComingSoonServiceURL AS GenerateComingSoonPropertyWebsiteAPI
	FROM Configuration_Website_Settings
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_PropertyWebsite_ComingSoon
	TO [crm]