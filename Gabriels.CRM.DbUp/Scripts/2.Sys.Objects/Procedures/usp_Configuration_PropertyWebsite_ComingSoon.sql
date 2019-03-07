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
	SELECT 'http://172.20.2.55:9001/generateComingSoonPropertyWebsiteUrl' AS GenerateComingSoonPropertyWebsiteAPI
	----Need to get Url from Jeyam
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_PropertyWebsite_ComingSoon
	TO [crm]