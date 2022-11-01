SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_GetNavigation') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_GetNavigation
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation] @IdAppUser INT
AS
BEGIN
	SELECT CurrentPages
	FROM AgentWebsite_PageManager
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]
	TO [crm]