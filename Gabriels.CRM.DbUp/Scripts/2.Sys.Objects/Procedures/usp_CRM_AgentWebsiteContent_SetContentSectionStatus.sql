SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SetContentSectionStatus') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SetContentSectionStatus
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SetContentSectionStatus] @IdAppUser INT
	,@IdSection INT
	,@Activate BIT
AS
BEGIN
	UPDATE AgentWebsite_ContentSections
	SET Active = @Activate
	WHERE IdAppUser = @IdAppUser
		AND Id = @IdSection
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SetContentSectionStatus]
	TO [crm]