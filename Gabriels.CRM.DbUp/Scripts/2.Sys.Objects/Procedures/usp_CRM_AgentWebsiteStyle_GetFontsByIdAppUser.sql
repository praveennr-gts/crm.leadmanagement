SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser] @IdAppUser INT
AS
BEGIN
	SELECT Fonts
	FROM AgentWebsite_StyleManagement
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser]
	TO [crm]