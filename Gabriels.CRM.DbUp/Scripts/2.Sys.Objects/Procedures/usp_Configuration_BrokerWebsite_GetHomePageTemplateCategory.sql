SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_BrokerWebsite_GetHomePageTemplateCategory]
AS
BEGIN
	SELECT IdCategory
		,CategoryName
	FROM Configuration_BrokerWebsite_HomePageTemplateCategory
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_BrokerWebsite_GetHomePageTemplateCategory
	TO [crm]