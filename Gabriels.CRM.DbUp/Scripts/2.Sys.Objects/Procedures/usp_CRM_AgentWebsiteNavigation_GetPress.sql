SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_GetPress') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_GetPress
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetPress] @IdAppUser INT
	,@PressId INT = NULL
AS
BEGIN
	SELECT *
	FROM AgentWebsite_Press
	WHERE IdAppUser = @IdAppUser
		AND Id = ISNULL(@PressId, Id)
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetPress]
	TO [crm]