SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentWebsiteIdInformation') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentWebsiteIdInformation
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentWebsiteIdInformation] @IdAgent VARCHAR(300)
AS
BEGIN
	SELECT *
	FROM dbo.Configuration_AgentWebsites
	WHERE IdAgent = @IdAgent
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentWebsiteIdInformation
	TO [crm]