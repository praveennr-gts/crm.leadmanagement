SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser] @IdAppUser INT
AS
BEGIN
	SELECT ColorSet
	FROM AgentWebsite_StyleManagement
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser]
	TO [crm]