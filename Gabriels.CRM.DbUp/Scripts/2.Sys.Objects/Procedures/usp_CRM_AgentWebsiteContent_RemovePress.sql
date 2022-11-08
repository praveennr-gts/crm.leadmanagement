SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_RemovePress') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_RemovePress
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_RemovePress] @IdAppUser INT
	,@PressId INT
AS
BEGIN
	DELETE
	FROM AgentWebsite_Press
	WHERE IdAppUser = @IdAppUser
		AND Id = @PressId
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_RemovePress]
	TO [crm]