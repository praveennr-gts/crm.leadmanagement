SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_GetCustomPages') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_GetCustomPages
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetCustomPages] @IdAppUser INT
	,@PageId INT = NULL
AS
BEGIN
	SELECT *
	FROM AgentWebsite_CustomPage
	WHERE IdAppUser = @IdAppUser
		AND Id = ISNULL(@PageId, Id)
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetCustomPages]
	TO [crm]