SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentWebsiteURLInformation') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentWebsiteURLInformation
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentWebsiteURLInformation] @AgentWebsiteUrl VARCHAR(MAX)
AS
BEGIN
	SELECT *
	FROM dbo.Configuration_AgentWebsites
	WHERE AgentWebsiteUrl LIKE '%' + @AgentWebsiteUrl + '%'
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentWebsiteURLInformation
	TO [crm]