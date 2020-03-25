SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ESConfiguration_ListingSearch') IS NOT NULL
	DROP PROCEDURE usp_Utility_ESConfiguration_ListingSearch
GO

CREATE  PROCEDURE usp_Utility_ESConfiguration_ListingSearch
AS
BEGIN
	SELECT *
	FROM [172.20.21.21].CRM.dbo.Configuration_ElasticSearch
	WHERE Enabled = 1

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ESConfiguration_ListingSearch
	TO [crm]