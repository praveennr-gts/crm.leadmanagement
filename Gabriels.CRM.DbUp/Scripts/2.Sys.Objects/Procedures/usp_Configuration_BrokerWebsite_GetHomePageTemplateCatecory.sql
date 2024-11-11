SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_BrokerWebsite_GetHomePageTemplateCatecory]
AS
BEGIN
	SELECT IdCategory
		,CategoryName
	FROM Configuration_BrokerWebsite_HomePageTemplateCatecory
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_BrokerWebsite_GetHomePageTemplateCatecory
	TO [crm]