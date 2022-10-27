SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_GetContentSections') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_GetContentSections
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_GetContentSections] @IdAppUser INT
AS
BEGIN
	SELECT *
	FROM AgentWebsite_ContentSections
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_GetContentSections]
	TO [crm]