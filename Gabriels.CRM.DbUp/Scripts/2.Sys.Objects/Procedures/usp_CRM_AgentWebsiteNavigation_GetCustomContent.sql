SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_GetCustomContent') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_GetCustomContent
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetCustomContent] @IdAppUser INT,
@ContentId INT = NULL
AS
BEGIN
	SELECT *
	FROM AgentWebsite_CustomContent
	WHERE IdAppUser = @IdAppUser
	AND Id = ISNULL(@ContentId,Id)
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetCustomContent]
	TO [crm]
