SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_GetContentCustomTiles') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_GetContentCustomTiles
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_GetContentCustomTiles] @IdAppUser INT
AS
BEGIN
	SELECT *
	FROM AgentWebsite_ContentCustomTiles
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_GetContentCustomTiles]
	TO [crm]