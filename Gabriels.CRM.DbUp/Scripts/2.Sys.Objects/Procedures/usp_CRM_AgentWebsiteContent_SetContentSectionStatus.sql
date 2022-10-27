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

	IF @@ROWCOUNT < 1 AND @IdSection IS NOT NULL
		INSERT INTO AgentWebsite_ContentSections (
			IdAppUser
			,Active
			,Id
			)
		SELECT @IdAppUser
			,@Activate
			,@IdSection
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SetContentSectionStatus]
	TO [crm]