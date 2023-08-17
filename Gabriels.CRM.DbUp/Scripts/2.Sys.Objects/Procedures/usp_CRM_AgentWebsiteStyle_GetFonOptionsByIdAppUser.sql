SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_GetFonOptionsByIdAppUser] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND Active = 'Y'
		AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountgroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_AgentWebsite_Fonts
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT [IdWebsite]
			,[Name]
			,[URL]
			,[Type]
		FROM Configuration_AgentWebsite_Fonts
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT [IdWebsite]
			,[Name]
			,[URL]
			,[Type]
		FROM Configuration_AgentWebsite_Fonts
		WHERE IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteStyle_GetFonOptionsByIdAppUser
	TO [crm]