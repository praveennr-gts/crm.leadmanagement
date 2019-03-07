SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_PropertyWebsite_GetComingSoonUrl') IS NOT NULL
	DROP PROCEDURE usp_Configuration_PropertyWebsite_GetComingSoonUrl
GO

CREATE PROCEDURE usp_Configuration_PropertyWebsite_GetComingSoonUrl @IdWebsite INT = NULL
AS
BEGIN
	SELECT 'http://172.20.2.55:9001/generateComingSoonPropertyWebsiteUrl' AS GenerateComingSoonPropertyWebsiteAPI
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_PropertyWebsite_GetComingSoonUrl
	TO [crm]