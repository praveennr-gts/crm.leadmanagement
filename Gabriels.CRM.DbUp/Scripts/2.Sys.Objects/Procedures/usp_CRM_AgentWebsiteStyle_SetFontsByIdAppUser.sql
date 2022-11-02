SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser] @IdAppUser INT
	,@Fonts NVARCHAR(300)
AS
BEGIN
	UPDATE AgentWebsite_StyleManagement
	SET Fonts = @Fonts
	WHERE IdAppUser = @IdAppUser

	IF @@ROWCOUNT < 1
		INSERT INTO AgentWebsite_StyleManagement (
			IdAppUser
			,Fonts
			)
		SELECT @IdAppUser
			,@Fonts
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser]
	TO [crm]