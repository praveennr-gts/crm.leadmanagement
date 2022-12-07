SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT PresetColorsSet
	FROM AgentWebsite_StyleManagement_PresetColors
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser]
	TO [crm]