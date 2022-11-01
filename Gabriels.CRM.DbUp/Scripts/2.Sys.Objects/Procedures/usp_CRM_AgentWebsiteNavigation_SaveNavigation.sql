SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_SaveNavigation') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_SaveNavigation
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation] @IdAppUser INT
	,@CurrentPages NVARCHAR(4000)
AS
BEGIN
	UPDATE AgentWebsite_PageManager
	SET CurrentPages = @CurrentPages
	WHERE IdAppUser = @IdAppUser

	IF @@ROWCOUNT < 1
		INSERT INTO AgentWebsite_PageManager (
			IdAppUser
			,CurrentPages
			)
		SELECT @IdAppUser
			,@CurrentPages
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]
	TO [crm]